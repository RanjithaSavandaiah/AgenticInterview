using System.ComponentModel;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Domain.Enums;
using Microsoft.Extensions.AI;

namespace AgenticInterview.AgenticSystem.Tools;

/// <summary>Picks questions from the bank, both for agents (as a tool) and as a fallback when a model is unavailable.</summary>
public sealed class QuestionPicker(IQuestionBank bank)
{
    private const int SuggestionCount = 3;
    private const string LastResort = "Could you walk me through a recent project you are proud of?";

    public AIFunction AsTool() => AIFunctionFactory.Create(SuggestAsync, "fetch_questions");

    [Description("Suggests technical interview questions from the question bank.")]
    public async Task<IReadOnlyList<string>> SuggestAsync(
        [Description("How hard the question should be")] QuestionDifficultyLevel difficulty,
        [Description("Subject such as 'C#', 'Angular' or 'Databases'")] string topic,
        CancellationToken cancellationToken = default)
    {
        var questions = await bank.GetQuestionsAsync(cancellationToken);
        return
        [
            .. questions
                .Where(question => question.Type != InterviewQuestionType.Behavioral)
                .OrderByDescending(question => question.Topic.Contains(topic, StringComparison.OrdinalIgnoreCase))
                .ThenBy(question => Math.Abs(question.Difficulty - difficulty))
                .Take(SuggestionCount)
                .Select(question => question.Content)
        ];
    }

    /// <summary>The easiest question of the requested kind that has not been asked yet.</summary>
    public async Task<string> NextAsync(bool behavioral, IReadOnlySet<string> alreadyAsked, CancellationToken cancellationToken)
    {
        var questions = await bank.GetQuestionsAsync(cancellationToken);
        return questions
            .Where(question => question.Type == InterviewQuestionType.Behavioral == behavioral && !alreadyAsked.Contains(question.Content))
            .OrderBy(question => question.Difficulty)
            .FirstOrDefault()?.Content ?? LastResort;
    }
}
