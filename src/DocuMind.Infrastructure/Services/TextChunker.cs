using DocuMind.Core.Interfaces;

namespace DocuMind.Infrastructure.Services;

/// <summary>
/// Divide texto em chunks com overlap para melhorar a qualidade do RAG.
/// Estratégia: divide por parágrafos, depois por sentenças se necessário.
/// </summary>
public class TextChunker : ITextChunker
{
    public IEnumerable<string> Chunk(string text, int maxChunkSize = 500, int overlap = 50)
    {
        if (string.IsNullOrWhiteSpace(text))
            yield break;

        // 1. Divide em parágrafos
        var paragraphs = text
            .Split(new[] { "\n\n", "\r\n\r\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim())
            .Where(p => p.Length > 20)
            .ToList();

        var currentChunk = new System.Text.StringBuilder();

        foreach (var paragraph in paragraphs)
        {
            // Se o parágrafo sozinho excede o limite, divide por sentenças
            if (paragraph.Length > maxChunkSize)
            {
                if (currentChunk.Length > 0)
                {
                    yield return currentChunk.ToString().Trim();
                    currentChunk.Clear();
                }

                foreach (var sentence in SplitBySentences(paragraph, maxChunkSize, overlap))
                    yield return sentence;

                continue;
            }

            // Se adicionar o parágrafo excede o limite, emite o chunk atual
            if (currentChunk.Length + paragraph.Length > maxChunkSize && currentChunk.Length > 0)
            {
                yield return currentChunk.ToString().Trim();

                // Overlap: começa o próximo chunk com o final do atual
                var overlapText = GetOverlapText(currentChunk.ToString(), overlap);
                currentChunk.Clear();
                if (!string.IsNullOrEmpty(overlapText))
                    currentChunk.AppendLine(overlapText);
            }

            currentChunk.AppendLine(paragraph);
        }

        if (currentChunk.Length > 0)
            yield return currentChunk.ToString().Trim();
    }

    private IEnumerable<string> SplitBySentences(string text, int maxSize, int overlap)
    {
        var sentences = text.Split(new[] { ". ", "! ", "? " }, StringSplitOptions.RemoveEmptyEntries);
        var chunk = new System.Text.StringBuilder();

        foreach (var sentence in sentences)
        {
            if (chunk.Length + sentence.Length > maxSize && chunk.Length > 0)
            {
                yield return chunk.ToString().Trim();
                var overlapText = GetOverlapText(chunk.ToString(), overlap);
                chunk.Clear();
                if (!string.IsNullOrEmpty(overlapText))
                    chunk.Append(overlapText + " ");
            }

            chunk.Append(sentence + ". ");
        }

        if (chunk.Length > 0)
            yield return chunk.ToString().Trim();
    }

    private string GetOverlapText(string text, int overlapSize)
    {
        if (text.Length <= overlapSize) return text;
        return text[^overlapSize..];
    }
}
