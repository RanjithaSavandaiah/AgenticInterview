import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'schema-and-approach',
      title: 'The schema and a way to answer',
      html: `
      <p>All examples use PostgreSQL. Most of them work in other databases too, but dates, plans and isolation levels differ. In an interview, ask which dialect you should use.</p>
      <p>Paste this small schema into an empty test database, so you can run the queries yourself:</p>
      <pre><code>CREATE TABLE customers (
  id   integer PRIMARY KEY,
  name text NOT NULL
);

CREATE TABLE orders (
  id          integer PRIMARY KEY,
  customer_id integer NOT NULL REFERENCES customers (id),
  status      text NOT NULL,
  total       numeric(10, 2) NOT NULL,
  created_at  timestamptz NOT NULL
);

INSERT INTO customers VALUES
  (1, 'Amal'), (2, 'Bo'), (3, 'Chen');

INSERT INTO orders VALUES
  (10, 1, 'paid',      50.00, '2026-03-01 10:00+00'),
  (11, 1, 'paid',      70.00, '2026-03-05 10:00+00'),
  (12, 1, 'canceled', 20.00, '2026-03-06 10:00+00'),
  (13, 2, 'canceled', 30.00, '2026-03-02 10:00+00');</code></pre>
      <p>Before you write a query, say three things: what one result row represents, which tables you need, and what happens to rows without a match. For example: "One row per customer. I need customers and orders. Customers without orders must stay in the result with zero." This prevents most of the mistakes below.</p>
    `,
    },
    {
      id: 'joins',
      title: 'Joins: keep the rows without a match',
      html: `
      <p><strong>Task:</strong> List every customer with the number of paid orders, including customers who have none.</p>
      <pre><code>SELECT c.id, c.name, count(o.id) AS paid_orders
FROM customers AS c
LEFT JOIN orders AS o
  ON o.customer_id = c.id
 AND o.status = 'paid'
GROUP BY c.id, c.name
ORDER BY c.id;</code></pre>
      <table>
        <thead><tr><th>id</th><th>name</th><th>paid_orders</th></tr></thead>
        <tbody>
          <tr><td>1</td><td>Amal</td><td>2</td></tr>
          <tr><td>2</td><td>Bo</td><td>0</td></tr>
          <tr><td>3</td><td>Chen</td><td>0</td></tr>
        </tbody>
      </table>
      <p><strong>The common mistake:</strong> writing <code>WHERE o.status = 'paid'</code> instead of putting the condition in <code>ON</code>. For Chen, all order columns are NULL after the left join. The WHERE clause removes this row, so the query behaves like an inner join. Bo disappears as well.</p>
      <p><strong>The second mistake:</strong> using <code>count(*)</code>. It counts rows, and a customer without a match still has one row. <code>count(o.id)</code> counts only values that are not NULL.</p>
      <p>What you can say: "Conditions on the optional table go into ON, because I want to limit the matches and not the customers."</p>
    `,
    },
    {
      id: 'grouping',
      title: 'Grouping: do not multiply your totals',
      html: `
      <p>Add a table for the items of an order:</p>
      <pre><code>CREATE TABLE order_items (
  order_id integer NOT NULL REFERENCES orders (id),
  product  text NOT NULL,
  quantity integer NOT NULL CHECK (quantity &gt; 0),
  PRIMARY KEY (order_id, product)
);

INSERT INTO order_items VALUES
  (10, 'cable', 2), (10, 'lamp', 1), (11, 'desk', 1);</code></pre>
      <p><strong>Task:</strong> For each customer with more than 100 in paid orders, show the revenue and the number of units.</p>
      <pre><code>WITH units_per_order AS (
  SELECT order_id, sum(quantity) AS units
  FROM order_items
  GROUP BY order_id
)
SELECT o.customer_id,
       sum(o.total) AS revenue,
       coalesce(sum(u.units), 0) AS units
FROM orders AS o
LEFT JOIN units_per_order AS u ON u.order_id = o.id
WHERE o.status = 'paid'
GROUP BY o.customer_id
HAVING sum(o.total) &gt; 100;</code></pre>
      <p>The result is customer 1 with revenue 120.00 and 4 units.</p>
      <p><strong>The common mistake:</strong> joining <code>orders</code> directly with <code>order_items</code> and then using <code>sum(o.total)</code>. Order 10 has two items, so its total is counted twice, and the revenue becomes 170.00. <code>sum(DISTINCT o.total)</code> is not a repair, because two different orders can have the same total. Bring the detail table to one row per order first.</p>
      <p>Also explain the two filters: WHERE removes rows before grouping. HAVING removes groups after the sums are calculated.</p>
    `,
    },
    {
      id: 'window-functions',
      title: 'Window functions: the newest row per group',
      html: `
      <p><strong>Task:</strong> Show the complete newest order of each customer.</p>
      <pre><code>SELECT id, customer_id, status, total, created_at
FROM (
  SELECT o.*,
         row_number() OVER (
           PARTITION BY customer_id
           ORDER BY created_at DESC, id DESC
         ) AS rn
  FROM orders AS o
) AS ranked
WHERE rn = 1
ORDER BY customer_id;</code></pre>
      <p>This returns order 12 for customer 1 and order 13 for customer 2. A window function calculates a value over related rows but keeps every row. GROUP BY would reduce them to one row per group.</p>
      <p><strong>The common mistake:</strong> writing <code>WHERE row_number() OVER (...) = 1</code> in the same query. PostgreSQL reports an error, because WHERE is evaluated before window functions. You need a subquery or a CTE.</p>
      <p><strong>A quieter mistake:</strong> sorting only by <code>created_at</code>. If two orders have the same time, either one can win. Adding <code>id</code> makes the result stable.</p>
      <p>Interviewers often ask for the difference between the ranking functions. For the values 90, 80, 80 and 70 in descending order:</p>
      <table>
        <thead><tr><th>Function</th><th>Result</th><th>Use it for</th></tr></thead>
        <tbody>
          <tr><td>row_number()</td><td>1, 2, 3, 4</td><td>Exactly one row per position</td></tr>
          <tr><td>rank()</td><td>1, 2, 2, 4</td><td>Places in a competition</td></tr>
          <tr><td>dense_rank()</td><td>1, 2, 2, 3</td><td>The second highest distinct value</td></tr>
        </tbody>
      </table>
    `,
    },
    {
      id: 'null-traps',
      title: 'NULL traps: three-valued logic',
      html: `
      <pre><code>CREATE TABLE employees (
  id         integer PRIMARY KEY,
  name       text NOT NULL,
  manager_id integer REFERENCES employees (id)
);

INSERT INTO employees VALUES
  (1, 'Dana', NULL), (2, 'Eli', 1), (3, 'Fay', 1);</code></pre>
      <p><strong>Task:</strong> Find all employees who manage nobody.</p>
      <pre><code>SELECT e.id, e.name
FROM employees AS e
WHERE NOT EXISTS (
  SELECT 1
  FROM employees AS r
  WHERE r.manager_id = e.id
);</code></pre>
      <p>The result is Eli and Fay.</p>
      <p><strong>The common mistake:</strong> <code>WHERE id NOT IN (SELECT manager_id FROM employees)</code>. It returns no rows at all. The subquery contains NULL, and <code>2 &lt;&gt; NULL</code> is neither true nor false. It is unknown, and WHERE keeps only rows for which the condition is true.</p>
      <p>The same rule explains three other surprises:</p>
      <ul>
        <li><code>manager_id = NULL</code> never finds a row. Use <code>manager_id IS NULL</code>.</li>
        <li><code>manager_id &lt;&gt; 1</code> does not return Dana. Use <code>manager_id IS DISTINCT FROM 1</code> if NULL should count as different.</li>
        <li><code>avg(column)</code> ignores NULL values. If NULL means zero in your case, write <code>avg(coalesce(column, 0))</code>, but check that meaning first.</li>
      </ul>
    `,
    },
    {
      id: 'indexes-and-plans',
      title: 'Indexes and execution plans',
      html: `
      <p><strong>Task:</strong> The page with a customer's newest orders is slow. The <code>orders</code> table now has millions of rows. This is the query:</p>
      <pre><code>SELECT id, status, total, created_at
FROM orders
WHERE customer_id = 42
ORDER BY created_at DESC
LIMIT 20;</code></pre>
      <p>A suitable index contains the filter column first and the sort column second:</p>
      <pre><code>CREATE INDEX orders_customer_created_idx
  ON orders (customer_id, created_at DESC);

EXPLAIN (ANALYZE, BUFFERS)
SELECT id, status, total, created_at
FROM orders
WHERE customer_id = 42
ORDER BY created_at DESC
LIMIT 20;</code></pre>
      <p>PostgreSQL can go to this customer's entries and read the first 20 in order. It does not need to sort. PostgreSQL does not create an index for a foreign key automatically, so <code>customer_id</code> had none before.</p>
      <p>In the plan, compare the estimated and actual number of rows. A large difference can mean old statistics. Look for steps that read many rows and throw most of them away. Note that <code>ANALYZE</code> really runs the statement, so be careful with updates and deletes. On a tiny table, a sequential scan is normal, even with a perfect index.</p>
      <p><strong>The common mistake:</strong> putting a function or cast around an indexed column. Suppose there is an index on <code>created_at</code>. The condition <code>created_at::date = '2026-03-05'</code> cannot use it for the search. A range can:</p>
      <pre><code>SELECT id
FROM orders
WHERE created_at &gt;= '2026-03-05 00:00+00'
  AND created_at &lt;  '2026-03-06 00:00+00';</code></pre>
      <p>This range also says which time zone defines the day. Finally, name the price: each index needs space and makes writes slower.</p>
    `,
    },
    {
      id: 'transactions',
      title: 'Transactions and isolation',
      html: `
      <pre><code>CREATE TABLE stock (
  product   text PRIMARY KEY,
  available integer NOT NULL CHECK (available &gt;= 0)
);

INSERT INTO stock VALUES ('lamp', 5);</code></pre>
      <p><strong>Task:</strong> Two customers buy a lamp at the same moment. Make sure that both sales are counted.</p>
      <pre><code>UPDATE stock
SET available = available - 1
WHERE product = 'lamp'
  AND available &gt;= 1
RETURNING available;</code></pre>
      <p>The second update waits for the first transaction to finish. At the default level, it then checks the condition again with the new value. If no row is returned, the product is sold out or does not exist. Create the order in the same transaction, so that both changes succeed or fail together.</p>
      <p><strong>The common mistake:</strong> reading 5 in the application, calculating 4, and saving 4. If two requests do this, both save 4 and one sale is lost. Putting <code>BEGIN</code> and <code>COMMIT</code> around it is not enough at the default level. If you must read first, use <code>SELECT ... FOR UPDATE</code>.</p>
      <table>
        <thead><tr><th>Level in PostgreSQL</th><th>What you see</th><th>What you must handle</th></tr></thead>
        <tbody>
          <tr><td>Read Committed (default)</td><td>Each statement sees data committed before it began</td><td>Two reads can give different results</td></tr>
          <tr><td>Repeatable Read</td><td>One snapshot for the whole transaction</td><td>Update conflicts cause an error. Rules across several rows can still break</td></tr>
          <tr><td>Serializable</td><td>A result as if transactions ran one after another</td><td>Serialization errors</td></tr>
        </tbody>
      </table>
      <p>At the two higher levels, your code must be ready to repeat the whole transaction after error code <code>40001</code>. Repeating only the last statement is not correct, because earlier reads may be outdated.</p>
    `,
    },
    {
      id: 'practice',
      title: 'Practice with small changes',
      html: `
      <p>Do not learn the queries by heart. Change the task and predict the result before you run it:</p>
      <ol>
        <li>Joins: show only customers without any order.</li>
        <li>Grouping: add a paid order without items for Amal. Which columns change?</li>
        <li>Windows: show the two newest orders per customer.</li>
        <li>NULL: add an employee without a manager. Does your answer still hold?</li>
        <li>Transactions: open two sessions, start the stock update in both and commit the first one.</li>
      </ol>
      <p>Check yourself with these results. The first query returns only Chen. In the second task, revenue changes and units stay the same. The third needs <code>WHERE rn &lt;= 2</code> and returns orders 12, 11 and 13. In the fourth, the new employee appears in the result, because nobody reports to them yet. In the last one, the second session waits and then returns 3 if you started with 5.</p>
      <p>Explain each answer aloud in two or three sentences. The guide to <a href="/guides/live-coding-interview-communication">communication in live coding</a> shows a method that works for SQL tasks too.</p>
    `,
    },
  ],
};

export default guide;
