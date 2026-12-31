using System.Text.RegularExpressions;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Workflows;

namespace AgenticInterview.AgenticSystem.Conversation;

/// <summary>
/// Tells the interviewer what a good interviewer would notice about the last answer. Models tend to treat every
/// answer the same; these cues make them encourage, dig deeper or let go at the right moment.
/// </summary>
public static partial class ConversationCues
{
    private const int BriefAnswer = 15;
    private const int LongAnswer = 180;

    public static string For(InterviewTurn turn, bool isFirstQuestion)
    {
        List<string> cues = [ReactionTo(turn.Reply)];
        if (isFirstQuestion)
        {
            cues.Add("You have not spoken yet: introduce yourself with your first name in a few words before you ask.");
        }

        if (turn.QuestionsLeft == 1 && !turn.Reply.KeepsQuestionOpen)
        {
            cues.Add("This is your last question. Let the candidate know in passing.");
        }

        return $"For this reply:\n- {string.Join("\n- ", cues)}";
    }

    private static string ReactionTo(CandidateReply reply) => reply switch
    {
        { Answer: null, Code: null, Help: HelpRequest.Hint } =>
            "The candidate asked for a hint. Give one small nudge without revealing the solution, then ask the same question in a simpler form.",
        { Answer: null, Code: null, Help: HelpRequest.Clarification } =>
            "The candidate did not understand the question. Ask it again in plain words, with a short example of what you mean.",
        { Answer: null, Code: null, Help: HelpRequest.Skip } =>
            "The candidate wants to skip the question. Accept it without judging and turn to a different topic.",
        { Code: not null } =>
            "The candidate submitted code. Ask about one specific line, decision or edge case in it.",
        { Answer: { } answer } when DoesNotKnow().IsMatch(answer) =>
            "The candidate does not know. Say in a few words that this is fine, then ask how they would find out, or about something closely related they are more likely to know.",
        { Answer: { } answer } when CountWords(answer) < BriefAnswer =>
            "The answer was brief. Encourage the candidate to go one step deeper by asking for a concrete example or the reason behind it.",
        { Answer: { } answer } when CountWords(answer) > LongAnswer =>
            "The answer was long. Pick the one point that interests you most and ask about that.",
        _ => "If something in the answer is worth exploring, follow up on that detail. If the topic is exhausted, move on to a new one."
    };

    private static int CountWords(string text) => text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

    [GeneratedRegex(@"\b(i|we) (really |honestly )?(don'?t|do not) (really |actually )?(know|remember)\b|\bno idea\b|\b(i'?m|i am) not (really )?sure\b|\bnever (used|heard|worked)\b", RegexOptions.IgnoreCase)]
    private static partial Regex DoesNotKnow();
}
