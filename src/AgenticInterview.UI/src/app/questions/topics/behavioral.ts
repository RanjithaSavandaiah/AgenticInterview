import type { QuestionTopic } from '../question.model';

const topic: QuestionTopic = {
  slug: 'behavioral',
  title: 'Behavioral questions',
  description:
    'Behavioral interview questions with example answers and explanations: mistakes, conflict, deadlines, feedback, uncertain decisions, influence and priorities.',
  introduction: `<p>Behavioral questions ask what you did in a real situation. The idea is that past actions say more about how you work than opinions do. Interviewers often use a scorecard, so they need clear facts: what happened, what you did, why, and what changed.</p>
<p>The STAR structure helps: situation, task, action, result. Keep the situation short and spend most of the time on your own actions. Two minutes is usually enough for the first answer. The interviewer will ask for details.</p>
<p>Prepare five or six true stories, not one text per question. A story about a late project may also show conflict, priorities or learning. For each one, note your decision, the alternatives and the result.</p>
<p>The answers below belong to fictional candidates. They show structure and level of detail. Do not repeat them as your own. Follow-up questions quickly show whether a story is real, and an honest small example is stronger than an impressive invented one.</p>`,
  questions: [
    {
      id: 'learned-something-quickly',
      question: 'Tell me about a time you had to learn something new quickly.',
      level: 'Junior',
      lookingFor: 'How you learn when time is short, and whether you know when to ask for help.',
      answer: `<p><strong>Example answer:</strong> "In my first month at a logistics company, a colleague became ill and I took over a small reporting task. It used SQL window functions, which I had never used. The report was due in four days.</p>
<p>I first asked my manager which three numbers mattered most. Then I spent one morning on the basics and tried each query on ten rows that I could check by hand. After two hours stuck on a running total, I asked a senior colleague and showed what I had already tried. She found the problem in a few minutes: my sort order was not unique.</p>
<p>I delivered the three main numbers on time and the remaining charts two days later. Afterwards I added my test rows and notes to the team wiki. The next person used them for a similar report."</p>
<p><strong>Why it works:</strong> The candidate reduces the scope, checks the work and asks for help with a prepared question. The answer also admits that part of the report came later. Your own example can be small. What matters is that the learning method is visible and that you can explain the subject when asked.</p>`,
      followUps: [
        'How did you know that your numbers were correct?',
        'How long do you usually try alone before you ask someone?',
        'What would you do differently with the same four days?',
      ],
    },
    {
      id: 'mistake-you-made',
      question: 'Describe a mistake you made at work. What did you do next?',
      level: 'Junior',
      lookingFor: 'Whether you take responsibility, limit the damage and change how you work.',
      answer: `<p><strong>Example answer:</strong> "I was preparing a customer newsletter and used an old export of the contact list. About 200 people who had unsubscribed received the email. I noticed it an hour later, when two of them replied.</p>
<p>I told my manager immediately, before I knew every detail. I stopped the second part of the mailing and compared both lists to find everyone affected. Our privacy contact advised us on the reply, and I sent a short apology the same day.</p>
<p>The cause was that I had saved exports on my computer and picked the wrong file. I suggested sending directly from the live list, where unsubscribed people are removed automatically. We changed the process that week, and I deleted my local copies. It has not happened again since."</p>
<p><strong>Why it works:</strong> The mistake is real and had consequences, but the candidate does not hide it or blame the tool. Reporting comes before explaining. The final change is to the process, not only a promise to be more careful. Avoid examples such as "I worked too hard". They suggest that you do not want to answer.</p>`,
      followUps: [
        'How did your manager react when you told them?',
        'Why had nobody noticed this risk before?',
        'What do you check now before a similar action?',
      ],
    },
    {
      id: 'disagreement-with-colleague',
      question: 'Tell me about a disagreement with a colleague about how to do the work.',
      level: 'Mid',
      lookingFor: 'Whether you can disagree on facts, listen, and support the final decision.',
      answer: `<p><strong>Example answer:</strong> "A colleague and I were building an import for supplier data. He wanted to reject a whole file if one row was wrong. I wanted to import the valid rows and report the others. Our comments in the review became longer and less friendly, so I asked for a short call.</p>
<p>I began by asking what he was worried about. In his last project, partly imported files had led to wrong stock levels, and nobody noticed for days. That was a good reason, and I had not known it. My concern was that suppliers often send files with one bad row, and staff would have to repeat the work.</p>
<p>We looked at the last 30 files together. In most cases the errors were in optional fields. We agreed to reject the file for errors in quantity or article number and to accept it with a warning for the rest. I wrote down the rule and he reviewed it."</p>
<p><strong>Why it works:</strong> The other person is described with respect and has a sensible reason. The candidate changes the channel, asks first and uses data. The result is not simply "I was right".</p>`,
      followUps: [
        'What would you have done if you had not reached an agreement?',
        'What did you learn about your own part in the conflict?',
        'How is your working relationship with this person now?',
      ],
    },
    {
      id: 'deadline-you-could-not-meet',
      question: 'Tell me about a time you realized you would miss a deadline.',
      level: 'Mid',
      lookingFor: 'How early you communicate bad news and whether you offer real options.',
      answer: `<p><strong>Example answer:</strong> "I was responsible for connecting our booking system to a new payment provider. The launch was planned in three weeks. After the first week, I saw that refunds worked differently from what the documents said. My new estimate was five weeks.</p>
<p>I did not wait for the weekly meeting. That afternoon I sent the product manager a short summary with the cause and three options: launch two weeks later, launch without automatic refunds, or keep the old provider for one country. I recommended the second option, because refunds were rare and the support team could process them by hand for a short time. I had already asked the support lead whether that was possible.</p>
<p>We launched on the planned date with manual refunds. The automatic version followed 16 days later. In the next project, I tested the least certain part in the first two days instead of leaving it for week two."</p>
<p><strong>Why it works:</strong> The message comes early and contains a recommendation, not only a problem. The candidate checked the effect on another team first. The last sentence shows a specific change in planning. An answer about working every weekend would show effort, but not planning.</p>`,
      followUps: [
        'How did you calculate the new estimate?',
        'What if the product manager had refused all three options?',
        'Was there a sign that you could have noticed earlier?',
      ],
    },
    {
      id: 'giving-difficult-feedback',
      question: 'Describe a time you had to give someone difficult feedback.',
      level: 'Mid',
      lookingFor: 'Whether you can be honest and specific while keeping the working relationship.',
      answer: `<p><strong>Example answer:</strong> "A teammate often interrupted people in our planning meetings. Two quieter colleagues had almost stopped speaking. He was very engaged, and I believed he did not notice the effect.</p>
<p>I asked for ten minutes in private on the same day. I described one situation: 'When Kim explained the test plan today, you answered twice before she had finished. After that she did not return to her point, and we missed the problem with test data.' Then I asked how he had seen it.</p>
<p>He was surprised and a little defensive at first. He said he was afraid of forgetting his ideas. We agreed that he would write them down and that I would give him a small sign if it happened again. I needed the sign twice in the next meeting and rarely after that. A few weeks later I told him that I had noticed the change."</p>
<p><strong>Why it works:</strong> The feedback is private, quick and about observed behavior, not character. It names the effect on the work. The candidate asks for the other view and also follows up with positive feedback.</p>`,
      followUps: [
        'What would you have done if the behavior had continued?',
        'How would your approach change if the person were your manager?',
        'Tell me about difficult feedback that you received yourself.',
      ],
    },
    {
      id: 'decision-with-incomplete-information',
      question: 'Tell me about a decision you had to make without all the information you wanted.',
      level: 'Mid',
      lookingFor: 'How you balance speed and risk, and whether you plan for being wrong.',
      answer: `<p><strong>Example answer:</strong> "Our company sold online courses, and customers said the registration form was too long. We wanted to remove the phone number field, but the sales team believed it was important. The person who knew how it was used was on leave for three weeks.</p>
<p>I asked what would happen if we were wrong. We could put the field back in a day, but we could not recover phone numbers that we had not collected. So I looked for a small, safe step. We made the field optional for half of the new visitors for two weeks. I told sales before we started and agreed that we would stop if they missed information for an active customer.</p>
<p>More people completed the shorter form, and sales reported no problem in that period. We made the field optional for everyone. When my colleague returned, we learned that one monthly report still used it, so we adjusted the report."</p>
<p><strong>Why it works:</strong> The candidate asks how easily the decision can be reversed, limits the test and defines when to stop. For a decision that is hard to reverse, a slower approach would be the better example.</p>`,
      followUps: [
        'What result would have made you stop the test?',
        'Who could have disagreed with your decision, and why?',
        'When would you have waited three weeks instead?',
      ],
    },
    {
      id: 'influence-without-authority',
      question: 'Give an example of convincing people who did not report to you to change how they work.',
      level: 'Senior',
      lookingFor: 'Whether you gain support through understanding and evidence instead of position.',
      answer: `<p><strong>Example answer:</strong> "Five teams released software to the same platform, but each wrote incident reports differently. The same type of failure returned in different teams. I wanted a common format, but I had no authority over them.</p>
<p>I first spoke with one person from each team. Most were not against sharing. They were afraid of a long form that nobody would read. So I made a one-page draft and used it for two incidents in my own team, including one that I had caused.</p>
<p>Then I asked one other team to try it and to remove anything that did not help. They cut two sections. With both examples, I presented the idea to all leads and offered to collect the reports for the first three months. Four teams joined. The fifth had a customer who required another format, so we agreed that they would share a short summary.</p>
<p>Within the quarter, two teams found the same certificate problem in the reports and fixed it together."</p>
<p><strong>Why it works:</strong> The candidate listens before proposing, takes the first risk and lets others improve the idea. The exception is accepted instead of hidden.</p>`,
      followUps: [
        'Who was the most difficult person to convince, and what was their reason?',
        'What happened after your three months of collecting reports?',
        'When would you ask a senior manager to decide instead?',
      ],
    },
    {
      id: 'choosing-between-urgent-requests',
      question: 'Tell me about a time several important people wanted different things from you at once.',
      level: 'Senior',
      lookingFor: 'Whether you make priorities visible, protect the team and can say no with a reason.',
      answer: `<p><strong>Example answer:</strong> "I led a team of six. In one week, sales asked for an export that a large customer wanted, finance needed a change for the year-end report, and our operations team wanted us to replace an old server. Each request was described as urgent.</p>
<p>I asked the same three questions for each: What happens if we do nothing this month? Is there a fixed date? Is there a smaller version? The finance date was fixed. The server had a real security risk, but we could close external access in one day and replace it later. The customer mainly needed one file, not a permanent export.</p>
<p>I put the order on one page and met all three people together. We would do finance first, reduce the server risk that week and create the file by hand once. The full export moved to the next quarter. Sales was not happy, so I joined the customer call to explain the plan. All three commitments were met."</p>
<p><strong>Why it works:</strong> The order follows consequences, not the loudest voice. The trade-off is discussed openly with everyone. The candidate says what was delayed and stays responsible for that message.</p>`,
      followUps: [
        'What would you have done if they had not accepted your order?',
        'How did you explain the change of plan to your team?',
        'Did the delayed server replacement actually happen?',
      ],
    },
  ],
  mistakes: [
    'Saying "we" for every action, so the interviewer cannot tell what you did yourself.',
    'Describing what you would do in general when the question asks for something that happened.',
    'Using most of the time for background and only one sentence for your actions and the result.',
    'Making a former colleague or manager look foolish so that you look better.',
    'Repeating a memorized text that breaks down at the first follow-up question.',
    'Leaving out the result, or claiming a success that you cannot explain with facts.',
  ],
};

export default topic;
