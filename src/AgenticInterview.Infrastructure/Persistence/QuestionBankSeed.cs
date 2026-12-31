using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using static AgenticInterview.Domain.Enums.InterviewQuestionType;
using static AgenticInterview.Domain.Enums.QuestionDifficultyLevel;

namespace AgenticInterview.Infrastructure.Persistence;

internal static class QuestionBankSeed
{
    public static IEnumerable<QuestionBankItem> Create() =>
    [
        Question("What problem does dependency injection solve, and how have you used it?", Theory, Easy, ".NET"),
        Question("What is the difference between a class and a struct in C#?", Theory, Easy, "C#"),
        Question("What happens under the hood when you await a task in C#?", Theory, Medium, "C# async"),
        Question("When would you choose a singleton over a scoped service in ASP.NET Core?", Theory, Medium, "ASP.NET Core"),
        Question("How would you find and fix a memory leak in a production .NET service?", Theory, Hard, ".NET performance"),
        Question("What is an index in a relational database, and what does it cost you?", Theory, Easy, "Databases"),
        Question("How do transaction isolation levels affect concurrent updates?", Theory, Hard, "Databases"),
        Question("How would you reverse a string in place, and what is the complexity?", Coding, Easy, "Algorithms"),
        Question("How would you detect a cycle in a linked list?", Coding, Medium, "Algorithms"),
        Question("How would you design a thread-safe cache with expiry?", Coding, Hard, "Concurrency"),
        Question("How do signals change the way you manage state in Angular?", Theory, Medium, "Angular"),
        Question("How would you improve the performance of a slow Angular page?", SystemDesign, Hard, "Angular performance"),
        Question("How would you design a URL shortener that serves a million users?", SystemDesign, Medium, "System design"),
        Question("How would you make a payment endpoint safe to retry?", SystemDesign, Hard, "Distributed systems"),
        Question("Can you tell me about a time you disagreed with a colleague and how you resolved it?", Behavioral, Easy, "Teamwork"),
        Question("Can you describe a mistake you made at work and what you changed afterwards?", Behavioral, Medium, "Ownership"),
        Question("Can you tell me about a time you had to deliver under a tight deadline?", Behavioral, Medium, "Delivery"),
        Question("Can you describe a situation where you had to convince others without having authority?", Behavioral, Hard, "Leadership")
    ];

    private static QuestionBankItem Question(string content, InterviewQuestionType type, QuestionDifficultyLevel difficulty, string topic) =>
        new(content, type, difficulty, topic);
}
