import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'what-to-expect',
      title: 'What interviewers ask about the runtime',
      html: `
        <p>Questions about C# and .NET rarely test whether you know every keyword. They test whether you can predict what your code does: when memory is used, when a thread waits, when a query runs. This guide covers the topics that come up most often, each with code and the follow-up question behind it.</p>
        <p>For every topic, prepare three sentences: what it is, when it matters in practice, and what goes wrong when somebody ignores it. The third sentence is the one that shows experience.</p>
      `,
    },
    {
      id: 'clr-memory-management',
      title: 'Value types and reference types',
      html: `
        <p>A variable of a value type contains the data itself. A variable of a reference type contains a reference to an object. That decides what an assignment copies.</p>
        <pre><code>var first = new PointStruct { X = 1 };
var copy = first;
copy.X = 2;
Console.WriteLine(first.X);      // 1, the copy is independent

var original = new PointClass { X = 1 };
var sameObject = original;
sameObject.X = 2;
Console.WriteLine(original.X);   // 2, both variables refer to one object

struct PointStruct { public int X; }
class PointClass { public int X; }</code></pre>
        <p><strong>Do not say</strong> "structs live on the stack". A struct inside a class lives on the heap together with its object, and so do the elements of an array of structs. Say: "It is stored where the variable is stored."</p>
        <p><strong>When it matters:</strong> an array of a million small structs is one block of memory. An array of a million objects is a million separate allocations plus the references. On the other hand, large structs are copied at every call, unless you pass them with <code>in</code>.</p>
        <p><strong>Follow-up:</strong> "What is boxing?" When a value type is assigned to <code>object</code> or an interface, the runtime puts a copy into an object on the heap. In a loop this creates garbage that nobody sees in the code.</p>
      `,
    },
    {
      id: 'gc-generations',
      title: 'Garbage collection',
      html: `
        <p>The garbage collector frees objects that can no longer be reached. It works in generations, because most objects die young.</p>
        <table>
          <thead><tr><th>Area</th><th>What is there</th><th>Collected</th></tr></thead>
          <tbody>
            <tr><td>Generation 0</td><td>New small objects</td><td>Often, and quickly</td></tr>
            <tr><td>Generation 1</td><td>Survivors of one collection</td><td>Less often</td></tr>
            <tr><td>Generation 2</td><td>Long-lived objects, such as caches</td><td>Rarely, and with more work</td></tr>
            <tr><td>Large object heap</td><td>Objects of 85,000 bytes or more</td><td>Together with generation 2, normally without compacting</td></tr>
          </tbody>
        </table>
        <p>The expensive case is an object that survives just long enough to reach generation 2 and dies then. Large arrays that are created for every request are a common example. <code>ArrayPool</code> lets you borrow and return them:</p>
        <pre><code>static async Task CopyAsync(Stream source, Stream target)
{
    var buffer = ArrayPool&lt;byte&gt;.Shared.Rent(128 * 1024);
    try
    {
        int read;
        while ((read = await source.ReadAsync(buffer)) &gt; 0)
        {
            await target.WriteAsync(buffer.AsMemory(0, read));
        }
    }
    finally
    {
        ArrayPool&lt;byte&gt;.Shared.Return(buffer);
    }
}</code></pre>
        <p><strong>Follow-up:</strong> "Can a .NET application have a memory leak?" Yes. Objects stay alive as long as something refers to them. Typical causes are static collections that only grow, and event handlers that are never removed. The garbage collector does its job, the program just never lets go.</p>
      `,
    },
    {
      id: 'async-await',
      title: 'async and await',
      html: `
        <p><code>await</code> does not create a thread. While a database or a web server is working, no thread of yours waits. It goes back to the pool and serves other requests. That is why async lets a server handle more requests at once, but does not make a single request faster.</p>
        <p>Behind the scenes, the method has to remember where to continue. For years, the compiler generated a state machine for this. With .NET 11, the runtime can suspend and resume async methods itself. Your code stays the same.</p>
        <p>The question interviewers like most is this one: "What is wrong here?"</p>
        <pre><code>// Blocks a thread. Under load, all threads may end up waiting.
var customer = LoadCustomerAsync(id).Result;

// One after the other, although the calls do not depend on each other.
var prices = await LoadPricesAsync();
var stock = await LoadStockAsync();

// Both at the same time.
var pricesTask = LoadPricesAsync();
var stockTask = LoadStockAsync();
await Task.WhenAll(pricesTask, stockTask);
var (allPrices, allStock) = (await pricesTask, await stockTask);</code></pre>
        <p>Three rules that belong in your answer:</p>
        <ul>
          <li>Do not mix blocking and async code. Use await all the way up.</li>
          <li><code>async void</code> is only for event handlers. The caller cannot wait for it, and an exception can end the process.</li>
          <li>Pass a <code>CancellationToken</code> on, so that work stops when the user has left.</li>
        </ul>
        <p><strong>Follow-up:</strong> "Can you do the last example with one EF Core context?" No. A <code>DbContext</code> does not support parallel operations. Each task needs its own.</p>
      `,
    },
    {
      id: 'dependency-injection',
      title: 'Dependency injection and lifetimes',
      html: `
        <table>
          <thead><tr><th>Lifetime</th><th>One instance per</th><th>Example</th></tr></thead>
          <tbody>
            <tr><td>Singleton</td><td>Application</td><td>Cache, clock, configuration</td></tr>
            <tr><td>Scoped</td><td>Web request</td><td>Database context</td></tr>
            <tr><td>Transient</td><td>Every time it is requested</td><td>Small services without state</td></tr>
          </tbody>
        </table>
        <p>The classic mistake is the captive dependency: a singleton receives a scoped service in its constructor and keeps it forever. A database context would then be shared by all requests at the same time.</p>
        <pre><code>public sealed class CleanupService(IServiceScopeFactory scopes) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await using var scope = scopes.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService&lt;OrderContext&gt;();
            await context.Drafts
                .Where(draft =&gt; draft.ExpiresAt &lt; DateTimeOffset.UtcNow)
                .ExecuteDeleteAsync(stoppingToken);
        }
    }
}</code></pre>
        <p>The background service is a singleton, so it creates a scope for every run. <strong>Follow-up:</strong> "How would you notice the mistake?" In the development environment, the ASP.NET Core host checks scopes and throws an exception when a singleton asks for a scoped service.</p>
      `,
    },
    {
      id: 'span',
      title: 'Span: reading without copying',
      html: `
        <p>A <code>Span&lt;T&gt;</code> is a view of existing memory: an array, a part of a text or memory on the stack. Cutting a span creates no new object.</p>
        <pre><code>static int SumOfCsv(ReadOnlySpan&lt;char&gt; line)
{
    var sum = 0;
    foreach (var range in line.Split(','))
    {
        sum += int.Parse(line[range], CultureInfo.InvariantCulture);
    }

    return sum;
}</code></pre>
        <p>With <code>line.Split(',')</code> on a string, every field would be a new string. Here nothing is allocated.</p>
        <p><strong>The limit:</strong> a span may only live on the stack. You cannot store it in a field of a class, and you cannot use it across an <code>await</code>. For these cases there is <code>Memory&lt;T&gt;</code>.</p>
        <p>Add when you would <em>not</em> use it. For a form that is sent ten times a minute, readable code matters more. First measure, then optimize the place that the measurement points to.</p>
      `,
    },
    {
      id: 'ef-core',
      title: 'EF Core: know when a query runs',
      html: `
        <p>A LINQ query on a <code>DbSet</code> is only a description. It runs when you read the results, for example with <code>ToListAsync</code> or in a loop. Most performance questions build on that.</p>
        <pre><code>// N+1: one query for the orders, then one more per order.
var orders = await context.Orders.ToListAsync();
foreach (var order in orders)
{
    var lines = await context.OrderLines
        .Where(line =&gt; line.OrderId == order.Id)
        .ToListAsync();
}

// One query that loads only what the page shows.
var overview = await context.Orders
    .OrderByDescending(order =&gt; order.CreatedAt)
    .Take(50)
    .Select(order =&gt; new OrderRow(order.Id, order.Customer.Name, order.Lines.Count))
    .ToListAsync();</code></pre>
        <ul>
          <li><strong>Tracking:</strong> EF Core remembers loaded entities to find changes. For reading, <code>AsNoTracking()</code> saves this work. A projection like the one above is not tracked anyway.</li>
          <li><strong>Limits:</strong> a list without <code>Take</code> is fast in the test and slow after two years.</li>
          <li><strong>Concurrency:</strong> if two users change the same value, the last one wins, unless you use a concurrency token. Then <code>SaveChangesAsync</code> throws, and you decide what happens.</li>
        </ul>
        <p><strong>Follow-up:</strong> "How do you find such problems?" Log the generated SQL during development, look at the number of queries per request, and read the execution plan of the slow one. More about that is in the <a href="/guides/sql-interview-guide">SQL guide</a>.</p>
      `,
    },
    {
      id: 'practice',
      title: 'Check yourself',
      html: `
        <p>Answer these aloud, each in less than two minutes, and write a small program where you are unsure:</p>
        <ol>
          <li>A list contains structs. Why does <code>list[0].X = 5</code> not compile?</li>
          <li>Why can a server with async methods handle more waiting requests than one that blocks?</li>
          <li>A cache grows until the process is restarted. Which two questions do you ask first?</li>
          <li>A singleton needs the current user. How do you give it access without storing it?</li>
          <li>A page is slow only in production. What do you compare?</li>
        </ol>
        <p>If you can explain why something is so, you do not have to remember it. That is also the best answer when a question goes beyond what you know: start from what you are sure about and reason from there. More questions with answers are on the page about <a href="/questions/csharp-dotnet">C# and .NET</a>.</p>
      `,
    },
  ],
};

export default guide;
