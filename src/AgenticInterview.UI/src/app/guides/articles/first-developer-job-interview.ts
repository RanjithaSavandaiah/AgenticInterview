import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'what-is-expected',
      title: 'What interviewers expect from a junior',
      html: `
      <p>A company that hires a junior developer knows that you will need help. The interviewers are not looking for a small version of a senior developer. They want to know if you have a solid base, and if working with you will go well while you learn.</p>
      <table>
        <thead><tr><th>Usually expected</th><th>Usually not expected</th></tr></thead>
        <tbody>
          <tr><td>Write small functions in one language without a tutorial</td><td>Know several languages well</td></tr>
          <tr><td>Explain your own project code</td><td>Design a system for millions of users</td></tr>
          <tr><td>Read an error message and form a first idea</td><td>Find every bug alone</td></tr>
          <tr><td>Know basic Git: commit, branch, merge, pull request</td><td>Repair a complicated history from memory</td></tr>
          <tr><td>Write a simple SQL query with a join</td><td>Tune a large database</td></tr>
          <tr><td>Say clearly what you do not know</td><td>Have an answer to everything</td></tr>
        </tbody>
      </table>
      <p>Every company sets its own level, so read the job description carefully. When you receive the invitation, you can also ask what will happen:</p>
      <blockquote><p>Thank you for the invitation. Could you tell me how the interview is structured, and whether there will be a coding exercise? I would like to prepare well. If there is one, may I use C#?</p></blockquote>
      <p>This is a normal question. It does not make you look unprepared.</p>
    `,
    },
    {
      id: 'present-a-project',
      title: 'Present a study project in two minutes',
      html: `
      <p>Without much work experience, your projects are your best evidence. A course project, a final paper or a small tool for a friend can all work. Size matters less than how well you understand it.</p>
      <p>Prepare one project with these five parts:</p>
      <ol>
        <li><strong>Purpose:</strong> who has which problem?</li>
        <li><strong>Your part:</strong> what did you build, and what did others build?</li>
        <li><strong>One decision:</strong> which options did you compare?</li>
        <li><strong>One difficulty:</strong> what went wrong, and how did you find the cause?</li>
        <li><strong>Next step:</strong> what would you change now?</li>
      </ol>
      <p>Here is a sample answer from an imagined candidate:</p>
      <blockquote><p>"Our group of three built a web app for booking sports courts at the university. I built the booking API in ASP.NET Core and the database. At first, I checked in the code whether a slot was free and then saved the booking. When we tested with two browsers, both got the same slot. I had not thought about two requests at the same time. I added a unique constraint on court and start time, and the API now returns a clear message when the slot is taken. All our slots had a fixed length, so that was enough. With flexible times I would need a different check for overlaps."</p></blockquote>
      <p>The answer is good because it contains a real mistake, a cause and a limit of the solution. A list of frameworks would say much less.</p>
      <p>Before the interview, open the project again and run it. Read your own code. Then answer these questions aloud: Why this database? What happens with wrong input? How did you test it? Where is the weakest part?</p>
    `,
    },
    {
      id: 'copied-code-and-ai',
      title: 'Be open about tutorials, team work and AI',
      html: `
      <p>Many study projects start from a tutorial, and many people use AI tools. The problem is not the help. The problem is code that you present as your own and cannot explain.</p>
      <p>Say it directly:</p>
      <blockquote><p>"The login part follows a tutorial. I added the roles and the tests myself. I can explain how the login works, but I would not design my own authentication for a real product."</p></blockquote>
      <blockquote><p>"I used an AI assistant to create the first version of the CSS. For the import code, I asked it for ideas, wrote my own version and tested it with broken files."</p></blockquote>
      <p>A useful test: choose a file from your project and explain it line by line to an empty chair. Mark every line where you say "this is just needed". Look these lines up, or change the code to something you understand.</p>
      <p>Never use an AI tool secretly during an interview. Ask what is allowed. If the answer is yes, say what you use it for and check its output aloud.</p>
    `,
    },
    {
      id: 'technical-questions',
      title: 'Typical technical questions with sample answers',
      html: `
      <p>Short questions test whether you understand basic ideas. A good pattern is: one direct sentence, one example, one limit. Do not learn these answers by heart. Use them to see the length and the level.</p>
      <h3>When do you use a list, and when a dictionary?</h3>
      <blockquote><p>"I use a list when order matters or when I mostly go through all items. I use a dictionary when I need to find a value by its key, for example a customer by ID. A lookup in a dictionary takes constant time on average, while searching an unsorted list means checking the items one by one."</p></blockquote>
      <h3>What is the difference between GET and POST?</h3>
      <blockquote><p>"GET reads data and should not change anything on the server. POST sends data to be processed, often to create something. Repeating a GET is safe. Repeating a POST could create a second order, so the server or client needs to handle that."</p></blockquote>
      <h3>What does this code print?</h3>
      <pre><code>var a = new List&lt;int&gt; { 1, 2 };
var b = a;
b.Add(3);
Console.WriteLine(a.Count);</code></pre>
      <blockquote><p>"It prints 3. List is a reference type, so a and b refer to the same list. If I wanted a separate list, I could write new List&lt;int&gt;(a). That copies the elements. If the elements were objects, both lists would still refer to the same objects."</p></blockquote>
      <h3>How do you find a bug?</h3>
      <blockquote><p>"First I try to reproduce it with the smallest input I can. Then I read the full error message and compare what I expect with what happens, using the debugger or a log line. When I have found the cause, I write a test that fails, fix the code and run the test again."</p></blockquote>
      <p>For database questions, practice the first examples in <a href="/guides/sql-interview-guide">the SQL interview guide</a>. For coding exercises, read how to <a href="/guides/live-coding-interview-communication">explain your thinking while you code</a>.</p>
    `,
    },
    {
      id: 'personal-questions',
      title: 'Questions about you and your work style',
      html: `
      <p>You can use examples from study, part-time jobs, clubs or family duties. A person who worked in a restaurant knows about pressure, priorities and unhappy customers. Say so.</p>
      <h3>Tell me about yourself</h3>
      <p>Use three steps: now, how you came here, what you want next.</p>
      <blockquote><p>"I am finishing a two-year software development course. Before that, I worked in a warehouse, and I started programming because I wanted to automate our stock lists. I like backend work most, especially data and APIs. I am looking for a first role where my code is reviewed and where I can learn how a product is operated."</p></blockquote>
      <h3>Tell me about a disagreement in a team</h3>
      <blockquote><p>"In a group project, one person wanted to use a new framework and I wanted to use the one from our course. We had four weeks. I suggested that we each build the login page in one evening and compare. The new framework took us much longer, so we agreed on the known one. I learned that a small test is better than a long discussion."</p></blockquote>
      <h3>What is a weakness of yours?</h3>
      <blockquote><p>"I sometimes stay with a problem too long before I ask. Now I set a limit of 45 minutes. After that I write down what I tried and ask for help. Writing it down sometimes shows me the answer."</p></blockquote>
      <p>Choose a real weakness that you are working on. Do not choose one that is central to the job, and do not offer a hidden compliment such as "I am a perfectionist".</p>
    `,
    },
    {
      id: 'show-you-can-learn',
      title: 'Show that you can learn',
      html: `
      <p>"I am a fast learner" is a claim. Describe one thing you learned recently and how you did it. Then the interviewer can judge for themselves.</p>
      <blockquote><p>"Last month I needed to understand database indexes. I read the documentation, then made a table with a million rows and compared the plans with and without an index. I was surprised that the database ignored my index when the query returned most of the table. Now I check the plan before I add one."</p></blockquote>
      <p>You also show it live when you do not know an answer. Use this pattern: say what you know, make a careful guess, and explain how you would check it.</p>
      <blockquote><p>"I have not used message queues. From the name, I think one service puts work in a queue and another takes it out later. That would help when the second service is slow or offline. I am not sure what happens if a message fails. I would look for that first in the documentation. How do you handle it here?"</p></blockquote>
      <p>When the interviewer corrects you, use the correction. "Ah, so a message can arrive twice. Then the receiver must be able to handle duplicates." That one sentence shows more learning ability than any adjective.</p>
    `,
    },
    {
      id: 'questions-and-plan',
      title: 'Your questions and a five-day plan',
      html: `
      <p>Your first job shapes how you learn to work. Use your questions to find out if the team supports beginners:</p>
      <ul>
        <li>"Who would help me in the first weeks, and how much time does that person have for it?"</li>
        <li>"What could a first task look like?"</li>
        <li>"How do code reviews work in your team?"</li>
        <li>"What should a new junior be able to do after six months?"</li>
      </ul>
      <p>Listen for concrete answers. "Everyone helps everyone" can be true, but ask for an example.</p>
      <p>If you have five days left, use about an hour a day:</p>
      <ol>
        <li><strong>Day 1:</strong> Run your project and practice the two-minute presentation.</li>
        <li><strong>Day 2:</strong> Solve two easy coding exercises aloud, without automatic completion.</li>
        <li><strong>Day 3:</strong> Review HTTP, SQL joins, Git and the basic collections of your language.</li>
        <li><strong>Day 4:</strong> Write notes for three stories: a bug, a disagreement and something you learned.</li>
        <li><strong>Day 5:</strong> Practice with a friend or in a mock interview. Check your camera, microphone or travel route. Then stop early.</li>
      </ol>
      <p>During the interview, you may take a moment to think. "May I have a few seconds?" is a perfectly good sentence. Afterwards, write down the questions you could not answer. They are your study list for the next one, whatever the result is.</p>
    `,
    },
  ],
};

export default guide;
