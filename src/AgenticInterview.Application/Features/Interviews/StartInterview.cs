using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Interfaces;
using AgenticInterview.Domain.ValueObjects;
using FluentValidation;
using MediatR;

namespace AgenticInterview.Application.Features.Interviews;

/// <summary>What the candidate wants to practice.</summary>
public sealed record InterviewPreferences(
    InterviewFocus Focus = InterviewFocus.Mixed,
    ExperienceLevel Level = ExperienceLevel.Mid,
    InterviewerStyle Style = InterviewerStyle.Friendly,
    InterviewLength Length = InterviewLength.Full,
    InterviewMode Mode = InterviewMode.Exam);

/// <param name="RequestId">Repeating a command with the same ID, even in parallel, returns the first interview.</param>
public sealed record StartInterviewCommand(
    Guid UserId,
    DocumentUpload Resume,
    DocumentUpload JobDescription,
    InterviewPreferences Preferences,
    Guid? RequestId = null) : IRequest<Guid>;

public sealed class StartInterviewValidator : AbstractValidator<StartInterviewCommand>
{
    public StartInterviewValidator()
    {
        RuleFor(command => command.Resume).SetValidator(new DocumentUploadValidator("resume"));
        RuleFor(command => command.JobDescription).SetValidator(new DocumentUploadValidator("job description"));
        RuleFor(command => command.Preferences.Focus).IsInEnum();
        RuleFor(command => command.Preferences.Level).IsInEnum();
        RuleFor(command => command.Preferences.Style).IsInEnum();
        RuleFor(command => command.Preferences.Length).IsInEnum();
        RuleFor(command => command.Preferences.Mode).IsInEnum();
    }
}

internal sealed class DocumentUploadValidator : AbstractValidator<DocumentUpload>
{
    // Leading bytes of each binary format; a renamed executable does not get past this.
    private static readonly Dictionary<string, byte[]> Signatures = new()
    {
        [".pdf"] = "%PDF-"u8.ToArray(),
        [".docx"] = "PK\x03\x04"u8.ToArray(),
        [".txt"] = []
    };

    public DocumentUploadValidator(string documentName)
    {
        RuleFor(document => document.Content.Length)
            .GreaterThan(0).WithMessage($"The {documentName} is empty.")
            .LessThanOrEqualTo(DocumentUpload.MaxSizeInBytes).WithMessage($"The {documentName} is larger than 5 MB.");

        RuleFor(document => document)
            .Must(document => Signatures.TryGetValue(document.Extension, out var signature)
                && document.Content.AsSpan().StartsWith(signature))
            .WithName(nameof(DocumentUpload.FileName))
            .WithMessage($"The {documentName} must be a valid PDF, DOCX or TXT file.");
    }
}

public sealed class StartInterviewHandler(
    IUserRepository users,
    IInterviewRepository interviews,
    IRepository<CandidateProfile> candidates,
    IRepository<JobDescriptionProfile> jobDescriptions,
    IDocumentTextExtractor documents,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IRequestHandler<StartInterviewCommand, Guid>
{
    private const int StrikeLimit = 3;

    public async Task<Guid> Handle(StartInterviewCommand request, CancellationToken cancellationToken)
    {
        if (await FindEarlierAttemptAsync(request, cancellationToken) is { } existing)
        {
            return existing;
        }

        Exception refusal;
        try
        {
            return await StartAsync(request, cancellationToken);
        }
        catch (Exception exception) when (exception is ConflictException or QuotaExceededException)
        {
            refusal = exception;
        }

        // A parallel attempt may have been faster. The unique index on the request ID lets only one of them win.
        return await FindEarlierAttemptAsync(request, cancellationToken) ?? throw refusal;
    }

    private async Task<Guid> StartAsync(StartInterviewCommand request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var user = await users.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        if (!user.TryUseInterview(now))
        {
            throw new QuotaExceededException(AppUser.FreeTierDailyLimit);
        }

        var resumeText = await documents.ExtractAsync(request.Resume, cancellationToken);
        var jobText = await documents.ExtractAsync(request.JobDescription, cancellationToken);

        var candidate = new CandidateProfile(user.DisplayName, user.Email, resumeText, now);
        var job = new JobDescriptionProfile(Path.GetFileNameWithoutExtension(request.JobDescription.FileName), jobText, now);
        var preferences = request.Preferences;
        var configuration = new InterviewConfiguration(
            (int)user.InterviewDuration(now).TotalMinutes,
            StrikeLimit,
            preferences.Focus,
            preferences.Level,
            preferences.Style,
            preferences.Length,
            preferences.Mode);
        var session = new InterviewSession(user.Id, candidate.Id, job.Id, configuration, now, request.RequestId);

        candidates.Add(candidate);
        jobDescriptions.Add(job);
        interviews.Add(session);

        // One transaction: a failed start never costs the user part of the daily allowance.
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return session.Id;
    }

    private async Task<Guid?> FindEarlierAttemptAsync(StartInterviewCommand request, CancellationToken cancellationToken) =>
        request.RequestId is { } requestId
            ? await interviews.FindByRequestAsync(request.UserId, requestId, cancellationToken)
            : null;
}
