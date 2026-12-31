import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'what-is-rated',
      title: 'What the interviewer looks for',
      html: `
        <p>A system design interview has no correct answer that you could learn. You get a short task, such as "Design a service for shortening links", and 45 minutes. The interviewer watches how you turn an unclear wish into a system that could work, and whether you can explain your choices.</p>
        <p>They usually listen for four things: Do you ask before you build? Do you start simple? Can you name the price of a decision? Do you notice what could fail?</p>
        <div class="guide-callout">
          <h4>A plan for 45 minutes</h4>
          <ul>
            <li>5 minutes: requirements and limits</li>
            <li>5 minutes: rough numbers</li>
            <li>5 minutes: interface and data</li>
            <li>10 minutes: a simple design that works</li>
            <li>15 minutes: improve the parts that matter</li>
            <li>5 minutes: failures, cost and summary</li>
          </ul>
        </div>
        <p>We use the link shortener as an example through the whole guide: people enter a long address and get a short one. Whoever opens the short address is sent to the long one.</p>
      `,
    },
    {
      id: 'requirements',
      title: 'Step 1: Requirements',
      html: `
        <p>Ask first, then summarize. Good questions for our example:</p>
        <ul>
          <li>Who creates links: everybody or only registered users?</li>
          <li>Do links expire? Can they be changed or deleted?</li>
          <li>Do we need statistics about clicks? How exact, and how fast?</li>
          <li>How many new links per month, and how often is each one opened?</li>
          <li>What is worse: a slow redirect or a few minutes in which no new links can be created?</li>
        </ul>
        <p>Then fix a scope, so that you do not build everything: "I will design creating links, redirects and simple click counts. I leave out user management. Redirects must be fast and always work. Creating links may fail for a short time. Is that fine for you?"</p>
        <p>The last sentence matters. It gives the interviewer the chance to correct you now instead of after 30 minutes.</p>
      `,
    },
    {
      id: 'rough-numbers',
      title: 'Step 2: Rough numbers',
      html: `
        <p>You do not need exact values. You need to know whether one machine is enough or a hundred. Assume the interviewer says: 100 million new links per month, and each is opened 10 times.</p>
        <table>
          <thead><tr><th>Question</th><th>Calculation</th><th>Result</th></tr></thead>
          <tbody>
            <tr><td>Seconds per month</td><td>30 × 24 × 3,600</td><td>about 2.6 million</td></tr>
            <tr><td>New links per second</td><td>100 million ÷ 2.6 million</td><td>about 40</td></tr>
            <tr><td>Redirects per second</td><td>40 × 10</td><td>about 400 on average</td></tr>
            <tr><td>Peak, five times the average</td><td>400 × 5</td><td>about 2,000 per second</td></tr>
            <tr><td>Storage per year at 500 bytes per link</td><td>100 million × 12 × 500 bytes</td><td>about 600 GB</td></tr>
          </tbody>
        </table>
        <p>Say what follows from it: "40 writes per second are easy for one database. 2,000 reads per second are possible as well, but a cache makes sense because the same links are opened again and again. 600 GB a year fits on one server for some time, so I do not start with a distributed database."</p>
        <p>The conclusion is worth more than the numbers. Round generously and say so.</p>
      `,
    },
    {
      id: 'interface-and-data',
      title: 'Step 3: Interface and data',
      html: `
        <p>Two operations are enough:</p>
        <pre><code>POST /links        { "url": "https://example.com/a/very/long/path" }
                   201 Created   { "code": "aZ3kP9q" }

GET  /aZ3kP9q      302 Found     Location: https://example.com/a/very/long/path</code></pre>
        <p>Explain the status code: with 301, browsers may remember the target permanently. That saves requests, but you can no longer count clicks or change the target. With 302 every click comes to us. We want statistics, so 302 fits.</p>
        <p>The table is small: <code>code</code> as the primary key, <code>url</code>, <code>created_at</code>, <code>expires_at</code>. There is one question to discuss: where does the code come from?</p>
        <ul>
          <li><strong>Random, 7 characters from 62:</strong> 62⁷ is about 3.5 trillion possibilities. Collisions are rare, and the primary key detects them. Codes cannot be guessed easily.</li>
          <li><strong>A counter written in base 62:</strong> no collisions, but anybody can count through all links, and the counter has to be shared by all servers.</li>
        </ul>
        <p>"I take random codes and try again on a collision, because it needs no coordination." For more about interfaces, see <a href="/guides/api-design-interview">designing a REST API in an interview</a>.</p>
      `,
    },
    {
      id: 'simple-design',
      title: 'Step 4: A simple design that works',
      html: `
        <p>Draw the smallest version that fulfills the requirements, and follow one request through it:</p>
        <pre><code>Browser -&gt; Load balancer -&gt; Application (2 servers) -&gt; Database
                                                       (1 primary, 1 standby)</code></pre>
        <ol>
          <li>A redirect arrives. The load balancer picks a server.</li>
          <li>The server reads the link by its primary key.</li>
          <li>It answers with 302, or with 404 if the code is unknown or expired.</li>
        </ol>
        <p>The servers keep no state, so one can fail or be added without anybody noticing. The standby takes over when the primary database fails.</p>
        <p>Now check it against your numbers aloud: "This already handles 40 writes per second. For 2,000 reads per second I would like to take load off the database." This way every further component has a reason. Boxes without a reason are the most common weakness in these interviews.</p>
      `,
    },
    {
      id: 'going-deeper',
      title: 'Step 5: Improve what matters',
      html: `
        <h3>Cache</h3>
        <p>Links hardly ever change, and a few are opened very often. The server first asks a cache such as Redis and reads the database only if the link is missing there. Three points show experience:</p>
        <ul>
          <li><strong>Expiry:</strong> entries live for an hour, but never longer than the link itself.</li>
          <li><strong>Deleted links:</strong> remove the entry when a link is deleted. If that fails, the link works for up to an hour longer. Ask whether that is acceptable.</li>
          <li><strong>A popular entry expires:</strong> hundreds of requests may ask the database at once. Let only one of them load the value while the others wait.</li>
        </ul>
        <h3>Queue</h3>
        <p>Counting clicks must not slow down the redirect. The server puts an event into a queue, and a background process adds up the counts every few seconds. If the process fails, events wait, and redirects still work. The price: the statistics are a few seconds behind, and an event can arrive twice. For click counts that is fine. For invoices it would not be.</p>
        <h3>Consistency</h3>
        <p>If you add read replicas, somebody may create a link, open it at once and get a 404, because the replica is not up to date. A simple solution: ask the primary database once before you answer with 404.</p>
        <h3>More data than one server can hold</h3>
        <p>Only now talk about partitioning. The code is a good key, because every read contains it and random codes spread evenly. Say when you would do it: "At 600 GB a year I would plan this for the third year, not for the start."</p>
      `,
    },
    {
      id: 'failures-and-cost',
      title: 'Step 6: Failures, abuse and cost',
      html: `
        <p>Go through your drawing and ask for each part: what happens if it is gone?</p>
        <table>
          <thead><tr><th>Failure</th><th>Effect</th><th>Answer</th></tr></thead>
          <tbody>
            <tr><td>One application server</td><td>None</td><td>The load balancer checks health and leaves it out</td></tr>
            <tr><td>Cache</td><td>Slower, more load on the database</td><td>Short timeout, limit parallel database reads</td></tr>
            <tr><td>Primary database</td><td>No new links for a moment, redirects from the cache still work</td><td>Standby takes over automatically</td></tr>
            <tr><td>Queue</td><td>Clicks are not counted</td><td>Redirect anyway, note the loss in the metrics</td></tr>
          </tbody>
        </table>
        <p>Then mention what people will try: links to harmful pages, and scripts that create millions of links. Check targets against a list of known harmful addresses and limit requests per user and address.</p>
        <p>One sentence about cost is rare and leaves a good impression: "The most expensive parts are the database with its standby and the traffic. I would keep two small application servers until the metrics show that we need more."</p>
        <p>Name three measurements you would watch: the duration of redirects at the 99th percentile, the share of answers from the cache, and the length of the queue.</p>
      `,
    },
    {
      id: 'practice',
      title: 'How to practice',
      html: `
        <p>Take a pen, a timer and one of these tasks: a parking garage with free places per floor, a chat for a school, a ticket sale for one large concert, image uploads for a marketplace. Use the plan from the first section and speak aloud, even when you are alone.</p>
        <p>Afterwards check yourself:</p>
        <ul>
          <li>Did I ask at least four questions before I drew anything?</li>
          <li>Did every number lead to a decision?</li>
          <li>Can I say for every box what would happen without it?</li>
          <li>Did I name at least two disadvantages of my own design?</li>
          <li>Did I leave time for failures?</li>
        </ul>
        <p>If the interviewer changes a requirement in the middle, that is not a sign that you did something wrong. Say what stays and what changes: "If links must never be lost, I would confirm a new link only after the standby has it as well. Creating links then becomes a little slower." Reacting calmly to a change is part of the job.</p>
        <p>You do not need to know every product. "A message queue, for example RabbitMQ" is enough. If you name a technology, expect a question about it, so name only those you can explain.</p>
      `,
    },
  ],
};

export default guide;
