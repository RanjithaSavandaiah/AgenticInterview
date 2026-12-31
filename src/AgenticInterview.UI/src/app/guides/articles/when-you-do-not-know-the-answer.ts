import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'four-kinds-of-not-knowing',
      title: 'Four kinds of not knowing',
      html: `
      <p>Sooner or later an interviewer will ask something you cannot answer at once. Sometimes this is planned: a question can become harder until you reach your limit, because the limit shows how you work.</p>
      <p>First decide which kind of problem you have. The right reaction depends on it.</p>
      <table>
        <thead><tr><th>Situation</th><th>Best reaction</th><th>First sentence</th></tr></thead>
        <tbody>
          <tr><td>You do not understand the question</td><td>Clarify</td><td>"Do you mean the load on the database or on the web server?"</td></tr>
          <tr><td>You know a part of it</td><td>Say what you know and mark the border</td><td>"I know how it behaves, but not how it is implemented."</td></tr>
          <tr><td>You could work it out</td><td>Think aloud</td><td>"I have not solved this before. Let me start with a small example."</td></tr>
          <tr><td>You have no idea</td><td>Say so and offer something close</td><td>"I have not worked with that. The nearest thing I know is ..."</td></tr>
        </tbody>
      </table>
      <p>The fourth case is less frequent than it feels. Before you say "I do not know", ask yourself: What is this for? Which problem would exist without it? Have you used something similar?</p>
      <p>Exercise for today: take three terms from the job advert that you cannot explain well. Decide for each one which row of the table applies, and say the first sentence aloud.</p>
    `,
    },
    {
      id: 'clarify-first',
      title: 'Clarify the question first',
      html: `
      <p>Many interview questions are open on purpose. "How would you make this page faster?" cannot be answered well without more information. A clarifying question is part of the work, not a trick to win time.</p>
      <p>Good clarifying questions reduce the number of possible answers:</p>
      <ul>
        <li><strong>Goal:</strong> "Is the aim a faster first load or faster reactions after a click?"</li>
        <li><strong>Size:</strong> "Are we talking about a thousand records or a hundred million?"</li>
        <li><strong>Limits:</strong> "May I change the database schema, or only the code?"</li>
        <li><strong>Terms:</strong> "When you say 'consistent', do you mean that every user sees the new value immediately?"</li>
        <li><strong>Depth:</strong> "Would you like an overview, or shall I go into the details of one part?"</li>
      </ul>
      <p>Two or three questions are usually enough. After that, make an assumption and say it: "I will assume about ten thousand users and one database. If that is wrong, please correct me."</p>
      <p>If you know the general subject but not a word in the question, ask directly: "I am not sure what you mean by 'fencing token'. Could you explain it in one sentence?" This can turn an impossible question into one you can reason about.</p>
    `,
    },
    {
      id: 'think-aloud',
      title: 'Think aloud in a useful way',
      html: `
      <p>If you are silent for two minutes and then give a wrong answer, the interviewer has seen only the wrong answer. If you explain your steps, they also see your reasoning, and they can give you a hint at the right moment.</p>
      <p>Thinking aloud does not mean saying every word in your head. Report the important steps:</p>
      <ol>
        <li><strong>What you know:</strong> "The input is sorted, so I can probably use that."</li>
        <li><strong>What you try:</strong> "I will first take the simple solution with two loops."</li>
        <li><strong>What you notice:</strong> "This would need about n squared steps. For a million entries that is too slow."</li>
        <li><strong>What you decide:</strong> "So I will try two pointers, one from each end."</li>
      </ol>
      <p>You may also ask for quiet: "I would like to think for thirty seconds and then explain my idea." Then keep to it. After the thirty seconds, share what you have, even if it is not finished: "I have two ideas. The first one is simple but slow."</p>
      <p>To practice, solve a small problem while recording your voice. Then listen without looking at the code. Can you follow what happened? If there is a long gap, note what you were thinking there, and turn it into one sentence.</p>
    `,
    },
    {
      id: 'narrow-it-down',
      title: 'Example: narrow a problem down',
      html: `
      <p>Questions about errors and slow systems look difficult because the cause could be anywhere. You do not have to guess the cause. Show how you would divide the problem. The dialogue is an invented example.</p>
      <blockquote>
        <p><strong>Interviewer:</strong> "Some customers say that our order page is slow. What do you do?"</p>
        <p><strong>Candidate:</strong> "I cannot name the cause yet, so I would narrow it down. Is it slow for all customers or only for some of them?"</p>
        <p><strong>Interviewer:</strong> "Only for some."</p>
        <p><strong>Candidate:</strong> "Then I would look for what they have in common: region, browser, or the amount of data. Do we know how many orders they have?"</p>
        <p><strong>Interviewer:</strong> "They are mostly large customers with thousands of orders."</p>
        <p><strong>Candidate:</strong> "That points to the amount of data. I would open the page for one of them and compare the time in the browser with the time on the server. If the server is slow, I would look at the queries. I would check whether the page loads all orders at once, and whether there is one extra query per order."</p>
        <p><strong>Interviewer:</strong> "It is one extra query per order."</p>
        <p><strong>Candidate:</strong> "Then I would load the needed data in one query and add paging. Afterwards I would measure the same customer again."</p>
      </blockquote>
      <p>Each question removes a part of the search area, and each step has a reason.</p>
      <p>Use these four cuts for your own practice: all users or some? Always or sometimes? Since a certain change or since the beginning? Client, network, server or database?</p>
    `,
    },
    {
      id: 'be-honest-about-gaps',
      title: 'Example: be honest about a gap',
      html: `
      <p>Bluffing is risky. The next question usually goes deeper, and then the interviewer doubts your correct answers too. An honest answer has three parts: the border of your knowledge, what you do know, and how you would close the gap.</p>
      <blockquote>
        <p><strong>Interviewer:</strong> "How does optimistic locking work in the framework you use?"</p>
        <p><strong>Candidate:</strong> "I have not configured it myself, so I cannot tell you the exact setting. I know the idea. You do not lock the row while the user edits it. You store a version number, and when you save, you check that the version is still the same. If it changed, somebody else was faster, and the update is refused."</p>
        <p><strong>Interviewer:</strong> "And what should the application do then?"</p>
        <p><strong>Candidate:</strong> "It depends on the data. For a text that two people edited, I would show both versions and let the user decide. For a counter, I would read the new value and try again. I would look up in the documentation how the framework reports the conflict."</p>
      </blockquote>
      <p>Compare that with two weaker answers. "No idea, sorry" hides what the candidate does know. "The framework does that automatically" sounds safe, but it is a guess and closes the subject.</p>
      <p>Mark how sure you are. These phrases are short and clear:</p>
      <ul>
        <li>"I am sure about this part: ..."</li>
        <li>"I think so, but I would check it: ..."</li>
        <li>"This is a guess: ..."</li>
        <li>"I have read about it, but I have not used it."</li>
      </ul>
    `,
    },
    {
      id: 'coding-task-example',
      title: 'Example: stuck in a coding task',
      html: `
      <p>Suppose you get this task: "You have a list of meetings with start and end times. How many rooms do you need?" You do not see the solution. Make the problem small and do it by hand:</p>
      <pre><code>A  09:00 - 10:00
B  09:30 - 11:00
C  10:00 - 12:00</code></pre>
      <p>You could say: "At 9:30, A and B run at the same time, so I need two rooms. At 10:00, A ends and C starts. If a room can be used again immediately, C takes the room of A. So the answer is two. Is it correct that a room is free at the moment a meeting ends?"</p>
      <p>Then describe what you did in general words: "I went through the day in order. At every start I needed one more room, and at every end one less. The answer is the highest number at any moment." This already is an algorithm:</p>
      <ol>
        <li>Turn each meeting into two events: start (+1) and end (-1).</li>
        <li>Sort the events by time. At the same time, handle ends before starts.</li>
        <li>Add up the values and remember the maximum.</li>
      </ol>
      <p>Sorting is the most expensive step, so the solution needs O(n log n) time.</p>
      <p>If you are still stuck after a small example, try one of these: solve a simpler version, write the slow solution first, or ask about your direction: "I am thinking about sorting by start time. Does that go in a sensible direction?"</p>
      <p>When you get a hint, use it visibly: "So the order of the end times matters. Then I can sort them separately."</p>
    `,
    },
    {
      id: 'how-interviewers-rate-it',
      title: 'How interviewers may rate it',
      html: `
      <p>Every company has its own criteria, and some questions simply need a correct answer. If the job requires daily work with SQL, a basic question about joins matters. For harder questions, interviewers often write down how you got there. Their notes could look like this:</p>
      <table>
        <thead><tr><th>Helps you</th><th>Hurts you</th></tr></thead>
        <tbody>
          <tr><td>Asks for the missing facts</td><td>Starts at once and solves a different problem</td></tr>
          <tr><td>Separates knowledge from guesses</td><td>States a wrong fact with full certainty</td></tr>
          <tr><td>Takes a hint and builds on it</td><td>Ignores the hint or argues against it</td></tr>
          <tr><td>Finds a mistake and corrects it</td><td>Notices a mistake and hides it</td></tr>
          <tr><td>Knows when to look something up</td><td>Has no idea how to continue</td></tr>
        </tbody>
      </table>
      <p>The level of the role matters too. A junior developer may have more gaps. A senior developer is expected to explain the risk of a gap: "I do not know the limits of this service. I would test it with realistic data before we decide, because changing it later would be expensive."</p>
      <p>Honesty does not replace preparation. If you have to say "I have not used that" for most of the main requirements, the role may not fit yet.</p>
      <p>After the interview, look up what you did not know. If it was important, add one or two sentences to your thank-you message: "I looked up the locking question. The version check is part of the update statement itself, which is the detail I was missing." Keep it short, and send it only if it is correct.</p>
      <div class="guide-callout"><h4>A sentence for each step</h4><ul>
        <li>Clarify: "Before I start, is it correct that ...?"</li>
        <li>Border: "I know this part, and I am not sure about that part."</li>
        <li>Next step: "To find out, I would first ..."</li>
        <li>Check: "Does this go in the direction you had in mind?"</li>
      </ul></div>
      <p>If the problem is nerves and not knowledge, continue with the guide on <a href="/guides/interview-nerves">interview nerves</a>.</p>
    `,
    },
  ],
};

export default guide;
