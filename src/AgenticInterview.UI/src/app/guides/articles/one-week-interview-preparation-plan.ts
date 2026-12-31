import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'how-the-plan-works',
      title: 'How the plan works',
      html: `
      <p>This plan is for software people who have an interview in seven days and still have a job, studies or a family to look after. It needs about 90 minutes on a normal day. The day before the interview is shorter on purpose.</p>
      <p>A week is too short to learn a new field. It is long enough to do three things: refresh what you already know, prepare your own examples, and practice saying both out loud. The plan is built around those three things.</p>
      <table>
        <thead><tr><th>Day</th><th>Focus</th><th>Time</th><th>Result at the end of the day</th></tr></thead>
        <tbody>
          <tr><td>7</td><td>Job advert and gaps</td><td>90 min</td><td>One page with topics, sorted by priority</td></tr>
          <tr><td>6</td><td>Your projects and stories</td><td>90 min</td><td>Five stories in note form</td></tr>
          <tr><td>5</td><td>Main technical topic</td><td>90 min</td><td>Ten questions you can answer aloud</td></tr>
          <tr><td>4</td><td>Coding or practical task</td><td>90 min</td><td>Two problems solved while talking</td></tr>
          <tr><td>3</td><td>Design and second topic</td><td>90 min</td><td>One system drawn and explained</td></tr>
          <tr><td>2</td><td>Full rehearsal</td><td>90 min</td><td>A list of at most three things to repair</td></tr>
          <tr><td>1</td><td>Light review and logistics</td><td>45 min</td><td>Everything ready, evening free</td></tr>
        </tbody>
      </table>
      <p>Before you start, send one short message to your contact at the company if the format is unclear: "Could you tell me who I will be speaking with, how long each part takes, and whether there will be live coding?" This is a normal question, and the answer decides how you spend days 5 to 3.</p>
    `,
    },
    {
      id: 'days-7-and-6',
      title: 'Days 7 and 6: the job and your own story',
      html: `
      <h3>Day 7: read the advert like a specification</h3>
      <ol>
        <li><strong>20 minutes:</strong> Copy the job advert into a document. Mark every technology, every task and every word about the way of working, such as "ownership" or "on-call".</li>
        <li><strong>20 minutes:</strong> Rate yourself for each item. Use A for "can explain and give an example", B for "used it, but rusty" and C for "never used it".</li>
        <li><strong>30 minutes:</strong> Look at the product. Read the documentation, try a free version, or watch a demo. Write down what it does in two sentences and who pays for it.</li>
        <li><strong>20 minutes:</strong> Choose your priorities. Take the B items that appear at the top of the advert. They give the best return this week.</li>
      </ol>
      <p>For C items, prepare one honest sentence instead of a crash course. For example: "I have not used Kafka in production. I have worked with RabbitMQ, so I know queues, retries and duplicate messages, and I would need to learn how partitions and offsets work."</p>
      <h3>Day 6: collect your examples</h3>
      <ol>
        <li><strong>40 minutes:</strong> Write five stories as short notes: a project you are proud of, a difficult bug, a disagreement, a mistake, and a time you had to learn something quickly. For each one, note the situation, what <em>you</em> did, the result, and what you would change today.</li>
        <li><strong>20 minutes:</strong> Check the details. What was the size of the system? Why was that database chosen? If you cannot answer a simple follow-up about your own project, look it up now.</li>
        <li><strong>30 minutes:</strong> Prepare your opening. The guide on <a href="/guides/tell-me-about-yourself">"Tell me about yourself"</a> has a structure and full examples.</li>
      </ol>
    `,
    },
    {
      id: 'days-5-and-4',
      title: 'Days 5 and 4: technical core and coding',
      html: `
      <h3>Day 5: one main topic, answered aloud</h3>
      <p>Pick the technology that matters most for the role. Write ten questions about it before you open any notes. For a C# backend role, the list might contain:</p>
      <ul>
        <li>What happens to the thread when the code reaches <code>await</code>?</li>
        <li>When is a scoped service a problem inside a singleton?</li>
        <li>How do you find out why a query is slow?</li>
      </ul>
      <p>Spend 30 minutes answering all ten aloud, without help. Mark each one as clear, unclear or wrong. Then spend 45 minutes on the unclear and wrong ones only, using the official documentation. Use the last 15 minutes to answer those again. This order feels less comfortable than reading first, but it shows you where the gaps really are.</p>
      <h3>Day 4: code while you talk</h3>
      <p>If the interview has live coding, solve two problems of medium difficulty, 35 minutes each. Use the editor you will have on the day, or a plain one without autocomplete if you do not know. Follow the same steps each time:</p>
      <ol>
        <li>Repeat the problem and write one example with its expected result.</li>
        <li>Describe a simple solution and its cost.</li>
        <li>Write the code and say what each part is for.</li>
        <li>Run through the example by hand, then try an empty input.</li>
      </ol>
      <p>Use the remaining 20 minutes to compare your solutions with another one and write down one lesson per problem. No live coding planned? Then review a piece of code you wrote last year and explain what you would improve.</p>
    `,
    },
    {
      id: 'days-3-and-2',
      title: 'Days 3 and 2: design and rehearsal',
      html: `
      <h3>Day 3: draw one system</h3>
      <p>Spend 45 minutes on a system from your own work. Draw the clients, services, data stores and external systems. Then answer four questions: Which part fails first under load? What happens if the database is unavailable? How do you deploy a change? What would you do differently today?</p>
      <p>Your own system is a good choice because interviewers often ask about it, and because you know the real reasons behind the decisions. Use the other 45 minutes for your second B topic, with the same method as on day 5. For a junior role, you can shorten the design part to 20 minutes and use the time for coding.</p>
      <h3>Day 2: rehearse the whole thing</h3>
      <p>Do one full session of 60 minutes without breaks. Ask a friend or colleague, or use a mock interview. A simple order works well: opening answer, two questions about your projects, three technical questions, one coding or design task, then your own questions.</p>
      <p>Record it if everyone agrees. Afterwards, take 30 minutes and write down no more than three things to repair. Good entries are specific:</p>
      <ul>
        <li>"The answer about the migration project took five minutes. Cut the background."</li>
        <li>"Forgot to say what the result was in the story about the disagreement."</li>
        <li>"Could not explain the difference between an index seek and an index scan."</li>
      </ul>
      <p>"Be more confident" is not a useful entry, because it does not tell you what to do tomorrow.</p>
    `,
    },
    {
      id: 'day-1-and-interview-day',
      title: 'Day 1 and the interview day',
      html: `
      <h3>Day 1: 45 minutes, then stop</h3>
      <ul>
        <li><strong>20 minutes:</strong> Repair the three points from yesterday. Do not start new topics.</li>
        <li><strong>10 minutes:</strong> Choose your questions for the interviewers. See <a href="/guides/questions-to-ask-your-interviewer">questions to ask your interviewer</a> for ideas by role.</li>
        <li><strong>15 minutes:</strong> Check time, time zone, names, address or link. For a remote interview, do the test in the guide on <a href="/guides/phone-and-video-interviews">phone and video interviews</a>.</li>
      </ul>
      <p>Put your CV, the job advert and one page of notes in one place. Then do something that has nothing to do with work.</p>
      <h3>Interview day</h3>
      <p>Read your one page once. Say your opening answer aloud once, so that the first sentence of the day is not spoken to the interviewer. If you travel, plan to be near the building 20 minutes early and go in about 5 to 10 minutes before the start.</p>
      <p>Directly after the interview, take ten minutes and write down every question you remember and which ones were hard. If there is another round, this list is the best starting point for your preparation.</p>
    `,
    },
    {
      id: 'two-day-version',
      title: 'The short version for two days',
      html: `
      <p>Sometimes the call comes on Tuesday for an interview on Thursday. Plan about two and a half hours on the first day and two hours on the second.</p>
      <table>
        <thead><tr><th>When</th><th>Task</th><th>Time</th></tr></thead>
        <tbody>
          <tr><td>First day</td><td>Mark the advert, choose two technical topics, look at the product</td><td>40 min</td></tr>
          <tr><td>First day</td><td>Write three stories: a project, a problem, a disagreement or mistake</td><td>40 min</td></tr>
          <tr><td>First day</td><td>Answer five questions on each topic aloud, repair the gaps</td><td>70 min</td></tr>
          <tr><td>Second day</td><td>Solve one coding problem or explain one system aloud</td><td>40 min</td></tr>
          <tr><td>Second day</td><td>Rehearse the opening, the stories and two technical answers</td><td>40 min</td></tr>
          <tr><td>Second day</td><td>Prepare questions, check logistics or equipment</td><td>40 min</td></tr>
        </tbody>
      </table>
      <p>Leave out everything you have never used. If only one hour is left, use it for the opening answer, one project story and the most important technology in the advert.</p>
      <p>You can also ask for another date. A polite version is: "Thank you for the invitation. Would a slot early next week be possible? I would like to prepare properly." The company may say no, so keep the original slot until a new one is confirmed.</p>
    `,
    },
    {
      id: 'when-you-fall-behind',
      title: 'When you fall behind or the role is different',
      html: `
      <p>One lost evening is not a reason to stop. Do not try to do two days in one. Drop the task with the lowest value and continue with the current day. Use this order when you have to cut:</p>
      <ol>
        <li>Keep the rehearsal on day 2, even if it is only 30 minutes.</li>
        <li>Keep the stories from day 6.</li>
        <li>Shorten the technical topics to five questions each.</li>
        <li>Drop the second topic on day 3 first.</li>
      </ol>
      <p>Change the technical days to fit your role:</p>
      <ul>
        <li><strong>Frontend:</strong> Build a small component on day 4, such as a search field with loading and error states. Add accessibility and browser performance to your questions.</li>
        <li><strong>Testing:</strong> Write a test plan for a login page on day 4 and explain which cases you would automate.</li>
        <li><strong>DevOps:</strong> Explain a deployment pipeline on day 3, including how you roll back.</li>
        <li><strong>Data:</strong> Use day 4 for SQL with joins, grouping and window functions.</li>
      </ul>
      <div class="guide-callout"><h4>Start today</h4><p>Put seven blocks into your calendar now and give each one the name of its result, such as "Five stories written". A block called "Prepare" is easy to move. A block with a result is easier to begin.</p></div>
    `,
    },
  ],
};

export default guide;
