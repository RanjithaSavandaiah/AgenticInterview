using AgenticInterview.Application.DataTransferObjects;

namespace AgenticInterview.Application.Abstractions;

public interface IDocumentTextExtractor
{
    Task<string> ExtractAsync(DocumentUpload document, CancellationToken cancellationToken = default);
}
