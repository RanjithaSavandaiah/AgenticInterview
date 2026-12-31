import type { QuestionTopic } from '../question.model';

const topic: QuestionTopic = {
  slug: 'sql-databases',
  title: 'SQL and databases',
  description:
    'SQL interview questions with worked answers in PostgreSQL: joins, grouping, window functions, indexes, data modeling, race conditions, query plans and safe migrations.',
  introduction: `<p>Database interviews usually have two parts. In the first part you write queries for a small schema, often customers, orders and order lines. In the second part you talk about behavior: why a query is slow, what happens when two users write at the same time, or how to change a table without stopping the application.</p>
<p>When you write a query, start with one sentence about the result: "one row per customer, including customers without orders". This sentence decides the join and the grouping, and it lets the interviewer correct you early. Then test your query in your head with an empty table, a duplicate and a <code>NULL</code>.</p>
<p>The examples use PostgreSQL. The ideas are similar in other databases, but details such as locking and default isolation levels differ, so say which system you know. To prepare, install PostgreSQL, create a table with a few hundred thousand rows and read real plans with <code>EXPLAIN</code>. Seeing a plan change after you add an index teaches more than a list of rules.</p>`,
  questions: [
    {
      id: 'left-join-filter',
      question:
        'You want all customers and their open orders. You use a LEFT JOIN, but customers without open orders are missing. Why?',
      level: 'Junior',
      lookingFor: 'Whether you understand when a join condition and a WHERE condition are applied.',
      answer: `<p>The filter on the order is probably in the <code>WHERE</code> clause. A <code>LEFT JOIN</code> keeps a customer without a match and fills the order columns with <code>NULL</code>. Then <code>WHERE o.status = 'open'</code> is checked. <code>NULL = 'open'</code> is not true, so the row is removed. The query behaves like an <code>INNER JOIN</code>.</p>
<pre><code>-- Loses customers without open orders
SELECT c.name, o.id
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id
WHERE o.status = 'open';

-- Keeps every customer
SELECT c.name, o.id
FROM customers c
LEFT JOIN orders o
  ON o.customer_id = c.id
 AND o.status = 'open';</code></pre>
<p>In the second query, the status is part of the matching rule. If no open order matches, the customer still appears once with <code>NULL</code> in the order column.</p>
<p>A filter on the left table is different. For example, <code>c.country = 'DE'</code> belongs in <code>WHERE</code>, because I really want to remove those customers.</p>
<p>The same mechanism is useful when I search for missing data. <code>LEFT JOIN</code> with <code>WHERE o.id IS NULL</code> finds customers without any order. I often prefer <code>NOT EXISTS</code> for that, because it states the intention directly. One more point: a customer with three open orders appears three times, so I would ask whether the result should have one row per customer.</p>`,
      followUps: [
        'How would you return each customer once, with the number of open orders?',
        'What can go wrong with NOT IN when the subquery returns a NULL?',
        'When would you use a FULL OUTER JOIN?',
      ],
    },
    {
      id: 'where-and-having',
      question:
        'Find customers who placed at least three orders in 2026. Which condition goes into WHERE, and which goes into HAVING?',
      level: 'Junior',
      lookingFor: 'Whether you know the logical order of a query and can reason about groups.',
      answer: `<p>The year goes into <code>WHERE</code>, and the number of orders goes into <code>HAVING</code>. <code>WHERE</code> filters single rows before they are grouped. <code>HAVING</code> filters groups after the counting is done.</p>
<pre><code>SELECT c.id, c.name, count(*) AS order_count
FROM customers c
JOIN orders o ON o.customer_id = c.id
WHERE o.created_at &gt;= '2026-01-01'
  AND o.created_at &lt;  '2027-01-01'
GROUP BY c.id, c.name
HAVING count(*) &gt;= 3
ORDER BY order_count DESC;</code></pre>
<p>I cannot write <code>WHERE count(*) &gt;= 3</code>, because the groups do not exist yet at that point. The other direction matters for speed: a condition on single rows should be in <code>WHERE</code>, so the database groups fewer rows.</p>
<p>I wrote the date as a range with an open end. <code>BETWEEN '2026-01-01' AND '2026-12-31'</code> would lose most of the last day when the column contains a time. A range on the plain column can also use a normal index, while <code>extract(year FROM created_at) = 2026</code> cannot. With <code>timestamptz</code>, I would also ask which time zone defines the year.</p>
<p>If the question were "fewer than three orders", this query would be wrong, because customers without orders are missing. Then I need a <code>LEFT JOIN</code>, the date condition in <code>ON</code>, and <code>count(o.id)</code>. <code>count(*)</code> would count the empty row as one order.</p>`,
      followUps: [
        'Write the version for customers with fewer than three orders.',
        'Why does PostgreSQL not accept the alias order_count in HAVING?',
        'How would you show the number of open and closed orders in two columns?',
      ],
    },
    {
      id: 'latest-order-per-customer',
      question: 'Return the latest order for each customer, with all columns of that order. How do you write it?',
      level: 'Mid',
      lookingFor: 'Whether you can solve a "top row per group" task and handle ties in a clear way.',
      answer: `<p>I would number the orders of each customer from newest to oldest and keep number one. A window function can do this without losing the other columns:</p>
<pre><code>SELECT id, customer_id, status, total, created_at
FROM (
  SELECT o.*,
         row_number() OVER (
           PARTITION BY customer_id
           ORDER BY created_at DESC, id DESC
         ) AS position
  FROM orders o
) ranked
WHERE position = 1;</code></pre>
<p><code>GROUP BY customer_id</code> with <code>max(created_at)</code> gives me the date, but not the other columns of that order. I would have to join back to the table, and two orders with the same time would both appear. Here, <code>id DESC</code> breaks the tie, so the result is always the same. The filter must be outside, because window functions are calculated after <code>WHERE</code>.</p>
<p>PostgreSQL also has a shorter form:</p>
<pre><code>SELECT DISTINCT ON (customer_id) *
FROM orders
ORDER BY customer_id, created_at DESC, id DESC;</code></pre>
<p>I like <code>DISTINCT ON</code> for exactly one row, but it does not exist in most other databases. <code>row_number()</code> also works for the latest three orders.</p>
<p>Both versions may read the whole table. If I need this for only a few customers, a <code>LATERAL</code> join with <code>LIMIT 1</code> and an index on <code>(customer_id, created_at DESC, id DESC)</code> can jump directly to the right rows.</p>`,
      followUps: [
        'What is the difference between row_number, rank and dense_rank?',
        'How would you include customers who have no orders?',
        'How would you calculate the days between an order and the previous one?',
      ],
    },
    {
      id: 'composite-index-order',
      question:
        'A query filters by customer_id and sorts by created_at. Which index do you create, and does the column order matter?',
      level: 'Mid',
      lookingFor: 'Whether you can explain how a B-tree is sorted and what an index costs.',
      answer: `<p>I would create one index on both columns, with <code>customer_id</code> first. The order matters because a B-tree is sorted by the first column, and then by the second column inside each value of the first.</p>
<pre><code>CREATE INDEX orders_customer_created_idx
  ON orders (customer_id, created_at DESC);

SELECT id, status, total
FROM orders
WHERE customer_id = 42
ORDER BY created_at DESC
LIMIT 20;</code></pre>
<p>A phone book works in the same way. It is sorted by last name and then first name. Finding everyone called "Meyer" is easy, and those entries are already sorted by first name. Finding everyone called "Anna" is hard.</p>
<p>For this query, PostgreSQL goes to customer 42, reads 20 entries in the right order and stops. It does not need a sort. With the columns reversed, it would walk through the orders of all customers to find those of customer 42. A useful rule is: columns compared with <code>=</code> first, then the column for the range or the sort.</p>
<p>Newer PostgreSQL versions can sometimes skip over a first column that has few different values, but I would not design an index around that.</p>
<p>Every index needs disk space and makes writes slower, because each insert must update it. PostgreSQL may also ignore an index when the query returns a large part of the table, because reading the table directly is cheaper. So I create indexes for real queries and check them with <code>EXPLAIN</code>.</p>`,
      followUps: [
        'Would this index help a query that filters only by created_at?',
        'What is an index-only scan, and what does INCLUDE do?',
        'Why does an index on email not help with WHERE lower(email) = ...?',
      ],
    },
    {
      id: 'copy-price-to-order-line',
      question:
        'An order line stores the unit price, although the product table already has a price. Is this bad duplication?',
      level: 'Mid',
      lookingFor: 'Whether you apply normalization by meaning and can say when stored duplicates are justified.',
      answer: `<p>No, because the two prices are different facts. <code>products.price</code> is the price today. <code>order_lines.unit_price</code> is the price the customer agreed to. If I read the price from the product, every old invoice would change when the shop changes a price.</p>
<pre><code>CREATE TABLE order_lines (
  order_id   bigint NOT NULL REFERENCES orders (id),
  line_no    int NOT NULL,
  product_id bigint NOT NULL REFERENCES products (id),
  quantity   int NOT NULL CHECK (quantity &gt; 0),
  unit_price numeric(12, 2) NOT NULL CHECK (unit_price &gt;= 0),
  PRIMARY KEY (order_id, line_no)
);</code></pre>
<p>Normalization means that each fact is stored in one place. The customer's email in every order row would be real duplication: one change needs many updates, and some rows may be forgotten. My test question is: when the source changes, should this value change too? If yes, I store a reference. If no, I store a copy.</p>
<p>Sometimes I duplicate data on purpose for speed, for example an <code>orders.total</code> column so that a list does not have to add up all lines. This is a real duplicate, so I need a rule that keeps it correct, such as updating it in the same transaction as the lines. I would add it only after I have measured a problem.</p>
<p>I use <code>numeric</code> for money, because floating point types cannot store values such as 0.10 exactly. A shop with several currencies also needs a currency code on the order.</p>`,
      followUps: [
        'How would you store the delivery address of an order?',
        'How would you find orders where the stored total does not match the lines?',
        'When would you put data into a jsonb column instead of normal columns?',
      ],
    },
    {
      id: 'last-item-race',
      question:
        'Two customers buy the last item at the same moment. How do you make sure that only one of them gets it?',
      level: 'Senior',
      lookingFor:
        'Whether you can find a race condition between a read and a write and choose a fitting lock strategy.',
      answer: `<p>I would do the check and the change in one statement. The unsafe version reads the stock in the application, sees 1, and then writes 0. Two requests can both read 1 before either of them writes. A transaction alone does not prevent this at the default level, <code>READ COMMITTED</code>.</p>
<pre><code>UPDATE products
SET stock = stock - 1
WHERE id = 42
  AND stock &gt;= 1
RETURNING stock;</code></pre>
<p>The first update locks the row. The second one waits. After the first transaction commits, PostgreSQL checks the condition again with the new value, finds 0, and updates no row. The application sees an empty result and shows "sold out". I create the order in the same transaction, and I add <code>CHECK (stock &gt;= 0)</code> as a last protection against other code.</p>
<p>If the decision needs more logic than one condition, I read the row with <code>SELECT ... FOR UPDATE</code> first. Other buyers of this product then wait until my transaction ends. If the rule covers several rows, <code>SERIALIZABLE</code> can detect the conflict, but the application must retry failed transactions.</p>
<p>Locks have limits. The transaction must be short, so I never call a payment provider while I hold the lock. Instead, I reserve the item with an expiry time, commit, and then take the payment. If an order contains several products, I lock them in a fixed order, for example by id, to avoid deadlocks.</p>`,
      followUps: [
        'What happens to the reservation if the payment never finishes?',
        'How does optimistic locking with a version column compare to this?',
        'Thousands of people buy the same product at once. Where is the bottleneck?',
      ],
    },
    {
      id: 'read-a-query-plan',
      question: 'A query was fast for months and now takes 20 seconds. How do you use EXPLAIN to find the reason?',
      level: 'Senior',
      lookingFor: 'Whether you can read a plan, compare estimates with reality and avoid guessing at indexes.',
      answer: `<p>I would run <code>EXPLAIN (ANALYZE, BUFFERS)</code> with the real parameter values and look for the step where the estimated and the actual row counts are far apart. This is a shortened example:</p>
<pre><code>Nested Loop  (rows=12) (actual rows=48210 loops=1)
  -&gt;  Seq Scan on orders  (rows=12) (actual rows=48210 loops=1)
        Filter: (status = 'open'::text)
  -&gt;  Index Scan using order_lines_pkey on order_lines
        (rows=1) (actual rows=1 loops=48210)</code></pre>
<p>The planner expected 12 open orders and found 48,210. For 12 rows, a nested loop is a good choice. For 48,210 rows, it repeats the inner index scan 48,210 times. The time shown for an inner step is per loop, so I multiply it by <code>loops</code>.</p>
<p>The first fix here is <code>ANALYZE orders</code>, because old statistics are a likely cause. If two filtered columns depend on each other, such as city and postal code, <code>CREATE STATISTICS</code> can help. After that, I check whether an index is missing. A sequential scan is not always wrong, because it is the best plan when most rows are needed.</p>
<p>I also ask what changed: more data, a new release, or a different parameter. A query can also be slow because it waits for a lock. Then the plan looks normal, and I check <code>pg_stat_activity</code>.</p>
<p><code>EXPLAIN ANALYZE</code> really runs the statement. For an update or delete, I run it inside a transaction and roll back, and I am careful on a busy production system.</p>`,
      followUps: [
        'What do the buffer numbers tell you that the time does not?',
        'When does PostgreSQL choose a hash join instead of a nested loop?',
        'How would you find the most expensive queries of the whole system?',
      ],
    },
    {
      id: 'migration-without-downtime',
      question:
        'You must add a required column to a table with 200 million rows while the application is running. What are your steps?',
      level: 'Senior',
      lookingFor: 'Whether you know which schema changes block other work and can split a change into safe steps.',
      answer: `<p>I would split the change into small steps, so that no step holds a strong lock for a long time and old and new application versions both work.</p>
<p>If one constant default is correct for all rows, it is easy. <code>ADD COLUMN ... NOT NULL DEFAULT 'EUR'</code> does not rewrite the table in current PostgreSQL versions. If each row needs its own value, I do this:</p>
<ol>
<li>Add the column without <code>NOT NULL</code>.</li>
<li>Release code that writes the column for new and changed rows.</li>
<li>Fill old rows in batches, for example 5,000 at a time, each in its own transaction.</li>
<li>Add and validate a check, then set <code>NOT NULL</code>.</li>
</ol>
<pre><code>SET lock_timeout = '3s';

ALTER TABLE orders
  ADD CONSTRAINT orders_region_required
  CHECK (region IS NOT NULL) NOT VALID;

ALTER TABLE orders VALIDATE CONSTRAINT orders_region_required;

ALTER TABLE orders ALTER COLUMN region SET NOT NULL;
ALTER TABLE orders DROP CONSTRAINT orders_region_required;</code></pre>
<p>I run these as separate transactions. Validation reads the whole table, but normal reads and writes continue. <code>SET NOT NULL</code> can then use the valid check and skip its own scan.</p>
<p>The timeout is important. A waiting <code>ALTER TABLE</code> also blocks the queries that come after it, so it is better to fail quickly and try again. If I need an index, I use <code>CREATE INDEX CONCURRENTLY</code>.</p>
<p>The price is several releases instead of one. For a small table, one simple migration is fine.</p>`,
      followUps: [
        'How would you rename a column without downtime?',
        'How do you control the load that the backfill creates?',
        'What do you do if CREATE INDEX CONCURRENTLY fails halfway?',
      ],
    },
  ],
  mistakes: [
    'Writing the query before saying what one row of the result means.',
    'Adding DISTINCT to hide duplicate rows that come from a wrong join.',
    'Forgetting NULL, for example in NOT IN, in comparisons with <> and in counts after a LEFT JOIN.',
    'Suggesting an index for every slow query without asking about the plan, the data size or the cost for writes.',
    'Believing that a transaction with the default isolation level prevents every race condition.',
    'Building SQL by joining strings with user input instead of using parameters.',
  ],
};

export default topic;
