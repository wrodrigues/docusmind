namespace DocuMind.Core.Models;

public record DocumentChunk(
    string Id,
    string DocumentId,
    string Content,
    int ChunkIndex,
    DateTime CreatedAt
);

public record IngestRequest(
    string FileName,
    string Content
);

public record IngestResponse(
    string DocumentId,
    string FileName,
    int TotalChunks,
    DateTime IndexedAt
);

public record AskRequest(
    string Question,
    string? DocumentId = null  // null = busca em todos os documentos
);

public record AskResponse(
    string Answer,
    List<SourceReference> Sources
);

public record SourceReference(
    string DocumentId,
    string FileName,
    string Excerpt,
    double RelevanceScore
);

public record ChatMessage(
    string Role,   // "user" | "assistant"
    string Content,
    DateTime Timestamp
);

public record ChatRequest(
    string Message,
    List<ChatMessage>? History = null
);

public record ChatResponse(
    string Response,
    DateTime Timestamp
);
