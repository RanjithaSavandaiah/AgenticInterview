using AgenticInterview.Domain.Enums;

namespace AgenticInterview.Application.Abstractions;

public interface IQuestionBank
{
    Task<IReadOnlyList<BankQuestion>> GetQuestionsAsync(CancellationToken cancellationToken = default);
}

public sealed record BankQuestion(string Content, InterviewQuestionType Type, QuestionDifficultyLevel Difficulty, string Topic);
