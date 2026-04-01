using DocuMind.Core.Interfaces;
using DocuMind.Core.Models;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Memory;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace DocuMind.Infrastructure.Services;

public class RagService : IRagService
{
    private const string MemoryCollection = "documents";
    private const int MaxResults = 4;
    private const double MinRelevanceScore = 0.70;

    private readonly Kernel _kernel;
    private readonly ISemanticTextMemory _memory;
    private readonly ILogger<RagService> _logger;

    public RagService(Kernel kernel, ISemanticTextMemory memory, ILogger<RagService> logger)
    {
        _kernel = kernel;
        _memory = memory;
        _logger = logger;
    }

    public async Task<AskResponse> AskAsync(AskRequest request, CancellationToken ct = default)
    {
        // 1. Busca semântica nos chunks
        var searchResults = _memory.SearchAsync(
            collection: MemoryCollection,
            query: request.Question,
            limit: MaxResults,
            minRelevanceScore: MinRelevanceScore,
            cancellationToken: ct
        );

        var sources = new List<SourceReference>();
        var contextBuilder = new StringBuilder();

        await foreach (var result in searchResults.WithCancellation(ct))
        {
            // Extrai metadata do chunk
            var metadata = TryParseMetadata(result.Metadata.AdditionalMetadata);
            var documentId = metadata.GetValueOrDefault("documentId", "unknown");
            var fileName = result.Metadata.Description ?? "unknown";

            // Filtra por documento específico se solicitado
            if (request.DocumentId is not null && documentId != request.DocumentId)
                continue;

            contextBuilder.AppendLine($"[Fonte: {fileName}]");
            contextBuilder.AppendLine(result.Metadata.Text);
            contextBuilder.AppendLine();

            sources.Add(new SourceReference(
                DocumentId: documentId,
                FileName: fileName,
                Excerpt: result.Metadata.Text[..Math.Min(200, result.Metadata.Text.Length)] + "...",
                RelevanceScore: result.Relevance
            ));
        }

        if (sources.Count == 0)
        {
            return new AskResponse(
                Answer: "Não encontrei informações relevantes nos documentos indexados para responder sua pergunta.",
                Sources: []
            );
        }

        // 2. Prompt RAG
        var prompt = $"""
            Você é um assistente especializado em análise de documentos.
            Responda a pergunta do usuário usando SOMENTE as informações do contexto abaixo.
            Se a resposta não estiver no contexto, diga claramente que não encontrou a informação.
            Seja preciso, objetivo e cite a fonte quando relevante.

            CONTEXTO:
            {contextBuilder}

            PERGUNTA:
            {request.Question}

            RESPOSTA:
            """;

        _logger.LogInformation(
            "Executando RAG para pergunta com {SourceCount} fontes encontradas",
            sources.Count);

        var response = await _kernel.InvokePromptAsync(prompt, cancellationToken: ct);

        return new AskResponse(
            Answer: response.ToString(),
            Sources: sources
        );
    }

    private static Dictionary<string, string> TryParseMetadata(string? json)
    {
        if (string.IsNullOrEmpty(json)) return [];
        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }
}
