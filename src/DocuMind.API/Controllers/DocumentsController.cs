using DocuMind.Core.Interfaces;
using DocuMind.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace DocuMind.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentIngestionService _ingestionService;
    private readonly IRagService _ragService;
    private readonly ILogger<DocumentsController> _logger;

    public DocumentsController(
        IDocumentIngestionService ingestionService,
        IRagService ragService,
        ILogger<DocumentsController> logger)
    {
        _ingestionService = ingestionService;
        _ragService = ragService;
        _logger = logger;
    }

    /// <summary>
    /// Indexa um arquivo de texto para uso no RAG
    /// </summary>
    [HttpPost("ingest")]
    [ProducesResponseType(typeof(IngestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Ingest(
        [FromForm] IFormFile file,
        CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { error = "Arquivo inválido ou vazio." });

        var allowedExtensions = new[] { ".txt", ".md", ".csv" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(ext))
            return BadRequest(new { error = $"Formato não suportado. Use: {string.Join(", ", allowedExtensions)}" });

        using var reader = new StreamReader(file.OpenReadStream());
        var content = await reader.ReadToEndAsync(ct);

        var result = await _ingestionService.IngestAsync(
            new IngestRequest(file.FileName, content), ct);

        return Ok(result);
    }

    /// <summary>
    /// Faz uma pergunta sobre os documentos indexados (RAG)
    /// </summary>
    [HttpPost("ask")]
    [ProducesResponseType(typeof(AskResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Ask(
        [FromBody] AskRequest request,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest(new { error = "A pergunta não pode ser vazia." });

        var result = await _ragService.AskAsync(request, ct);
        return Ok(result);
    }
}
