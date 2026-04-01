using DocuMind.Core.Interfaces;
using DocuMind.Core.Models;
using Microsoft.SemanticKernel.Memory;
using Microsoft.Extensions.Logging;

namespace DocuMind.Infrastructure.Services;

public class DocumentIngestionService : IDocumentIngestionService
{
    private const string MemoryCollection = "documents";

    private readonly ISemanticTextMemory _memory;
    private readonly ITextChunker _chunker;
    private readonly ILogger<DocumentIngestionService> _logger;

    public DocumentIngestionService(
        ISemanticTextMemory memory,
        ITextChunker chunker,
        ILogger<DocumentIngestionService> logger)
    {
        _memory = memory;
        _chunker = chunker;
        _logger = logger;
    }

    public async Task<IngestResponse> IngestAsync(IngestRequest request, CancellationToken ct = default)
    {
        var documentId = Guid.NewGuid().ToString("N");
        var chunks = _chunker.Chunk(request.Content).ToList();

        _logger.LogInformation(
            "Iniciando ingestão do documento {FileName} com {ChunkCount} chunks",
            request.FileName, chunks.Count);

        var tasks = chunks.Select((chunk, index) =>
            _memory.SaveInformationAsync(
                collection: MemoryCollection,
                id: $"{documentId}-{index:D4}",
                text: chunk,
                description: request.FileName,
                additionalMetadata: $"{{\"documentId\":\"{documentId}\",\"fileName\":\"{request.FileName}\",\"chunkIndex\":{index}}}",
                cancellationToken: ct
            )
        );

        await Task.WhenAll(tasks);

        _logger.LogInformation("Documento {DocumentId} indexado com sucesso", documentId);

        return new IngestResponse(
            DocumentId: documentId,
            FileName: request.FileName,
            TotalChunks: chunks.Count,
            IndexedAt: DateTime.UtcNow
        );
    }
}
