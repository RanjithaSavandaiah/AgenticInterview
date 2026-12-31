using System.Text;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using AgenticInterview.Infrastructure.Documents;
using AgenticInterview.Infrastructure.Reports;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using UglyToad.PdfPig;

namespace AgenticInterview.Infrastructure.Tests;

public sealed class DocumentTests
{
    private readonly DocumentTextExtractor _extractor = new();

    [Fact]
    public async Task Text_files_are_read_as_utf8() =>
        Assert.Equal("Résumé", await _extractor.ExtractAsync(new DocumentUpload("cv.txt", Encoding.UTF8.GetBytes(" Résumé\n"))));

    [Fact]
    public async Task Word_documents_are_read_including_tables()
    {
        var text = await _extractor.ExtractAsync(new DocumentUpload("cv.docx", CreateDocx("Summary", "In a table")));

        Assert.Equal(["Summary", "In a table"], text.Split('\n', StringSplitOptions.TrimEntries));
    }

    [Fact]
    public async Task Pdf_documents_are_read()
    {
        var text = await _extractor.ExtractAsync(new DocumentUpload("cv.pdf", new PdfReportRenderer().Render(CreateInterview())));

        Assert.Contains("Ada Lovelace", text);
    }

    [Fact]
    public async Task Very_long_documents_are_cut()
    {
        var docx = CreateDocx(new string('x', DocumentTextExtractor.MaxTextLength + 10), "never read");

        Assert.Equal(DocumentTextExtractor.MaxTextLength, (await _extractor.ExtractAsync(new DocumentUpload("cv.docx", docx))).Length);
    }

    [Theory]
    [InlineData("broken.pdf", "%PDF-1.7 nonsense")]
    [InlineData("broken.docx", "PK nonsense")]
    [InlineData("blank.txt", "  ")]
    public async Task Unreadable_documents_are_reported_by_name(string name, string content)
    {
        var exception = await Assert.ThrowsAsync<UnreadableDocumentException>(
            () => _extractor.ExtractAsync(new DocumentUpload(name, Encoding.UTF8.GetBytes(content))));

        Assert.Contains(name, exception.Message);
    }

    [Fact]
    public async Task Extraction_can_be_cancelled() =>
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _extractor.ExtractAsync(new DocumentUpload("cv.txt", [1]), new CancellationToken(canceled: true)));

    [Fact]
    public void The_report_contains_result_incidents_and_the_spoken_transcript()
    {
        var interview = CreateInterview();
        interview.Session.RecordIncident(ProctoringViolationType.TabSwitch, TestHost.Now);
        interview.Session.ExplainIncidents([interview.Session.Incidents.Single().Id], "Checked the documentation.");
        interview.Session.ArchiveTranscript(
        [
            new("Candidate", "I enjoy compilers.", TestHost.Now),
            new("Fact Checker", "Secret note.", TestHost.Now, TranscriptAudience.Recruiters)
        ]);
        interview.Session.Complete(
            new InterviewDebrief(
                new InterviewEvaluation(90, 80, "Hire her."),
                [new AnswerReview(1, "Why compilers?", "I enjoy compilers.", 77, "Tell us more.", null, "I enjoy them because I built one.")],
                [
                    new LearningPoint(LearningPointKind.PracticeTopic, "Parsing"),
                    new LearningPoint(LearningPointKind.Strength, "Enthusiasm"),
                    new LearningPoint(LearningPointKind.Improvement, "Detail")
                ]),
            TestHost.Now);

        var text = Render(interview);

        foreach (var expected in new[] { "Developer", "Completed", "87/100", "90/100", "80/100", "Hire her.", "Checked the documentation.", "I enjoy compilers.",
            "Why compilers?", "77/100", "I built one", "practice next", "Parsing", "went well", "Enthusiasm", "to improve", "Detail" })
        {
            Assert.Contains(expected, text);
        }

        Assert.DoesNotContain("Secret note", text);
    }

    [Fact]
    public void A_low_score_is_still_a_result()
    {
        var interview = CreateInterview();
        interview.Session.Complete(new InterviewDebrief(new InterviewEvaluation(10, null, "Needs practice."), [], []), TestHost.Now);

        var text = Render(interview);
        Assert.Contains("10/100", text);
        Assert.Contains("Not covered", text);
    }

    [Fact]
    public void A_terminated_interview_says_why()
    {
        var interview = CreateInterview();
        interview.Session.Terminate("Too many strikes.", TestHost.Now);

        var text = Render(interview);

        Assert.Contains("Too many strikes.", text);
        Assert.Contains("Not evaluated", text);
        Assert.Contains("No incidents were recorded.", text);
    }

    private static InterviewDetails CreateInterview()
    {
        var candidate = new CandidateProfile("Ada Lovelace", "ada@example.com", "Resume", TestHost.Now);
        var job = new JobDescriptionProfile("Developer", "Job", TestHost.Now);
        var session = new InterviewSession(Guid.NewGuid(), candidate.Id, job.Id, new InterviewConfiguration(30, 3), TestHost.Now);
        session.Start(TestHost.Now);
        return new InterviewDetails(session, candidate, job);
    }

    private static string Render(InterviewDetails interview)
    {
        using var pdf = PdfDocument.Open(new PdfReportRenderer().Render(interview));
        return string.Join('\n', pdf.GetPages().Select(page => string.Join(' ', page.GetWords())));
    }

    private static byte[] CreateDocx(string paragraph, string cell)
    {
        using var stream = new MemoryStream();
        using (var word = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
        {
            word.AddMainDocumentPart().Document = new Document(new Body(
                new Paragraph(new Run(new Text(paragraph))),
                new Table(new TableRow(new TableCell(new Paragraph(new Run(new Text(cell))))))));
        }

        return stream.ToArray();
    }
}
