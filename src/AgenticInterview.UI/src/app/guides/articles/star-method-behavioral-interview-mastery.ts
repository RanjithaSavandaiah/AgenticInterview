import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'why-behavioral-interviews-matter',
      title: 'What behavioral questions are for',
      html: `
        <p>Behavioral questions start with words like "Tell me about a time when ..." or "Give me an example of ...". The interviewer does not want your opinion about teamwork. They want to hear what you did in a real situation, because that says more about you than a general statement.</p>
        <p>Every such question has a skill behind it. If you know the skill, you can choose a fitting story, even when the wording is unusual.</p>
        <table>
          <thead><tr><th>Question</th><th>Skill behind it</th></tr></thead>
          <tbody>
            <tr><td>Tell me about a disagreement with a colleague.</td><td>Listening, arguing with facts, moving on after a decision</td></tr>
            <tr><td>Describe a mistake you made.</td><td>Honesty, learning, preventing a repetition</td></tr>
            <tr><td>When did you have too much to do?</td><td>Setting priorities and telling others early</td></tr>
            <tr><td>Tell me about something you improved without being asked.</td><td>Initiative and sense of what matters</td></tr>
          </tbody>
        </table>
        <p>Before an interview, read the job advert and underline the skills it repeats. "Works closely with product managers" or "takes ownership" will very likely turn into a question.</p>
      `,
    },
    {
      id: 'anatomy-of-star',
      title: 'The four parts of a STAR answer',
      html: `
        <p>STAR stands for situation, task, action and result. It keeps you from losing the thread, and it gives the interviewer the facts in an order that is easy to follow.</p>
        <div class="guide-callout">
          <h4>A plan for two minutes</h4>
          <ul>
            <li><strong>Situation, 20 seconds:</strong> Where were you, and what was the problem? Only what is needed to understand the rest.</li>
            <li><strong>Task, 10 seconds:</strong> What were you responsible for?</li>
            <li><strong>Action, 60 to 70 seconds:</strong> What did you do, step by step, and why this way?</li>
            <li><strong>Result, 20 to 30 seconds:</strong> What changed, and what did you learn?</li>
          </ul>
        </div>
        <p>The action is the longest part. Many people spend most of the time on the background, because it is comfortable to tell. The interviewer then has to ask, "And what did you do?" If you hear that question, your situation was too long.</p>
        <p>Say "I" for what you did and "we" for what the team did. Both are fine. "We decided to split the service, and I designed the first interface and wrote the migration" is modest and clear at the same time.</p>
      `,
    },
    {
      id: 'weak-and-strong-version',
      title: 'The same story, weak and strong',
      html: `
        <p>The question is: "Tell me about a time you disagreed with a colleague." Both answers describe the same invented project.</p>
        <h3>Weak version</h3>
        <blockquote><p>"We had a discussion about microservices once. Some people wanted them and I did not think it was a good idea. We talked about it a lot, and in the end we found a compromise that everybody was happy with. Communication is really important in such cases."</p></blockquote>
        <p>Nothing here is wrong, but nothing can be checked either. Who wanted what? What did this person do? What was the compromise? The last sentence is a general truth instead of a result.</p>
        <h3>Strong version</h3>
        <blockquote><p>"Last year our team of four had to rebuild the order module. A senior colleague wanted to split it into three services. I was responsible for operations, and I was worried that we would spend more time on deployment and tracing than on features.</p>
        <p>I first asked him what he wanted to achieve. His real concern was that the invoicing part changed every week and kept breaking the rest. So I suggested that we compare two options for that problem: a separate service, and a module with a clear interface inside the same application. I took two days to build a small version of the second option and wrote down what each would cost us to operate.</p>
        <p>We went through the list together and chose the module, with the agreement to look at it again after three months. The invoicing changes stopped breaking other parts. After three months we kept it. What I took from it is to ask for the problem behind a proposal before I argue against the proposal."</p></blockquote>
        <p><strong>What makes the difference:</strong> The colleague is described with respect. The turning point is a question, not a victory. The result is observable, and the lesson is specific enough to be believed.</p>
      `,
    },
    {
      id: 'practice-framework',
      title: 'Build a story bank in one evening',
      html: `
        <p>You cannot prepare an answer for every question. You can prepare six to eight stories that cover most of them. Write one line per story first, then add notes.</p>
        <ol>
          <li>List projects, incidents and conflicts of the last three years. Ten minutes, no filter.</li>
          <li>Mark those where your own part was clear and you remember details.</li>
          <li>Give each story two or three skills from the table above.</li>
          <li>Check for gaps. Most people lack a story about a mistake and one about unclear requirements.</li>
          <li>Write five keywords per story: the problem, your task, two decisions, the result.</li>
        </ol>
        <table>
          <thead><tr><th>Story</th><th>Skills</th><th>Keywords</th></tr></thead>
          <tbody>
            <tr><td>Slow release process</td><td>Initiative, persuading others</td><td>one day per release, measured steps, nightly tests, showed numbers, several releases a week</td></tr>
            <tr><td>Deleted test data</td><td>Mistake, learning</td><td>wrong window, told team at once, restored, separate accounts, checklist</td></tr>
            <tr><td>New reporting tool</td><td>Unclear requirements</td><td>three wishes, two user calls, paper sketch, smaller first version</td></tr>
          </tbody>
        </table>
        <p>Do not write full sentences. A text learned by heart sounds like one, and it falls apart at the first interruption. Tell each story aloud twice with different words instead.</p>
      `,
    },
    {
      id: 'quantifying-results',
      title: 'Results when you have no numbers',
      html: `
        <p>Numbers help, but only true ones that you can explain. If you say "40 percent faster", expect the question "How did you measure that?" When you have no measurement, there are other honest ways to show a result.</p>
        <ul>
          <li><strong>Before and after:</strong> "Before, two people had to check every invoice by hand. Afterwards one looked at the exceptions."</li>
          <li><strong>Frequency:</strong> "The problem came up every week. In the following six months I remember it once."</li>
          <li><strong>Behavior of others:</strong> "Two other teams asked for the template and still use it."</li>
          <li><strong>A decision:</strong> "Because of the comparison, we did not buy the tool."</li>
          <li><strong>An estimate, marked as one:</strong> "I would estimate that it saved each of us an hour a week. We did not measure it."</li>
        </ul>
        <p>A result can also be negative. "We stopped the project after four weeks, and that was the right decision because ..." is a good ending if you can explain it.</p>
      `,
    },
    {
      id: 'follow-up-questions',
      title: 'Follow-up questions to expect',
      html: `
        <p>A good interviewer does not leave it at your first answer. Follow-ups show whether the story is really yours. Prepare these for each story:</p>
        <ul>
          <li>What exactly was your part?</li>
          <li>Which other option did you consider, and why did you reject it?</li>
          <li>How did the other person see it?</li>
          <li>What would you do differently today?</li>
          <li>How do you know that it worked?</li>
        </ul>
        <p>If you do not remember a detail, say so: "I do not remember the exact number. It was between ten and twenty services." That is more convincing than a precise invention. If you need a moment, take it: "Let me think about how she would describe it."</p>
        <p>Practicing alone, you will miss follow-ups, because nobody asks them. Ask a friend to interrupt you, or take a mock interview.</p>
      `,
    },
    {
      id: 'pitfalls-to-avoid',
      title: 'Common mistakes and how to correct them',
      html: `
        <table>
          <thead><tr><th>Mistake</th><th>Better</th></tr></thead>
          <tbody>
            <tr><td>"I always try to communicate openly."</td><td>One occasion: "In March, when the deadline moved, I ..."</td></tr>
            <tr><td>A colleague is the villain of the story.</td><td>Explain their reason first, then yours.</td></tr>
            <tr><td>A mistake that is a hidden strength ("I work too much").</td><td>A real, limited mistake with a change that followed.</td></tr>
            <tr><td>A confidential detail of a former employer.</td><td>"A large customer in the energy sector" is enough.</td></tr>
            <tr><td>Five minutes without a break.</td><td>Two minutes, then: "Shall I go into the technical part?"</td></tr>
            <tr><td>The story does not fit the question.</td><td>Ask: "Do you mean a conflict within the team, or with a customer?"</td></tr>
          </tbody>
        </table>
        <p>If you have little work experience, stories from studies, volunteering or a side job are valid. A group project in which one person did not deliver contains the same skills as a conflict at work. For more on that, see <a href="/guides/first-developer-job-interview">your first developer job interview</a>.</p>
        <p>One last check before the interview: tell your best story to somebody outside your field. If they can say afterwards what the problem was, what you did and how it ended, the answer is ready.</p>
      `,
    },
  ],
};

export default guide;
