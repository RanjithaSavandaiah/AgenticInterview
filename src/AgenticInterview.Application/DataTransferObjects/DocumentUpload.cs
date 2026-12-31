namespace AgenticInterview.Application.DataTransferObjects;

public sealed record DocumentUpload(string FileName, byte[] Content)
{
    public const int MaxSizeInBytes = 5 * 1024 * 1024;

    public string Extension => Path.GetExtension(FileName).ToLowerInvariant();
}
