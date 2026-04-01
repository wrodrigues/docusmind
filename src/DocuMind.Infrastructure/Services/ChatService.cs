using DocuMind.Core.Interfaces;
using DocuMind.Core.Models;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.Extensions.Logging;

namespace DocuMind.Infrastructure.Services;

public class ChatService : IChatService
{
    private readonly Kernel _kernel;
    private readonly ILogger<ChatService> _logger;

    public ChatService(Kernel kernel, ILogger<ChatService> logger)
    {
        _kernel = kernel;
        _logger = logger;
    }

    public async Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken ct = default)
    {
        var chatCompletion = _kernel.GetRequiredService<IChatCompletionService>();

        // Monta o histórico de conversa
        var history = new ChatHistory("""
            Você é o DocuMind, um assistente inteligente especializado em análise de documentos.
            Seja sempre preciso, objetivo e útil. Quando não souber algo, diga claramente.
            """);

        // Adiciona histórico anterior
        if (request.History is not null)
        {
            foreach (var msg in request.History)
            {
                if (msg.Role == "user")
                    history.AddUserMessage(msg.Content);
                else if (msg.Role == "assistant")
                    history.AddAssistantMessage(msg.Content);
            }
        }

        // Adiciona mensagem atual
        history.AddUserMessage(request.Message);

        _logger.LogInformation(
            "Executando chat com {HistoryCount} mensagens no histórico",
            request.History?.Count ?? 0);

        var result = await chatCompletion.GetChatMessageContentAsync(history, cancellationToken: ct);

        return new ChatResponse(
            Response: result.Content ?? string.Empty,
            Timestamp: DateTime.UtcNow
        );
    }
}
