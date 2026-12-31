import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'what-the-question-is-for',
      title: 'What the question is for',
      html: `
      <p>"Tell me about yourself" sounds like small talk. In an interview it has a job: it gives the interviewer a first picture of you and a list of things to ask about next. You choose what is on that list.</p>
      <p>The interviewer usually has your CV, so you do not need to read it aloud. They want to hear three things: what you do now, which experience is relevant here, and why you are talking to this company.</p>
      <p>Before you write anything, finish these three sentences for the job you are applying for:</p>
      <ul>
        <li>"After my answer, they should remember that I ..."</li>
        <li>"I would like them to ask me more about ..."</li>
        <li>"This role is a sensible next step because ..."</li>
      </ul>
      <p>For a backend role in a payment team, the notes could be: "that I build reliable APIs", "the project where we removed duplicate orders" and "I want to work closer to payments". Those notes are already the core of the answer.</p>
      <p>You may leave out private information. Age, family, health and religion do not belong in this answer unless you want to mention them.</p>
    `,
    },
    {
      id: 'present-past-future',
      title: 'The structure: present, past, future',
      html: `
      <p>Start with today, because it is the most relevant part. Then explain how you got there. End with the reason for this conversation.</p>
      <table>
        <thead><tr><th>Part</th><th>Content</th><th>Length</th><th>Possible first words</th></tr></thead>
        <tbody>
          <tr><td>Present</td><td>Your role, your main task, the technology you use most</td><td>25 seconds</td><td>"At the moment I work as ..."</td></tr>
          <tr><td>Past</td><td>One or two steps that matter for this job, with one concrete result</td><td>40 seconds</td><td>"Before that ..." or "One project that fits this role ..."</td></tr>
          <tr><td>Future</td><td>What you are looking for and why this role fits</td><td>20 seconds</td><td>"Now I am looking for ..."</td></tr>
        </tbody>
      </table>
      <p>The past does not have to be complete. A job from ten years ago in another technology can be one half-sentence, or it can be missing. The CV shows it, and the interviewer can ask.</p>
      <p>Finish with a clear last sentence. Many answers become weak at the end because the speaker does not know how to stop and adds "so, yes, that is basically it". A sentence about the role closes the answer and gives the word back.</p>
    `,
    },
    {
      id: 'sample-junior',
      title: 'Sample answer: junior developer',
      html: `
      <p>This example is for a person who finished a degree or training recently and applies for a first or second job. The people and projects in all samples here are invented.</p>
      <blockquote><p>"I finished my computer science degree this summer, and since then I have been working on a small web application for a local sports club. It is built with Angular and ASP.NET Core, and the members use it to book courts.</p>
      <p>During my studies I worked two days a week in the support team of a software company. At first I only answered tickets. After a few months I started to fix small bugs myself, mostly in SQL reports. That taught me to read code that other people wrote, and to ask what the user was trying to do before I change something. In my final project I built the backend for the booking application. The hardest part was to stop two people from booking the same court at the same time. I solved that with a unique constraint in the database and a clear error message.</p>
      <p>Now I am looking for a team where my code is reviewed and where I can work on a product for a longer time. Your advert mentions a mentoring program and a .NET backend, and that is why I applied."</p></blockquote>
      <p><strong>Why it works:</strong> The answer does not apologize for little experience. It contains one technical problem with a solution, so the interviewer has an easy next question. The support job is connected to the role instead of being hidden.</p>
      <p><strong>Adapt it:</strong> If you have no work experience, use a course project, an open source change or a tool you wrote for yourself. Name one difficulty and what you did about it.</p>
    `,
    },
    {
      id: 'sample-senior',
      title: 'Sample answer: senior developer',
      html: `
      <p>With many years of experience, the risk is a long list. Choose a theme and use only the facts that support it. In this example the theme is "changing old systems safely".</p>
      <blockquote><p>"I am a senior backend developer at a logistics company. My team of six is responsible for the service that plans delivery routes. I write code most of the week, and I also lead the technical design and review the larger changes.</p>
      <p>Over the last two years my main task was to move route planning out of an old monolith. We did it in small steps. First we wrote tests around the existing behavior, then we sent a copy of the traffic to the new service and compared the results. We switched over one region at a time, so we could go back at any moment. The release cycle for that part went from once a month to several times a week. Before that I spent five years at a software agency, where I learned to work with very different customers and code bases.</p>
      <p>The migration is now finished, and I would like to take on another system with that kind of problem. From the first call I understood that you are splitting your order system. I would like to hear more about that, and I think my experience would be useful there."</p></blockquote>
      <p><strong>Why it works:</strong> "I" and "we" are used with care, so the interviewer can see the personal role. The result is concrete and can be checked in a follow-up. The end refers to something the company said earlier.</p>
      <p><strong>Adapt it:</strong> Replace the theme with yours, such as performance, team growth or product discovery. Use only numbers you can explain. "Several times a week" is better than a percentage you cannot defend.</p>
    `,
    },
    {
      id: 'sample-career-changer',
      title: 'Sample answer: career changer',
      html: `
      <p>If you come from another profession, the interviewer will wonder about the reason and about your technical level. Answer both before they ask.</p>
      <blockquote><p>"I work as a junior test engineer in a six-month contract at an insurance company. I write automated tests in Python and Playwright for the claims portal.</p>
      <p>Before that I was a nurse for eight years. In my last ward I was the contact person when we introduced a new digital patient record. I collected the problems from my colleagues, described them so that the supplier could reproduce them, and checked the fixes. I noticed that I enjoyed that part of the job most. So I took an evening course in programming for a year and then found my current contract. My background still helps me every day: I document carefully, and I stay calm when several things are urgent at once.</p>
      <p>My contract ends in March, and I am looking for a permanent role in testing. Your product is used in hospitals. I know how those users work, and I would like to bring that knowledge and my testing skills together."</p></blockquote>
      <p><strong>Why it works:</strong> The answer begins with the new profession, not with the old one. The change has a clear reason, and there is proof of it: the course and the contract. The old job is presented as useful knowledge.</p>
      <p><strong>Adapt it:</strong> Avoid sentences such as "I know I do not have a typical background". Say what you did to learn the new work. If you are still learning, name what you can already do alone.</p>
    `,
    },
    {
      id: 'cut-it-to-90-seconds',
      title: 'How to cut your answer to 90 seconds',
      html: `
      <p>There is no official limit, but about 90 seconds is a practical goal. It is enough for three parts and short enough to keep attention. If you speak around 130 words a minute, that is a little under 200 words.</p>
      <ol>
        <li><strong>Record your first version.</strong> Do not stop when you make a mistake. Note the time.</li>
        <li><strong>Mark each sentence.</strong> Is it relevant for <em>this</em> role? If not, delete it.</li>
        <li><strong>Remove what the CV already shows.</strong> Dates, exact titles and school names can go.</li>
        <li><strong>Keep one project.</strong> A second one can wait for a follow-up question.</li>
        <li><strong>Shorten technology lists.</strong> Two or three names are enough.</li>
        <li><strong>Reduce it to five key words</strong> and speak again from the key words only.</li>
      </ol>
      <p>Here is an example of step 2 and 3:</p>
      <table>
        <thead><tr><th>Before</th><th>After</th></tr></thead>
        <tbody><tr><td>"From April 2019 to September 2022 I was employed as a software engineer, level two, where I was involved in various projects with Java, Spring, Hibernate, Maven, Jenkins, Docker and Oracle."</td><td>"Before that I spent three years on a Java team that built the billing system."</td></tr></tbody>
      </table>
      <p>Do not learn the text word for word. If you forget one word, a memorized text can fall apart. With key words, you can always continue, and the answer sounds like you.</p>
    `,
    },
    {
      id: 'follow-up-questions',
      title: 'Follow-up questions to expect',
      html: `
      <p>Your answer produces the next questions. Read your key words and prepare for each of them. These follow-ups are common:</p>
      <ul>
        <li><strong>"Can you tell me more about that project?"</strong> Have a two-minute version ready: the goal, your part, one difficult decision, the result.</li>
        <li><strong>"Why do you want to leave your current job?"</strong> Say what you want next, without complaining. For example: "The product is now in maintenance, and I would like to build new features again."</li>
        <li><strong>"There is a gap in your CV in 2023. What happened there?"</strong> Be brief and true: "I took that year off for family reasons and went back to full-time work in January 2024." You do not have to share private details.</li>
        <li><strong>"Why us?"</strong> Connect one fact about the company with one fact about you.</li>
        <li><strong>"What was your own part in the team result?"</strong> Name a decision you made or a piece you built.</li>
      </ul>
      <p>The start can also vary. "Walk me through your CV" asks for more order, so go from older to newer and give each step one sentence plus the reason for the change. A recruiter may need less technology, while an engineer may want more. Keep the same core and exchange only the project details.</p>
      <div class="guide-callout"><h4>Check before you use it</h4><ul>
        <li>Is the first sentence about the present?</li>
        <li>Is there one concrete example with a result?</li>
        <li>Does the last sentence mention this role?</li>
        <li>Can you explain every technology you name?</li>
      </ul></div>
    `,
    },
  ],
};

export default guide;
