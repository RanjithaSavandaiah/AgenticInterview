import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'structure',
      title: 'A structure that is easy to read',
      html: `
      <p>The first reader of your resume has a simple question: does this person fit the job well enough to talk to? Put the answer where it is easy to find. A plain page with clear headings does this better than a creative layout.</p>
      <p>This order works for most developers:</p>
      <ol>
        <li><strong>Name and contact.</strong> Email, phone, city or time zone, and one or two links. Add a GitHub link only if there is something worth opening.</li>
        <li><strong>Two or three lines about you.</strong> Your role, your main technologies and the type of work you want next.</li>
        <li><strong>Skills.</strong> Short, grouped and honest.</li>
        <li><strong>Experience.</strong> Newest job first, with three to five points for recent jobs and one or two for old ones.</li>
        <li><strong>Projects.</strong> Important if you have little work experience. Optional if you have a lot.</li>
        <li><strong>Education and certificates.</strong> Move this above experience if you have just finished your studies.</li>
      </ol>
      <p>One page is usually enough for the first years of a career. Two pages are fine when the second page contains relevant work. If your country has its own customs for photos, dates of birth or signatures, check them before you send anything.</p>
      <p>Here is an example of the opening lines:</p>
      <blockquote><p>Backend developer with four years of experience in C#, ASP.NET Core and PostgreSQL. Most of my recent work was on payment and invoicing services. Looking for a product team where I can also take part in operations.</p></blockquote>
      <p>It names a role, tools, a domain and a direction. Compare it with "motivated team player with a passion for technology". That sentence could belong to anyone, so it helps no one.</p>
    `,
    },
    {
      id: 'duties-into-results',
      title: 'Turn duties into results',
      html: `
      <p>A duty says what your job was. A result says what changed because you did it. To move from one to the other, answer three questions about each piece of work:</p>
      <ul>
        <li>What did you do yourself?</li>
        <li>Which problem was it for?</li>
        <li>What was different afterwards, and how do you know?</li>
      </ul>
      <p>The examples below are made up to show the pattern. Use only facts and numbers from your own work.</p>
      <table>
        <thead><tr><th>Before</th><th>After</th></tr></thead>
        <tbody>
          <tr><td>Responsible for the order API</td><td>Added paging and an index to the order search API. The slowest search in our load test went from 2.1 seconds to 300 ms.</td></tr>
          <tr><td>Wrote unit and integration tests</td><td>Wrote integration tests for the refund flow after two refund errors reached production. They now run on every pull request.</td></tr>
          <tr><td>Helped with the cloud migration</td><td>Moved three scheduled jobs from a Windows server to Azure Functions and wrote the rollback steps for release day.</td></tr>
          <tr><td>Used Angular for the frontend</td><td>Built one address form in Angular with keyboard support and server-side error messages. It replaced three separate forms.</td></tr>
        </tbody>
      </table>
      <p>Look at the verbs: added, wrote, moved, built. They show your part. Words such as "helped", "involved in" and "participated" hide it. If you did only one part of a large project, name that part. "Moved three jobs" is stronger than "helped to migrate the platform", because an interviewer can ask about it and you can answer.</p>
    `,
    },
    {
      id: 'no-numbers',
      title: 'When you have no numbers',
      html: `
      <p>Many developers never see business figures. Do not guess them. A precise description without a number is better than "improved performance by 40%" when you cannot explain how it was measured.</p>
      <p>Other kinds of evidence work well:</p>
      <ul>
        <li><strong>Scale you can check:</strong> "Imports files with up to 200,000 rows."</li>
        <li><strong>Something that stopped:</strong> "Support staff no longer correct failed imports by hand."</li>
        <li><strong>Something that became possible:</strong> "New customers can now change their plan without contacting support."</li>
        <li><strong>Use by others:</strong> "Two other teams adopted the shared logging package."</li>
        <li><strong>Trust:</strong> "Reviewed all database migrations for the team."</li>
      </ul>
      <p>Try this today. Open your last ten closed tickets or pull requests. For each one, complete this sentence: "Before my change, people had to... After it, they could...". Usually two or three of the answers belong on your resume.</p>
      <div class="guide-callout">
        <h4>Protect confidential information</h4>
        <p>Leave out customer names, revenue and security details that are not public. "A large retail customer" is normally enough. If a former employer would object to a line, rewrite it.</p>
      </div>
    `,
    },
    {
      id: 'match-the-job',
      title: 'Match the job description honestly',
      html: `
      <p>You do not need a new resume for every application. Keep one long version with everything you have done. For each job, choose the most relevant points from it and change their order.</p>
      <p>Start by sorting the job description into three groups. This example is for a backend role:</p>
      <table>
        <thead><tr><th>The job asks for</th><th>Your situation</th><th>What you do</th></tr></thead>
        <tbody>
          <tr><td>ASP.NET Core, SQL</td><td>Used daily</td><td>Put it in the opening lines and in the first point of your latest job.</td></tr>
          <tr><td>RabbitMQ</td><td>Used Azure Service Bus</td><td>Write "Azure Service Bus (message queues)". Do not write RabbitMQ.</td></tr>
          <tr><td>Kubernetes</td><td>Finished one tutorial</td><td>Leave it out, or write "Kubernetes (basics, study project)".</td></tr>
        </tbody>
      </table>
      <p>Use the same term as the job description when it describes the same thing. If the text says "REST APIs" and you wrote "web services", change it. This is clear communication, not a trick. Claiming a tool that you have not used is different. The interview will probably include a question about it.</p>
      <p>A missing requirement does not always mean that you should not apply. Ask yourself which tasks fill most of the week in this job. If you can do most of them and can explain how you would learn the rest, an application is reasonable. Some requirements are fixed, though, such as a work permit, a license or a language level.</p>
    `,
    },
    {
      id: 'automatic-filters',
      title: 'What automatic filters can and cannot do',
      html: `
      <p>Many companies receive applications through an applicant tracking system, often called an ATS. These products differ, and each company configures its own. That is why nobody can give you one score that is valid everywhere.</p>
      <p><strong>Such a system can typically:</strong></p>
      <ul>
        <li>read text from your file and copy it into fields such as name, employer and dates</li>
        <li>let a recruiter search and sort applications by words</li>
        <li>reject or flag applications based on form questions, for example about a work permit</li>
        <li>in some products, rank applications by how well they seem to match the job</li>
      </ul>
      <p><strong>It cannot reliably:</strong></p>
      <ul>
        <li>read text inside an image, or follow a complicated layout with text boxes</li>
        <li>know that your unusual job title means "backend developer"</li>
        <li>judge whether your work was good</li>
      </ul>
      <p>So use standard headings, one column, normal fonts and real text. Write important terms in full once, together with the short form: "continuous integration (CI)". Send the file type that the form asks for. A PDF exported from a text editor normally keeps its text. A scanned page does not.</p>
      <p>You can do a simple check in one minute. Open your PDF, select everything, copy it and paste it into a plain text editor. If the order is wrong or words are missing, simplify the layout. Do not hide keywords in white text. They become visible as soon as someone copies the text, and they damage trust.</p>
    `,
    },
    {
      id: 'skills-and-projects',
      title: 'List skills and projects you can defend',
      html: `
      <p>Every word on your resume is an invitation to ask a question. A list of 35 technologies invites questions about your weakest ones. Group the list and show your level through the order:</p>
      <blockquote>
        <p><strong>Daily work:</strong> C#, ASP.NET Core, Entity Framework Core, PostgreSQL</p>
        <p><strong>Used in projects:</strong> Angular, Docker, Azure Functions</p>
        <p><strong>Learning now:</strong> Kubernetes</p>
      </blockquote>
      <p>Avoid stars and percentage bars. Nobody knows what "SQL 80%" means.</p>
      <p>For a project, write four things: what it does, who uses it, what you built, and one decision you made. For example:</p>
      <blockquote><p><strong>Library loan tracker</strong> (study project, two people). Web app for reserving books, built with ASP.NET Core and SQLite. I wrote the reservation logic and its tests. A unique index prevents two active loans for the same copy.</p></blockquote>
      <p>The last sentence gives the interviewer a good technical topic, and it is one you have prepared. If you link to the code, make sure that the README explains how to start it. Also check that no passwords or keys are in the repository, including its history. You can read more about presenting projects in <a href="/guides/first-developer-job-interview">the guide to your first developer interview</a>.</p>
    `,
    },
    {
      id: 'checklist',
      title: 'Checklist before you send it',
      html: `
      <p>Go through this list for each application. It works best the day after you finish writing, because mistakes are easier to see then.</p>
      <ul>
        <li>The target role is clear from the top third of the first page.</li>
        <li>The most relevant point is the first point of your latest job.</li>
        <li>Each point starts with a verb and shows what you did yourself.</li>
        <li>You can explain where every number comes from.</li>
        <li>You can talk for two minutes about every technology on the page.</li>
        <li>Dates use one format. Longer gaps have a short, neutral line if you want to explain them, such as "2024: parental leave".</li>
        <li>Product names are spelled correctly: PostgreSQL, JavaScript, GitHub.</li>
        <li>All links work in a private browser window.</li>
        <li>The copy and paste test gives readable text.</li>
        <li>The file name contains your name and role, for example <code>Sam-Example-Backend-Developer.pdf</code>.</li>
        <li>The company name in your message is the right one.</li>
      </ul>
      <p>Then ask another person to look at the first page for half a minute. Take it away and ask two questions: "Which job do I want?" and "What am I good at?" If the answers surprise you, change the top of the page first.</p>
      <p>Keep a copy of each version you send, together with the job description. Job adverts can disappear after the deadline. You will want both documents when you prepare for the interview.</p>
    `,
    },
  ],
};

export default guide;
