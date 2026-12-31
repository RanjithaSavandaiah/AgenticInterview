using System.Globalization;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using QuestPDF;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AgenticInterview.Infrastructure.Reports;

internal sealed class PdfReportRenderer : IReportRenderer
{
    private const int PassingScore = 70;

    static PdfReportRenderer() => Settings.License = LicenseType.Community;

    public byte[] Render(InterviewDetails interview) => Document.Create(document => document.Page(page =>
    {
        page.Size(PageSizes.A4);
        page.Margin(2, Unit.Centimetre);
        page.DefaultTextStyle(style => style.FontSize(10));
        page.Header().Element(header => ComposeHeader(header, interview.Session));
        page.Content().PaddingVertical(16).Column(column =>
        {
            column.Spacing(16);
            column.Item().Element(item => ComposeSummary(item, interview));
            column.Item().Element(item => ComposeCoaching(item, interview.Session));
            column.Item().Element(item => ComposeIncidents(item, interview.Session));
            column.Item().Element(item => ComposeTranscript(item, interview.Session));
        });
        page.Footer().AlignRight().DefaultTextStyle(style => style.FontSize(8).FontColor(Colors.Grey.Medium)).Text(text =>
        {
            text.CurrentPageNumber();
            text.Span(" / ");
            text.TotalPages();
        });
    })).GeneratePdf();

    private static void ComposeHeader(IContainer container, InterviewSession session) => container.Row(row =>
    {
        row.RelativeItem().Text("Interview report").FontSize(18).SemiBold().FontColor(Colors.Blue.Darken2);
        row.ConstantItem(140).AlignRight().Text(FormatTime(session.CreatedAtUtc)).FontColor(Colors.Grey.Darken1);
    });

    private static void ComposeSummary(IContainer container, InterviewDetails interview) => container.Table(table =>
    {
        table.ColumnsDefinition(columns =>
        {
            columns.ConstantColumn(120);
            columns.RelativeColumn();
        });

        void Row(string label, string value, Color? color = null)
        {
            table.Cell().PaddingBottom(4).Text(label).FontColor(Colors.Grey.Darken1);
            table.Cell().PaddingBottom(4).Text(value).SemiBold().FontColor(color ?? Colors.Black);
        }

        var session = interview.Session;
        Row("Candidate", interview.Candidate.Name);
        Row("Role", interview.Job.Title);
        Row("Result", session.TerminationReason ?? session.Status.ToString());

        if (session.Evaluation is { } evaluation)
        {
            Row("Overall score", $"{evaluation.CompositeScore}/100", evaluation.CompositeScore >= PassingScore ? Colors.Green.Darken1 : Colors.Red.Medium);
            Row("Technical", FormatScore(evaluation.TechnicalScore));
            Row("Behavioral", FormatScore(evaluation.BehavioralScore));
            Row("Recommendation", evaluation.Recommendation);
        }
        else
        {
            Row("Overall score", "Not evaluated");
        }
    });

    private static void ComposeCoaching(IContainer container, InterviewSession session) => container.Column(column =>
    {
        column.Spacing(6);
        foreach (var points in session.LearningPoints.GroupBy(point => point.Kind).OrderBy(group => group.Key))
        {
            column.Item().Text(Heading(points.Key)).FontSize(13).SemiBold();
            foreach (var point in points)
            {
                column.Item().Text($"•  {point.Text}");
            }
        }

        foreach (var review in session.AnswerReviews.OrderBy(review => review.Number))
        {
            column.Item().PaddingTop(8).Text($"Question {review.Number}: {review.Question}").SemiBold();
            column.Item().Text($"Your answer scored {review.Score}/100. {review.Feedback}");
            column.Item().Text(text =>
            {
                text.Span("A stronger answer: ").SemiBold();
                text.Span(review.StrongerAnswer).Italic();
            });
        }
    });

    private static void ComposeIncidents(IContainer container, InterviewSession session) => container.Column(column =>
    {
        column.Item().Text("Proctoring").FontSize(13).SemiBold();
        if (session.Incidents.Count == 0)
        {
            column.Item().Text("No incidents were recorded.");
        }

        foreach (var incident in session.Incidents)
        {
            column.Item().Text($"{FormatTime(incident.OccurredAtUtc)}  {incident.Type}. {incident.Analysis}");
        }
    });

    private static void ComposeTranscript(IContainer container, InterviewSession session) => container.Column(column =>
    {
        column.Spacing(6);
        column.Item().Text("Transcript").FontSize(13).SemiBold();
        foreach (var entry in session.Transcript.Where(entry => entry.Audience == TranscriptAudience.Everyone))
        {
            column.Item().Text(text =>
            {
                text.Span($"{entry.Speaker}: ").SemiBold();
                text.Span(entry.Content);
            });
        }
    });

    private static string Heading(LearningPointKind kind) => kind switch
    {
        LearningPointKind.Strength => "What went well",
        LearningPointKind.Improvement => "What to improve",
        _ => "What to practice next"
    };

    private static string FormatScore(int? score) => score is null ? "Not covered" : $"{score}/100";

    private static string FormatTime(DateTimeOffset time) =>
        time.UtcDateTime.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture);
}
