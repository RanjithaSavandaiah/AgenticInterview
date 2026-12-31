import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'first-hour',
      title: 'Write notes in the first hour',
      html: `
      <p>You forget details quickly after an interview, especially when you were nervous. Take 15 minutes before you talk to anyone about it. Write short lines, not a report.</p>
      <table>
        <thead><tr><th>Write down</th><th>Example</th></tr></thead>
        <tbody>
          <tr><td>People and roles</td><td>Team lead, one backend developer</td></tr>
          <tr><td>Questions you were asked</td><td>Slow query, conflict in a review, retry after a timeout</td></tr>
          <tr><td>Answers that went well</td><td>Example about the failed import</td></tr>
          <tr><td>Gaps</td><td>Could not explain isolation levels</td></tr>
          <tr><td>Facts about the job</td><td>On-call every sixth week, two office days</td></tr>
          <tr><td>Next step and date</td><td>Answer by Friday, 14 May, from the recruiter</td></tr>
        </tbody>
      </table>
      <p>Then add one line about your own impression: "Would I like to work with these people on a difficult day? Why?" This note is valuable later, when a salary figure is on the table and you no longer remember the conversation clearly.</p>
      <p>Your notes are for you. If you signed a confidentiality agreement or were asked not to share the tasks, do not publish them.</p>
      <p>Separate facts from fears. "They asked two follow-up questions about caching" is a fact. "They thought I was bad" is a guess. A silent interviewer may simply have been typing.</p>
    `,
    },
    {
      id: 'thank-you',
      title: 'Send a short thank-you message',
      html: `
      <p>A thank-you message is polite and gives you a chance to add something useful. How common it is depends on the country and company. It will not repair a weak interview, and many employers do not expect one. If you send it, do so on the same or the next working day.</p>
      <blockquote>
        <p><strong>Subject:</strong> Thank you for the conversation today</p>
        <p>Hello [name],</p>
        <p>Thank you for your time today. I enjoyed the discussion about how your team moves the invoice import to smaller services. It gave me a clear picture of the work.</p>
        <p>I am still very interested in the role. If you need anything else from me, please let me know.</p>
        <p>Kind regards,</p>
        <p>[your name]</p>
      </blockquote>
      <p>Replace the middle sentence with a real detail from your notes. If you have none, leave it out. A general compliment adds nothing.</p>
      <p>You can correct one important mistake, if you do it briefly:</p>
      <blockquote><p>One short addition: I said that a left join with a condition in WHERE keeps all customers. That was wrong. The condition belongs in ON. I checked it afterwards with a small example.</p></blockquote>
      <p>Do not send a list of better answers. One correction shows care. Five corrections make the reader repeat the interview.</p>
    `,
    },
    {
      id: 'follow-up',
      title: 'Know when to ask again',
      html: `
      <p>The best time to prepare a follow-up is the end of the interview. Ask: "When can I expect to hear from you, and whom may I contact if I have a question?" Then you have a date instead of a feeling.</p>
      <table>
        <thead><tr><th>Situation</th><th>What to do</th></tr></thead>
        <tbody>
          <tr><td>They gave you a date</td><td>Wait until one or two working days after it</td></tr>
          <tr><td>They gave you no date</td><td>Ask after about one week</td></tr>
          <tr><td>No reply to your question</td><td>Ask once more after another week</td></tr>
          <tr><td>Still no reply</td><td>Continue with other applications</td></tr>
          <tr><td>You have another offer</td><td>Write at once and give the deadline</td></tr>
        </tbody>
      </table>
      <p>These periods are a suggestion, not a rule. Holidays or sick leave can slow down any team.</p>
      <blockquote>
        <p><strong>Subject:</strong> Backend developer role, next steps</p>
        <p>Hello [name],</p>
        <p>We spoke on 4 May about the backend developer role. You expected a decision by last Friday, so I would like to ask if there is any news. I am still interested.</p>
        <p>Kind regards,</p>
        <p>[your name]</p>
      </blockquote>
      <p>If you have another offer, be factual:</p>
      <blockquote><p>I have received another offer and need to answer by Thursday, 20 May. Your role is still very interesting to me. Is it possible to get your decision before then? If not, I understand.</p></blockquote>
      <p>Never invent an offer to create pressure. You might be asked about it, and the company may simply let you go.</p>
    `,
    },
    {
      id: 'use-feedback',
      title: 'Ask for feedback and use it',
      html: `
      <p>Some companies do not give detailed feedback, often because of internal rules. You can still ask. A small question is easier to answer than "What did I do wrong?"</p>
      <blockquote>
        <p>Hello [name],</p>
        <p>Thank you for letting me know, and for the time your team spent with me. I would like to improve for future interviews. Is there one topic I should work on first? A short answer would already help me.</p>
        <p>Kind regards,</p>
        <p>[your name]</p>
      </blockquote>
      <p>Do not argue with the reply, even if it seems unfair. Compare it with your notes and turn it into one exercise:</p>
      <table>
        <thead><tr><th>Feedback</th><th>Possible meaning</th><th>Exercise for this week</th></tr></thead>
        <tbody>
          <tr><td>"Not enough depth in databases"</td><td>You knew terms but not the reasons</td><td>Explain three query plans from <a href="/guides/sql-interview-guide">the SQL guide</a> aloud</td></tr>
          <tr><td>"Hard to follow your solution"</td><td>You coded in silence or changed direction without saying so</td><td>Record one easy task and <a href="/guides/live-coding-interview-communication">explain each decision</a></td></tr>
          <tr><td>"We need more experience"</td><td>The level did not fit, or another person had done this work before</td><td>Check the level of the next jobs you apply for</td></tr>
        </tbody>
      </table>
      <p>One opinion is one signal. If you hear the same point from two or three companies, give it priority. If you get no feedback, choose the biggest gap from your own notes and try it again in a mock interview.</p>
    `,
    },
    {
      id: 'rejection',
      title: 'Handle a rejection',
      html: `
      <p>A rejection hurts, even when you were not sure about the job. It tells you that this company did not choose you for this role at this time. It does not tell you the exact reason. There may have been one place and two suitable people, or the budget may have changed.</p>
      <p>Give yourself the evening. Reply the next day if you want to stay in contact:</p>
      <blockquote>
        <p>Hello [name],</p>
        <p>Thank you for telling me. I am disappointed, but I enjoyed meeting the team and learning about your work. If a similar role opens later, I would be happy to hear from you.</p>
        <p>All the best for the project,</p>
        <p>[your name]</p>
      </blockquote>
      <p>Then do three small things:</p>
      <ol>
        <li>Look up one question you could not answer, and write the answer in your own words.</li>
        <li>Improve one example story that felt too long or unclear.</li>
        <li>Send or prepare one other application, so that your search does not depend on a single company.</li>
      </ol>
      <p>Look at where your applications stop. If you rarely get a first conversation, work on <a href="/guides/developer-resume-that-gets-interviews">your resume</a> and on the choice of jobs. If you often stop after the technical round, practice that round. If you reach the final round several times, your base is probably good. Check how you explain your interest in the role and what you ask the team.</p>
      <p>If the search affects your sleep or health for a longer time, take a planned break and talk to someone you trust or a professional.</p>
    `,
    },
    {
      id: 'compare-offers',
      title: 'Compare offers fairly',
      html: `
      <p>Thank the company, and ask for the full offer in writing before you decide. Ask for a clear period to think:</p>
      <blockquote>
        <p>Hello [name],</p>
        <p>Thank you very much for the offer. I am happy about it and would like to read everything carefully. May I give you my answer by Wednesday, 26 May? Could you also tell me how on-call work is paid?</p>
        <p>Kind regards,</p>
        <p>[your name]</p>
      </blockquote>
      <p>Compare payment that comes every year separately from payment that comes once. This example uses invented figures:</p>
      <table>
        <thead><tr><th>Per year, before tax</th><th>Offer A</th><th>Offer B</th></tr></thead>
        <tbody>
          <tr><td>Base salary</td><td>60,000</td><td>56,000</td></tr>
          <tr><td>Guaranteed bonus</td><td>0</td><td>3,000</td></tr>
          <tr><td>Employer pension payment</td><td>1,000</td><td>3,500</td></tr>
          <tr><td><strong>Fixed total per year</strong></td><td><strong>61,000</strong></td><td><strong>62,500</strong></td></tr>
          <tr><td>One-time joining bonus</td><td>4,000</td><td>0</td></tr>
        </tbody>
      </table>
      <p>Offer A gives more in the first year: 65,000 against 62,500. From the second year, offer B is 1,500 higher. Do not add a bonus that is only possible, or company shares that you cannot sell yet, as if they were salary. Tax and social payments depend on your country.</p>
      <p>Then compare daily life: tasks, manager, working hours, on-call duty, travel time, holidays, contract length and notice period. Choose your three most important points before you look at the offers again. If one of them is missing in both, you do not have to choose the better of two poor options, as long as your situation allows you to wait.</p>
    `,
    },
    {
      id: 'answer-an-offer',
      title: 'Accept or decline in a professional way',
      html: `
      <p>Do not resign from your current job because of a friendly phone call. Wait until you have a signed contract, or a written offer that is binding where you live. Read the conditions too. An offer may depend on a background check or a work permit. For legal questions, ask a local adviser or a union.</p>
      <p>To accept:</p>
      <blockquote>
        <p>Hello [name],</p>
        <p>I am happy to accept the offer for the backend developer role, with a base salary of [amount] and a start date of 1 August, as described in your letter of 20 May. Please send me the contract and tell me what you need from me.</p>
        <p>Kind regards,</p>
        <p>[your name]</p>
      </blockquote>
      <p>Repeat the main conditions as in this example. If something is different from what you discussed, it becomes visible now and not on your first day.</p>
      <p>To decline:</p>
      <blockquote>
        <p>Hello [name],</p>
        <p>Thank you for the offer and for the good conversations. After careful thought, I have decided to accept another role that fits my current plans better. I appreciate the time you and the team gave me, and I wish you success with the project.</p>
        <p>Kind regards,</p>
        <p>[your name]</p>
      </blockquote>
      <p>You do not need to name the other company or its salary. After you accept, tell the other companies on the same day that you are leaving their process. This saves their time, and another candidate may be waiting for that place.</p>
      <p>Keep your notes from all interviews. They contain real questions, your strongest examples and the reasons for your decision. They will be useful the next time you look for a job.</p>
    `,
    },
  ],
};

export default guide;
