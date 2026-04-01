using DocuMind.Core.Interfaces;
using DocuMind.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Memory;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel.Connectors.Postgres;
using Npgsql;

namespace DocuMind.Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var openAiKey = configuration["OpenAI:ApiKey"]
            ?? throw new InvalidOperationException("OpenAI:ApiKey não configurada.");

        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("ConnectionStrings:Postgres não configurada.");

        // Semantic Kernel
        services.AddKernel()
            .AddOpenAIChatCompletion(
                modelId: configuration["OpenAI:ChatModel"] ?? "gpt-4o-mini",
                apiKey: openAiKey
            )
            .AddOpenAITextEmbeddingGeneration(
                modelId: configuration["OpenAI:EmbeddingModel"] ?? "text-embedding-3-small",
                apiKey: openAiKey
            );

        // Postgres + pgvector para memória semântica
        services.AddSingleton<NpgsqlDataSource>(sp =>
            NpgsqlDataSourceBuilder.Create(connectionString)
                .UseVector()
                .Build()
        );

        services.AddSingleton<ISemanticTextMemory>(sp =>
        {
            var dataSource = sp.GetRequiredService<NpgsqlDataSource>();
            var embeddingGen = sp.GetRequiredService<Kernel>()
                .GetRequiredService<ITextEmbeddingGenerationService>();

            var store = new PostgresMemoryStore(dataSource, vectorSize: 1536);

            return new SemanticTextMemory(store, embeddingGen);
        });

        // Serviços de aplicação
        services.AddScoped<ITextChunker, TextChunker>();
        services.AddScoped<IDocumentIngestionService, DocumentIngestionService>();
        services.AddScoped<IRagService, RagService>();
        services.AddScoped<IChatService, ChatService>();

        return services;
    }
}
