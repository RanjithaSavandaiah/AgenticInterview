import type { QuestionTopic } from '../question.model';

const topic: QuestionTopic = {
  slug: 'system-design',
  title: 'System design',
  description:
    'System design interview questions with worked answers on requirements, load balancing, caching, queues, scaling databases and complete design exercises.',
  introduction: `<p>A system design interview is usually one open problem, such as "design a ticket shop", discussed for 45 to 60 minutes. There is no single correct diagram. The interviewer watches how you turn a vague request into requirements, how you choose between options, and whether you notice what can fail.</p>
<p>A useful order is: clarify the scope, estimate the load, define the main API calls and data, draw a simple version that works, and then improve the part that is under the most pressure. Leave time for failures and monitoring.</p>
<p>To prepare, practice aloud with a timer. Take a product you know and explain how one request travels through it. For every component you add, say which problem it solves and what it costs. Junior candidates are normally asked about building blocks such as load balancers and caches. Senior candidates are expected to lead the discussion and defend their trade-offs.</p>`,
  questions: [
    {
      id: 'clarify-requirements-first',
      question: 'You are asked to design a photo sharing service. What do you clarify before you draw anything?',
      level: 'Junior',
      lookingFor: 'Whether you define the problem and its limits before choosing technology.',
      answer: `<p>I first agree on what the system must do, then on how well it must do it. Without that, I could design a very good solution to the wrong problem.</p>
<ul>
<li><strong>Functions:</strong> Can users upload, view and share photos? Do we need comments, search or editing? What is out of scope today?</li>
<li><strong>Load:</strong> How many daily users, how many uploads and views per user, and how large is a photo?</li>
<li><strong>Quality:</strong> How fast must a photo appear? May a new photo be visible to friends a few seconds late? Can we ever lose one?</li>
</ul>
<p>Then I do a rough calculation. If one million users each upload one photo of 2 MB per day, we store about 2 TB of new data daily, before copies. That tells me photos belong in object storage, while the database only holds metadata.</p>
<p>I limit this step to about five minutes. If the interviewer has no number, I state an assumption, write it down and continue. The aim is to find the requirements that change the design, not to collect every detail.</p>`,
      followUps: [
        'Which of your assumptions would change the design most if it were wrong?',
        'How would you estimate the read traffic from the same numbers?',
        'What would you leave out of a first version?',
      ],
    },
    {
      id: 'load-balancer-and-stateless-servers',
      question: 'What does a load balancer do, and what must be true about the servers behind it?',
      level: 'Junior',
      lookingFor: 'Whether you understand horizontal scaling and why server state makes it difficult.',
      answer: `<p>A load balancer receives requests and distributes them across several servers. It gives us more capacity, and it keeps the service available when one server fails, because it runs health checks and stops sending traffic to unhealthy servers.</p>
<p>For this to work well, any server should be able to handle any request. That means the servers should be stateless: they do not keep important user data only in their own memory or on their local disk.</p>
<p>For example, suppose a shopping cart is stored in the memory of server A. The next request goes to server B, and the cart looks empty. I would move the cart to a shared store such as Redis or a database. Then a server can restart without losing carts.</p>
<p>Sticky sessions are an alternative: the load balancer sends the same user to the same server. They are quick to introduce, but load can become uneven, and users still lose their state if that server dies.</p>
<p>The load balancer must also be redundant. Otherwise it becomes the new single point of failure.</p>`,
      followUps: [
        'What should a health check endpoint test, and what should it not test?',
        'When would least connections work better than round robin?',
        'How would you handle long-lived WebSocket connections?',
      ],
    },
    {
      id: 'where-to-add-a-cache',
      question: 'A product page is slow because it reads the same data again and again. How would you add a cache?',
      level: 'Mid',
      lookingFor: 'Whether you can place a cache for a reason and explain how stale data is controlled.',
      answer: `<p>I would first measure which query is slow, because a missing index may be the real problem. If the data is read often and changes rarely, I would use the cache-aside pattern.</p>
<ol>
<li>The application looks for the product in the cache.</li>
<li>On a miss, it reads the database and stores the result with an expiry time.</li>
<li>When a product is updated, the application writes to the database and then deletes the cache entry.</li>
</ol>
<p>The difficult part is stale data. I would ask how old each field may be. A description can be ten minutes old. The price on the page may be slightly old too, but checkout must read the current price from the database.</p>
<p>I would also plan for a popular entry that expires. Hundreds of requests could then hit the database together. A short lock can let one request rebuild the entry while others wait or receive the old value. Random variation in expiry times prevents many keys from expiring at once.</p>
<p>The cost is another system to operate, so the page must still work, perhaps more slowly, when the cache is down.</p>`,
      followUps: [
        'Why delete the cache entry on update instead of writing the new value into it?',
        'How would you decide whether the cache is worth keeping?',
        'What could happen to the database if the whole cache restarts empty?',
      ],
    },
    {
      id: 'design-url-shortener',
      question: 'Design a URL shortener. How do you create the short codes and serve the redirects?',
      level: 'Mid',
      lookingFor: 'Whether you can deliver a complete small design and identify its read-heavy nature.',
      answer: `<p>The core is a mapping from a short code to a long URL. Creating links is rare compared with opening them, so I would optimize for fast reads.</p>
<p><strong>Codes:</strong> With 62 characters, meaning letters and digits, seven positions give about 3.5 trillion combinations. I would generate a random code and insert it with a unique constraint. If it already exists, I try again. A counter converted to base 62 avoids collisions, but people can guess neighboring links.</p>
<p><strong>Redirect:</strong> The service looks up the code in a cache, then in the database. A key-value store fits well because we nearly always read by one key. Mappings rarely change, so they are easy to cache.</p>
<p><strong>Status code:</strong> A 301 is permanent, and browsers may cache it. That reduces load, but we may miss later clicks. A 302 is better if we need click counts or want to change the target.</p>
<p><strong>Analytics:</strong> I would send click events to a queue, so counting never delays the redirect. The count may be a little behind, which is acceptable here.</p>
<p>I would also add rate limits and checks for malicious URLs, because such services attract abuse.</p>`,
      followUps: [
        'How would you support custom codes and expiry dates?',
        'What changes if one link suddenly receives most of the traffic?',
        'How would you remove a malicious link that is already cached?',
      ],
    },
    {
      id: 'queue-instead-of-direct-call',
      question: 'When would you put a message queue between two services instead of calling the second one directly?',
      level: 'Mid',
      lookingFor: 'Whether you know the benefits of asynchronous work and the new problems it brings.',
      answer: `<p>I use a queue when the caller does not need the result immediately, or when the second service is slower or less reliable than the first. If the user needs the answer to continue, I normally keep a direct call.</p>
<p>Take an online shop. Checking stock must happen before we confirm the order, so that is a direct call. Sending the confirmation email and creating the invoice can happen later. The order service publishes an event, and other services process it. If the email service is down for ten minutes, orders still work and messages wait in the queue.</p>
<p>A queue also absorbs peaks. Workers process at a steady speed while the queue grows for a short time.</p>
<p>The price is more complexity. Many queues deliver a message at least once, so consumers must handle duplicates, for example by storing processed message IDs. Messages that always fail need a dead-letter queue and someone who looks at it. I would alert on the age of the oldest message.</p>
<p>A queue does not fix a permanent lack of capacity. If messages always arrive faster than we process them, the delay only grows.</p>`,
      followUps: [
        'How do you make sure the order is saved and the event is published, not only one of them?',
        'What would you do if messages for the same order must be processed in sequence?',
        'How would you show progress to a user whose work is in the queue?',
      ],
    },
    {
      id: 'prevent-double-booking',
      question: 'Design seat booking for a concert. How do you stop two people from buying the same seat?',
      level: 'Senior',
      lookingFor: 'Whether you can protect a critical rule under concurrency and across a slow external payment.',
      answer: `<p>I would let the database enforce the rule and use a short reservation while the customer pays. Checking first and writing later is not safe, because two requests can both see a free seat.</p>
<p>When a user selects a seat, I run one conditional update:</p>
<pre><code>UPDATE seats
SET status = 'HELD', held_by = :user, held_until = :expiry
WHERE id = :seat
  AND (status = 'FREE'
       OR (status = 'HELD' AND held_until &lt; :now));</code></pre>
<p>If one row changed, the user has the seat for perhaps eight minutes. If no row changed, somebody else was faster. I never keep a database transaction open during payment.</p>
<p>After payment succeeds, a second conditional update changes the seat from held to sold, but only if this user still holds it. Payment messages can arrive late or twice, so the handler must be idempotent. If the hold has expired and the seat is gone, we refund automatically.</p>
<p>The seat map can be a few seconds old, because the update makes the final decision. For a very popular sale, I would add a waiting room in front. It limits how many users compete at once and protects the database, at the cost of a slower experience.</p>`,
      followUps: [
        'How would you hold four neighboring seats together without deadlocks?',
        'How would you choose the length of the hold?',
        'What happens if your service crashes after payment but before the seat is marked as sold?',
      ],
    },
    {
      id: 'scale-an-overloaded-database',
      question: 'Your main relational database is close to its limit. In what order would you try to scale it?',
      level: 'Senior',
      lookingFor: 'Whether you exhaust simple, reversible options before accepting the cost of sharding.',
      answer: `<p>I would go from cheap and reversible to expensive and permanent. First I need to know the limit: CPU, disk, memory, connections or locks. Each has a different solution.</p>
<ol>
<li><strong>Reduce work:</strong> fix the most expensive queries, add missing indexes, use connection pooling and move old data to an archive.</li>
<li><strong>Use a larger machine:</strong> this often buys enough time and needs no application change.</li>
<li><strong>Move reads away:</strong> add a cache or read replicas. Replicas can lag, so a user who just saved a profile should read from the primary for a moment.</li>
<li><strong>Split by function:</strong> for example, move audit events to their own database.</li>
<li><strong>Shard:</strong> distribute rows across databases when writes or data size exceed one machine.</li>
</ol>
<p>Read replicas do not solve a write problem, because every replica must apply the same writes.</p>
<p>For sharding, the key matters most. In a business application, customer ID is often good because most queries stay inside one customer. A very large customer can still overload one shard. We also lose simple joins and transactions across shards, and moving data later is hard. That is why I leave it until last.</p>`,
      followUps: [
        'How would you move a live table to shards without a long outage?',
        'How would you deal with one customer who is much larger than the others?',
        'Which measurements would tell you that a larger machine will not help?',
      ],
    },
    {
      id: 'design-social-feed',
      question: 'How would you build the home feed of a social network where some accounts have millions of followers?',
      level: 'Senior',
      lookingFor: 'Whether you can compare work at write time with work at read time and combine both.',
      answer: `<p>I would prepare feeds in advance for normal accounts and add posts from very large accounts when the feed is read.</p>
<p>There are two basic options. With <strong>fan-out on write</strong>, a new post is added to the stored feed of each follower. Reading is fast, but a post from an account with ten million followers creates ten million writes. With <strong>fan-out on read</strong>, we collect recent posts from all followed accounts when the user opens the app. Writing is cheap, but reading is slow for someone who follows many accounts.</p>
<p>In the mixed design, a post is stored once and an event goes to a queue. Workers add only the post ID to followers' feeds. For large accounts we skip this step. At read time, the feed service merges the prepared IDs with recent posts from the few large accounts the user follows, then loads the content from a cache.</p>
<p>To save storage, I would keep only the latest several hundred IDs and skip inactive users. Their feed is rebuilt when they return.</p>
<p>A post may appear some seconds late, which is acceptable. Deleted or private posts are different, so I check visibility again when the feed is read.</p>`,
      followUps: [
        'How would you choose the follower limit between the two methods?',
        'How would pagination work while new posts keep arriving?',
        'What would you change if the feed were ranked instead of sorted by time?',
      ],
    },
  ],
  mistakes: [
    'Naming products such as Kafka or Kubernetes before saying which problem they should solve.',
    'Starting with a design for millions of users when the stated load fits on one database and a few servers.',
    'Drawing only the successful path and never discussing timeouts, retries, duplicates or lost components.',
    'Saying that a cache or replica makes the system faster without explaining how stale data is handled.',
    'Talking for twenty minutes without checking which part the interviewer wants to explore.',
    'Presenting a choice as perfect instead of naming what it makes harder.',
  ],
};

export default topic;
