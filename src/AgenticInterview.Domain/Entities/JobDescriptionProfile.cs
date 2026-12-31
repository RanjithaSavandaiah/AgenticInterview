using AgenticInterview.Domain.Common;

namespace AgenticInterview.Domain.Entities;

public sealed class JobDescriptionProfile : AggregateRoot
{
    public JobDescriptionProfile(string title, string descriptionText, DateTimeOffset createdAtUtc)
    {
        Title = title;
        DescriptionText = descriptionText;
        CreatedAtUtc = createdAtUtc;
    }

    public string Title { get; private set; }

    public string DescriptionText { get; private set; }
}
