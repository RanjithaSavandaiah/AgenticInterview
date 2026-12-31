using AgenticInterview.Domain.Common;
using AgenticInterview.Domain.Enums;

namespace AgenticInterview.Domain.Entities;

public sealed class QuestionBankItem : BaseEntity
{
    public QuestionBankItem(string content, InterviewQuestionType type, QuestionDifficultyLevel difficulty, string topic)
    {
        Content = content;
        Type = type;
        Difficulty = difficulty;
        Topic = topic;
    }

    public string Content { get; private set; }

    public InterviewQuestionType Type { get; private set; }

    public QuestionDifficultyLevel Difficulty { get; private set; }

    public string Topic { get; private set; }
}
