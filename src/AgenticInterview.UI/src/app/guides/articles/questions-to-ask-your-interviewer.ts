import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'choose-questions-that-help-you-decide',
      title: 'Choose questions that help you decide',
      html: `
      <p>Near the end of most interviews you will hear: "Do you have any questions for us?" This part is for you. You may spend several years in this job, and you have only a few hours to find out what it is like.</p>
      <p>A good question passes a simple test: <strong>could the answer change your decision?</strong> If not, leave it out. A question that only shows how much you have read about the company rarely tells you anything.</p>
      <p>Start with your own needs. Write down the three things that made your last job good or bad. Then turn each one into a question:</p>
      <table>
        <thead><tr><th>What matters to you</th><th>Question</th></tr></thead>
        <tbody>
          <tr><td>Time to concentrate</td><td>"What did your calendar look like last Tuesday?"</td></tr>
          <tr><td>Learning from others</td><td>"When did you last learn something from a code review here?"</td></tr>
          <tr><td>Quiet evenings</td><td>"How often was someone called outside working hours in the last month?"</td></tr>
          <tr><td>Influence on the product</td><td>"Can you give me an example of an idea from a developer that was built?"</td></tr>
        </tbody>
      </table>
      <p>All four ask about something that has already happened. "Do you have a good work-life balance?" invites a yes. "What happened last month?" invites a story, and stories are harder to polish.</p>
    `,
    },
    {
      id: 'questions-for-recruiters',
      title: 'Questions for the recruiter',
      html: `
      <p>A recruiter usually knows the process, the conditions and the reason for the vacancy. Detailed technical questions are better kept for later. Ask here:</p>
      <ul>
        <li><strong>"What are the next steps, and when can I expect to hear from you?"</strong> You learn how organized the process is, and you know when a polite reminder is fine.</li>
        <li><strong>"Is this a new position, or are you replacing someone?"</strong> A new position can mean growth and also unclear tasks. A replacement leads to a useful second question: "What did that person do well that you would like to keep?"</li>
        <li><strong>"What is the salary range for this role?"</strong> It is reasonable to ask this early, so that nobody loses time. The guide on <a href="/guides/salary-negotiation-for-developers">salary negotiation</a> covers what to say after the answer.</li>
        <li><strong>"How many days in the office are expected, and is that written in the contract?"</strong> A habit can change quickly. A contract usually cannot be changed so easily.</li>
        <li><strong>"What was missing in candidates who were not successful so far?"</strong> The answer tells you what to show in the next round.</li>
      </ul>
      <p>If the recruiter works for an agency, add: "Are you working directly with the company, and have you filled roles there before?" This shows you how reliable the details are.</p>
    `,
    },
    {
      id: 'questions-for-engineers',
      title: 'Questions for engineers on the team',
      html: `
      <p>Future colleagues can tell you about the daily work. Ask about one concrete change, and follow it from idea to production.</p>
      <table>
        <thead><tr><th>Question</th><th>What the answer reveals</th></tr></thead>
        <tbody>
          <tr><td>"Take the last feature you finished. How did it get from the first idea to the users?"</td><td>Planning, reviews, testing and release habits in one story</td></tr>
          <tr><td>"How long does it take from a merged change until it is live?"</td><td>State of automation, fear of releases</td></tr>
          <tr><td>"Which part of the code do people avoid, and why?"</td><td>Technical debt, and whether people may speak about it openly</td></tr>
          <tr><td>"What happened after the last serious incident?"</td><td>Whether the team looks for causes or for a guilty person</td></tr>
          <tr><td>"What was the first task of the last person who joined?"</td><td>How new people are introduced</td></tr>
          <tr><td>"What would you change here if you could decide alone?"</td><td>Current frustration, and how big it is</td></tr>
        </tbody>
      </table>
      <p>Then listen for detail. "We test a lot" is an opinion. "Every pull request runs the unit tests, and two of us check the payment flow by hand before a release" is information. If the first answer is general, ask kindly: "Could you give me an example?"</p>
      <p>Every code base has old parts. An engineer who can describe a problem and the plan for it is often a better sign than one who says that everything is perfect.</p>
    `,
    },
    {
      id: 'questions-for-managers',
      title: 'Questions for your future manager',
      html: `
      <p>Your manager has a large influence on your tasks, your feedback and your salary. Use the time to learn how this person works.</p>
      <ul>
        <li><strong>"What should the person in this role have achieved after six months?"</strong> A clear answer means that somebody has thought about the job. If the answer is vague, ask: "What would be the first project?"</li>
        <li><strong>"How do you give feedback, and how often?"</strong> Listen for something regular, such as a meeting every two weeks. "My door is always open" often means that you have to start every conversation.</li>
        <li><strong>"Can you tell me about someone in your team who took on more responsibility? How did that happen?"</strong> This shows whether development is real or only a line in the advert.</li>
        <li><strong>"When product and engineering disagree about a deadline, how is it decided?"</strong> The answer shows how much weight technical arguments have.</li>
        <li><strong>"What is the hardest thing about this role?"</strong> It gives you a realistic view, and a chance to say how you have handled something similar.</li>
      </ul>
      <p>For a lead position, add questions about your freedom to act: "Which decisions could I make alone, and which would need your approval?" and "Is the budget for the team fixed for this year?"</p>
    `,
    },
    {
      id: 'warning-signs',
      title: 'Warning signs and how to check them',
      html: `
      <p>One strange answer does not prove anything. People get nervous, and some do not know the details. Treat a warning sign as a reason to ask again, possibly someone else.</p>
      <table>
        <thead><tr><th>You hear</th><th>Possible meaning</th><th>Next question</th></tr></thead>
        <tbody>
          <tr><td>"We are like a family."</td><td>Friendly team, or weak limits</td><td>"How do you handle it when someone cannot take on more work?"</td></tr>
          <tr><td>"You need to be able to work under pressure."</td><td>Busy season, or constant overload</td><td>"When was the last stressful phase, and how long did it last?"</td></tr>
          <tr><td>"Priorities change quickly here."</td><td>Close to customers, or no plan</td><td>"What did you plan for this quarter, and what changed?"</td></tr>
          <tr><td>"We do not have time for tests at the moment."</td><td>Short emergency, or a habit</td><td>"What would have to happen before you could change that?"</td></tr>
          <tr><td>Three people describe three different jobs</td><td>The role is not defined yet</td><td>"Who decides what I work on in the first three months?"</td></tr>
        </tbody>
      </table>
      <p>Take it more seriously if people avoid the same subject several times, speak badly about former employees, or push you to sign before you have the terms in writing. You can say: "I am interested. I need the written offer and two days to read it."</p>
      <p>A useful method is to ask two people the same question. If the manager says "almost no overtime" and the engineer pauses for a long time, you know what to discuss before you accept.</p>
    `,
    },
    {
      id: 'questions-to-avoid',
      title: 'Questions to avoid or to ask differently',
      html: `
      <p>Few questions are forbidden. The problem is usually the timing, the wording or the person.</p>
      <ul>
        <li><strong>Facts from the front page of the website.</strong> Instead of "What does your company do?", ask "Your website mentions hospitals and pharmacies. Which of them does this team work for?"</li>
        <li><strong>"How did I do?"</strong> Many interviewers may not answer before they have talked to others. Try: "Is there anything in my experience you would like me to explain further?"</li>
        <li><strong>"How soon can I be promoted?"</strong> It can sound as if the job itself does not interest you. Ask: "How do people grow in this role?"</li>
        <li><strong>Questions with a hidden attack.</strong> "Why is your app so slow?" becomes "I noticed that the first page takes some seconds to load. Is performance a topic for the team at the moment?"</li>
        <li><strong>Private questions to the interviewer.</strong> "What do you like about working here?" is fine. Questions about family or health are not.</li>
      </ul>
      <p>Holidays, working hours and overtime are legitimate subjects. They fit best with the recruiter or at the offer stage. If the answer decides whether you continue at all, for example because you need part-time hours, raise it early: "I am looking for a role with 30 hours. Is that possible here?"</p>
    `,
    },
    {
      id: 'use-the-last-ten-minutes',
      title: 'Use the last ten minutes well',
      html: `
      <p>Prepare five questions, because some will be answered during the interview. Put them in order, with the most important first. In ten minutes you will often get through two or three.</p>
      <p>Have them on paper. It is fine to say: "I wrote down a few questions. May I have a look?" If everything on your list has been covered, use what you heard: "You said earlier that you are changing the deployment process. What is the biggest problem you want to solve with that?"</p>
      <p>If there is no time left, say: "I still have two questions about the team. Could I send them by email, or is there a chance to talk to someone briefly?" The reaction is also information.</p>
      <p>Write down the answers on the same day, in the words that were used. When you have two offers later, these notes will be more reliable than your memory.</p>
      <div class="guide-callout"><h4>A set of five to copy</h4><ol>
        <li>"What should be different in six months because I joined?"</li>
        <li>"How did the last feature get to production?"</li>
        <li>"What is the hardest part of this job?"</li>
        <li>"What happened after the last incident?"</li>
        <li>"What are the next steps?"</li>
      </ol></div>
    `,
    },
  ],
};

export default guide;
