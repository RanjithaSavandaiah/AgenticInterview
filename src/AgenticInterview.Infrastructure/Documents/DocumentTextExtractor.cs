using System.Text;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Application.Exceptions;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using UglyToad.PdfPig;

namespace AgenticInterview.Infrastructure.Documents;

internal sealed class DocumentTextExtractor : IDocumentTextExtractor
{
    /// <summary>Far more than any resume needs; also limits what a decompression bomb can produce.</summary>
    public const int MaxTextLength = 50_000;

    public Task<string> ExtractAsync(DocumentUpload document, CancellationToken cancellationToken = default) =>
        Task.Run(() => Extract(document, cancellationToken), cancellationToken);

    private static string Extract(DocumentUpload document, CancellationToken cancellationToken)
    {
        string text;
        try
        {
            text = document.Extension switch
            {
                ".pdf" => ReadPdf(document.Content, cancellationToken),
                ".docx" => ReadDocx(document.Content, cancellationToken),
                _ => Encoding.UTF8.GetString(document.Content)
            };
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // The parsers report damaged files through a wide range of exception types.
            throw new UnreadableDocumentException($"\"{document.FileName}\" could not be read. The file may be damaged or password-protected.", exception);
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new UnreadableDocumentException($"\"{document.FileName}\" contains no text. Scanned documents are not supported.");
        }

        return text.Length > MaxTextLength ? text[..MaxTextLength] : text.Trim();
    }

    private static string ReadPdf(byte[] content, CancellationToken cancellationToken)
    {
        using var pdf = PdfDocument.Open(content);
        return Join(pdf.GetPages().Select(page => page.Text), cancellationToken);
    }

    private static string ReadDocx(byte[] content, CancellationToken cancellationToken)
    {
        using var stream = new MemoryStream(content, writable: false);
        using var word = WordprocessingDocument.Open(stream, isEditable: false, new OpenSettings { MaxCharactersInPart = 10_000_000 });

        // Descendants, not Elements: many resume templates put their text into tables.
        return Join(word.MainDocumentPart!.Document!.Descendants<Paragraph>().Select(paragraph => paragraph.InnerText), cancellationToken);
    }

    private static string Join(IEnumerable<string> parts, CancellationToken cancellationToken)
    {
        var text = new StringBuilder();
        foreach (var part in parts)
        {
            cancellationToken.ThrowIfCancellationRequested();
            text.AppendLine(part);
            if (text.Length > MaxTextLength)
            {
                break;
            }
        }

        return text.ToString();
    }
}
