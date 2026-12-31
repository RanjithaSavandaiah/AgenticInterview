import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'speak-in-decisions',
      title: 'Speak in decisions, not in keystrokes',
      html: `
      <p>In a live coding interview, the interviewer sees your code but not your reasons. Thinking aloud fills that gap. It does not mean that you must talk all the time. It means that you share your decisions.</p>
      <table>
        <thead><tr><th>Not useful</th><th>Useful</th></tr></thead>
        <tbody>
          <tr><td>"Now I write a for loop."</td><td>"I check every meeting once, so I need one loop here."</td></tr>
          <tr><td>"I make a dictionary."</td><td>"I need to find a user by ID many times, so I use a dictionary."</td></tr>
          <tr><td>"Hmm, wait, no..."</td><td>"This fails when the list is empty. I will handle that first."</td></tr>
        </tbody>
      </table>
      <p>Silence is fine when you announce it: "Let me think about this for a minute." Then really take the minute. When you come back, say what you found, even if it is only "Sorting seems to help, but I am not sure how yet."</p>
      <p>A simple order keeps you on track: clarify, make examples, describe a simple solution, improve it, write code, test. The next sections go through these steps with one task:</p>
      <blockquote><p>You get a list of meetings with a start and an end time. Return the largest number of meetings that take place at the same time.</p></blockquote>
    `,
    },
    {
      id: 'clarify-and-examples',
      title: 'Clarify the task and make examples',
      html: `
      <p>The task looks complete, but it leaves some decisions open. Ask only questions whose answers could change your code:</p>
      <blockquote>
        <p>"If one meeting ends at 10 and another starts at 10, do they overlap?"</p>
        <p>"Can the list be empty? Should I return zero then?"</p>
        <p>"Can I assume that every meeting ends after it starts?"</p>
        <p>"Is the list sorted? And roughly how long can it be?"</p>
      </blockquote>
      <p>Assume the interviewer answers: "No overlap at 10. Yes, return zero. Yes, all meetings are valid. The list is not sorted and can have 100,000 entries." Repeat this in one sentence, so that a misunderstanding shows up early.</p>
      <p>Now write small examples before any code. Times are whole hours here:</p>
      <table>
        <thead><tr><th>Meetings</th><th>Expected</th><th>Why this example</th></tr></thead>
        <tbody>
          <tr><td>none</td><td>0</td><td>Empty input</td></tr>
          <tr><td>9-10, 10-11</td><td>1</td><td>They touch but do not overlap</td></tr>
          <tr><td>9-12, 10-11, 11-13</td><td>2</td><td>All three are connected, but never at the same time</td></tr>
          <tr><td>9-12, 9-12, 9-12</td><td>3</td><td>Identical times</td></tr>
        </tbody>
      </table>
      <p>Say why you chose the third example: "Three meetings follow each other closely, but only two are active at any moment. A solution that just counts connected meetings would return three." Comments like this show that you test ideas, not only syntax.</p>
    `,
    },
    {
      id: 'simple-solution',
      title: 'Start with a simple solution',
      html: `
      <p>A slow solution that is correct gives you something to improve. Describe it in two sentences first:</p>
      <blockquote><p>"The number of active meetings only goes up when a meeting starts. So I can look at each start time and count how many meetings are active at that moment."</p></blockquote>
      <pre><code>public readonly record struct Meeting(int Start, int End);

public static class MeetingCounter
{
    public static int MaxOverlapSimple(IReadOnlyList&lt;Meeting&gt; meetings)
    {
        var max = 0;

        foreach (var current in meetings)
        {
            var active = 0;

            foreach (var other in meetings)
            {
                if (other.Start &lt;= current.Start &amp;&amp; current.Start &lt; other.End)
                {
                    active++;
                }
            }

            max = Math.Max(max, active);
        }

        return max;
    }
}</code></pre>
      <p>Explain the comparison, because it contains the answer to your first question: "I use less-than for the end, so a meeting that ends at 10 is no longer active at 10."</p>
      <p>Then name the cost: "For n meetings, this compares every pair. That is O(n²) time and O(1) extra memory. With 100,000 meetings, it is ten billion comparisons, so I want something better."</p>
      <p>You do not always need to type this version. Ask: "Shall I write this first, or go straight to the faster one?" If time is short, two spoken sentences are often enough.</p>
    `,
    },
    {
      id: 'improve',
      title: 'Improve it and explain why it works',
      html: `
      <p>To find a better way, say which work is repeated: "For every start, I look at all meetings again. But if I go through time from left to right, I only need to know how many have started and how many have ended."</p>
      <pre><code>public static int MaxOverlap(IReadOnlyList&lt;Meeting&gt; meetings)
{
    var starts = meetings.Select(m =&gt; m.Start).ToArray();
    var ends = meetings.Select(m =&gt; m.End).ToArray();
    Array.Sort(starts);
    Array.Sort(ends);

    var ended = 0;
    var max = 0;

    for (var i = 0; i &lt; starts.Length; i++)
    {
        while (ends[ended] &lt;= starts[i])
        {
            ended++;
        }

        var started = i + 1;
        max = Math.Max(max, started - ended);
    }

    return max;
}</code></pre>
      <p>This method goes into the same class. It needs <code>System.Linq</code>, which many modern project templates import automatically.</p>
      <p>Two points deserve an explanation, because a careful interviewer will ask about them:</p>
      <ul>
        <li><strong>Why may you sort starts and ends separately?</strong> "I only need the number of meetings, not which ones they are. Started minus ended gives that number."</li>
        <li><strong>Can the while loop run past the end of the array?</strong> "No. The latest end is later than every start, because each meeting ends after it starts. So the loop stops there at the latest."</li>
      </ul>
      <p>The second answer depends on the assumption you agreed on at the beginning. Say that too: "In production code, I would check this rule when a meeting is created."</p>
      <p>The cost is now O(n log n) for sorting. The loop itself is O(n), because <code>ended</code> only moves forward. The two arrays need O(n) memory.</p>
    `,
    },
    {
      id: 'test-aloud',
      title: 'Test it aloud with real values',
      html: `
      <p>Do not say "that should work". Take one example and follow the variables. For the meetings 9-12, 10-11 and 11-13, the sorted starts are 9, 10, 11 and the sorted ends are 11, 12, 13.</p>
      <table>
        <thead><tr><th>Start</th><th>Started</th><th>Ended</th><th>Active</th><th>Max</th></tr></thead>
        <tbody>
          <tr><td>9</td><td>1</td><td>0</td><td>1</td><td>1</td></tr>
          <tr><td>10</td><td>2</td><td>0</td><td>2</td><td>2</td></tr>
          <tr><td>11</td><td>3</td><td>1</td><td>2</td><td>2</td></tr>
        </tbody>
      </table>
      <p>The result is 2, as expected. Then check the special cases quickly: "With an empty list, the loop does not run and the result is zero. With 9-10 and 10-11, the first meeting has ended when the second starts, so the maximum stays one."</p>
      <p>If you can run code, turn your table into checks:</p>
      <pre><code>var cases = new (Meeting[] Input, int Expected)[]
{
    ([], 0),
    ([new(9, 10), new(10, 11)], 1),
    ([new(9, 12), new(10, 11), new(11, 13)], 2),
    ([new(9, 12), new(9, 12), new(9, 12)], 3),
};

foreach (var (input, expected) in cases)
{
    var actual = MeetingCounter.MaxOverlap(input);
    Console.WriteLine(actual == expected
        ? "ok"
        : $"expected {expected}, got {actual}");
}</code></pre>
      <p>The short array syntax needs C# 12 or later. If the editor uses an older version, write <code>new Meeting[] { ... }</code> instead.</p>
    `,
    },
    {
      id: 'hints-and-errors',
      title: 'Handle hints and errors calmly',
      html: `
      <p>A hint is information, not a bad mark by itself. Stop typing, listen and say how it changes your plan:</p>
      <blockquote><p>"You asked if I need to know which meeting has ended. I do not, I only need the count. So I can sort the end times on their own."</p></blockquote>
      <p>If you do not understand the hint, ask about it: "Do you mean the sorting step or the comparison?" Do not say "yes, of course" and continue as before. The interviewer then has to repeat the hint.</p>
      <p>When your code gives a wrong result, avoid random changes. Use four sentences:</p>
      <ol>
        <li>"I expected 1, but I got 2."</li>
        <li>"This happens when one meeting ends exactly when the next one starts."</li>
        <li>"So the comparison of end and start is probably wrong."</li>
        <li>"It must be less-than-or-equal. I will change it and run all the examples again."</li>
      </ol>
      <p>When you are really stuck, summarize the situation and offer a next step:</p>
      <blockquote><p>"I have a correct solution with O(n²). I believe sorting helps, but I cannot see how to count the ends yet. I will try it on the small example by hand. If you have a hint, I am happy to take it."</p></blockquote>
      <p>If time runs out, say what is missing. "The method works for my examples. I have not yet handled invalid meetings, and I would add a test for that." A clear list of open points is better than fast, unfinished typing.</p>
    `,
    },
    {
      id: 'what-is-rated',
      title: 'What is rated apart from the solution',
      html: `
      <p>Companies use different scorecards, so ask what matters if you are unsure. These areas are common, and you can practice each of them:</p>
      <table>
        <thead><tr><th>Area</th><th>What you can show</th></tr></thead>
        <tbody>
          <tr><td>Understanding</td><td>You ask about unclear rules before you code.</td></tr>
          <tr><td>Problem solving</td><td>You compare at least two approaches and their costs.</td></tr>
          <tr><td>Code quality</td><td>Your names are clear and your methods are small.</td></tr>
          <tr><td>Testing</td><td>You find your own mistakes with examples.</td></tr>
          <tr><td>Cooperation</td><td>You use hints and explain disagreement politely.</td></tr>
        </tbody>
      </table>
      <p>To practice, choose an easy task and record your screen and voice for 30 minutes. Then listen to it once and note three things: the first moment when you were silent without explanation, the first decision you did not explain, and the first test you ran. Improve only one of them in the next session.</p>
      <p>Easy tasks are the right choice here. You are practicing how to speak, and a very hard problem takes all your attention. If English is not your first language, prepare a few sentences that you can always use:</p>
      <ul>
        <li>"Before I start, I would like to check one rule."</li>
        <li>"My first idea is simple but slow."</li>
        <li>"The trade-off is more memory for less time."</li>
        <li>"Let me test this with the smallest example."</li>
      </ul>
      <p>If this will be your first technical interview, continue with <a href="/guides/first-developer-job-interview">what is expected from juniors</a>.</p>
    `,
    },
  ],
};

export default guide;
