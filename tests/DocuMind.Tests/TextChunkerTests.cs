using DocuMind.Infrastructure.Services;
using FluentAssertions;
using Xunit;

namespace DocuMind.Tests;

public class TextChunkerTests
{
    private readonly TextChunker _chunker = new();

    [Fact]
    public void Chunk_EmptyText_ReturnsNoChunks()
    {
        var result = _chunker.Chunk("").ToList();
        result.Should().BeEmpty();
    }

    [Fact]
    public void Chunk_ShortText_ReturnsSingleChunk()
    {
        var text = "Este é um parágrafo curto que cabe em um único chunk.";
        var result = _chunker.Chunk(text, maxChunkSize: 500).ToList();
        result.Should().HaveCount(1);
        result[0].Should().Contain("parágrafo curto");
    }

    [Fact]
    public void Chunk_LongText_ReturnsMultipleChunks()
    {
        var paragraphs = Enumerable.Range(1, 20)
            .Select(i => $"Parágrafo número {i}. " + new string('x', 80))
            .ToList();

        var text = string.Join("\n\n", paragraphs);
        var result = _chunker.Chunk(text, maxChunkSize: 300).ToList();

        result.Should().HaveCountGreaterThan(1);
        result.All(c => c.Length <= 400).Should().BeTrue(); // com margem de overlap
    }

    [Fact]
    public void Chunk_NullText_ReturnsNoChunks()
    {
        var result = _chunker.Chunk(null!).ToList();
        result.Should().BeEmpty();
    }

    [Fact]
    public void Chunk_PreservesContent()
    {
        var text = "Primeiro parágrafo com conteúdo importante.\n\nSegundo parágrafo também relevante.";
        var result = _chunker.Chunk(text, maxChunkSize: 500).ToList();

        var combined = string.Join(" ", result);
        combined.Should().Contain("Primeiro parágrafo");
        combined.Should().Contain("Segundo parágrafo");
    }
}
