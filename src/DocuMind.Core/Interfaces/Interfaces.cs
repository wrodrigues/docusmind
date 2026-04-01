using DocuMind.Core.Models;

namespace DocuMind.Core.Interfaces;

public interface IDocumentIngestionService
{
    Task<IngestResponse> IngestAsync(IngestRequest request, CancellationToken ct = default);
}

public interface IRagService
{
    Task<AskResponse> AskAsync(AskRequest request, CancellationToken ct = default);
}

public interface IChatService
{
    Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken ct = default);
}

public interface ITextChunker
{
    IEnumerable<string> Chunk(string text, int maxChunkSize = 500, int overlap = 50);
}
