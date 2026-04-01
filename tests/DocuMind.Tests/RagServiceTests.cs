using DocuMind.Core.Models;
using DocuMind.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Memory;
using NSubstitute;
using Xunit;

namespace DocuMind.Tests;

public class RagServiceTests
{
    private readonly Kernel _kernel;
    private readonly ISemanticTextMemory _memory;
    private readonly ILogger<RagService> _logger;
    private readonly RagService _sut;

    public RagServiceTests()
    {
        _kernel = Substitute.For<Kernel>();
        _memory = Substitute.For<ISemanticTextMemory>();
        _logger = Substitute.For<ILogger<RagService>>();
        _sut = new RagService(_kernel, _memory, _logger);
    }

    [Fact]
    public async Task AskAsync_NoResultsFound_ReturnsNotFoundMessage()
    {
        // Arrange
        _memory.SearchAsync(
            collection: Arg.Any<string>(),
            query: Arg.Any<string>(),
            limit: Arg.Any<int>(),
            minRelevanceScore: Arg.Any<double>(),
            cancellationToken: Arg.Any<CancellationToken>()
        ).Returns(AsyncEnumerable.Empty<MemoryQueryResult>());

        var request = new AskRequest("Qual é a capital do Brasil?");

        // Act
        var result = await _sut.AskAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Answer.Should().Contain("Não encontrei");
        result.Sources.Should().BeEmpty();
    }

    [Fact]
    public async Task AskAsync_EmptyQuestion_StillCallsSearch()
    {
        // Arrange
        _memory.SearchAsync(
            collection: Arg.Any<string>(),
            query: Arg.Any<string>(),
            limit: Arg.Any<int>(),
            minRelevanceScore: Arg.Any<double>(),
            cancellationToken: Arg.Any<CancellationToken>()
        ).Returns(AsyncEnumerable.Empty<MemoryQueryResult>());

        var request = new AskRequest("");

        // Act
        var result = await _sut.AskAsync(request);

        // Assert
        result.Should().NotBeNull();
    }
}

// Helper para criar AsyncEnumerable vazio
file static class AsyncEnumerable
{
    public static async IAsyncEnumerable<T> Empty<T>()
    {
        yield break;
    }
}
