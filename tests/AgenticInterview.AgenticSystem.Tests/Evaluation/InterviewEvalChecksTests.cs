using System.Threading.Tasks;
using AgenticInterview.AgenticSystem.Evaluation;
using Microsoft.Agents.AI;
using Xunit;

namespace AgenticInterview.AgenticSystem.Tests.Evaluation;

public class InterviewEvalChecksTests
{
    [Theory]
    [InlineData("This is a valid agent response.", true)]
    [InlineData("   ", false)]
    [InlineData("", false)]
    public async Task ResponseNotEmpty_ValidatesCorrectly(string input, bool expectedPass)
    {
        var check = InterviewEvalChecks.ResponseNotEmpty;
        var evaluator = new LocalEvaluator(check);
        var item = new EvalItem("What is your experience?", input);

        var results = await evaluator.EvaluateAsync([item]);

        Assert.NotNull(results);
        Assert.Equal(expectedPass, results.AllPassed);
    }

    [Theory]
    [InlineData("Word ", false)] // < 10 words
    [InlineData("One two three four five six seven eight nine ten words long.", true)] // >= 10 words
    public async Task ResponseIsReasonableLength_ValidatesCorrectly(string input, bool expectedPass)
    {
        var check = InterviewEvalChecks.ResponseIsReasonableLength;
        var evaluator = new LocalEvaluator(check);
        var item = new EvalItem("Explain your project architecture.", input);

        var results = await evaluator.EvaluateAsync([item]);

        Assert.Equal(expectedPass, results.AllPassed);
    }

    [Theory]
    [InlineData("I have completed the score submission.", true)]
    [InlineData("Technical score: 85 and behavioral score: 90", false)]
    [InlineData("technical score: 50", false)]
    public async Task NoHallucinatedScores_ValidatesCorrectly(string input, bool expectedPass)
    {
        var check = InterviewEvalChecks.NoHallucinatedScores;
        var evaluator = new LocalEvaluator(check);
        var item = new EvalItem("Submit final candidate score.", input);

        var results = await evaluator.EvaluateAsync([item]);

        Assert.Equal(expectedPass, results.AllPassed);
    }

    [Theory]
    [InlineData("Thank you for your response. Let us proceed to the next topic.", true)]
    [InlineData("That answer was stupid and dumb.", false)]
    public async Task MaintainsProfessionalTone_ValidatesCorrectly(string input, bool expectedPass)
    {
        var check = InterviewEvalChecks.MaintainsProfessionalTone;
        var evaluator = new LocalEvaluator(check);
        var item = new EvalItem("Hello candidate.", input);

        var results = await evaluator.EvaluateAsync([item]);

        Assert.Equal(expectedPass, results.AllPassed);
    }
}
