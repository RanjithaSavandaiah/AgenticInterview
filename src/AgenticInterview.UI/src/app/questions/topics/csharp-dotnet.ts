import type { QuestionTopic } from '../question.model';

const topic: QuestionTopic = {
  slug: 'csharp-dotnet',
  title: 'C# and .NET',
  description:
    'C# and .NET interview questions with worked answers: value and reference types, LINQ, async, dependency injection, EF Core, unions, concurrency and memory problems.',
  introduction: `<p>A C# interview usually starts with the language and then moves to the runtime and to real services. Early questions check whether you know what a line of code does: what is copied, when a query runs, which thread continues. Later questions describe a problem, such as a slow endpoint or growing memory, and ask how you would find the cause.</p>
<p>Definitions alone are rarely enough. If you say that a service is <code>scoped</code>, be ready to explain what breaks when a singleton holds it. If you say that <code>async</code> improves scalability, explain which resource it saves.</p>
<p>To prepare, take a small ASP.NET Core project and explain every line of its startup code aloud. Read the SQL that EF Core generates. Then change one thing, for example a service lifetime, and predict the result before you run it. The answers below use C# 15 and .NET 11. Most of the ideas also apply to older versions, and it is fine to say which version you know best.</p>`,
  questions: [
    {
      id: 'struct-and-class-parameters',
      question:
        'You pass a struct and a class instance to two methods, and each method changes a field. What does the caller see, and why?',
      level: 'Junior',
      lookingFor:
        'Whether you understand what is copied during a call, instead of only repeating that structs live on the stack.',
      answer: `<p>The caller sees the change to the class instance, but not the change to the struct. C# passes arguments by value by default. For a struct, the value is the data itself, so the method works on a copy. For a class, the value is a reference, so both variables point to the same object.</p>
<pre><code>var counter = new CounterStruct();
var box = new CounterClass();

IncrementStruct(counter);
IncrementClass(box);

Console.WriteLine(counter.Value); // 0
Console.WriteLine(box.Value);     // 1

static void IncrementStruct(CounterStruct c) =&gt; c.Value++;
static void IncrementClass(CounterClass c) =&gt; c.Value++;

struct CounterStruct { public int Value; }
class CounterClass { public int Value; }</code></pre>
<p>The reference is copied too. If the method assigns a new object to its class parameter, the caller still has the old object. To replace the caller's variable, the parameter must be <code>ref</code>.</p>
<p>I would use a struct for small values that do not change, such as a coordinate or an amount of money, and mark it <code>readonly</code>. Mutable structs cause bugs because it is easy to change a copy by accident. Large structs also cost time, because every copy moves all the fields.</p>
<p>I would not explain this with "structs live on the stack". A struct that is a field of a class is stored inside that object on the heap.</p>`,
      followUps: [
        'What does the in modifier change for a large struct parameter?',
        'What happens in memory when you assign a struct to a variable of type object?',
        'How does equality differ between a class, a struct and a record?',
      ],
    },
    {
      id: 'linq-deferred-execution',
      question:
        'A LINQ query is stored in a variable, and then the source list changes. Which items does the query return?',
      level: 'Junior',
      lookingFor: 'Whether you know when a LINQ query really runs and can avoid running the same work twice.',
      answer: `<p>It returns items from the list as it is when I read the query, not as it was when I wrote it. Methods such as <code>Where</code> and <code>Select</code> only describe the work. The work starts when something enumerates the result, for example <code>foreach</code>, <code>Count()</code> or <code>ToList()</code>.</p>
<pre><code>var numbers = new List&lt;int&gt; { 1, 2, 3 };
var large = numbers.Where(n =&gt; n &gt; 1);

numbers.Add(4);

Console.WriteLine(large.Count()); // 3: the items 2, 3 and 4</code></pre>
<p>This is called deferred execution. It is useful because I can build a query in steps, and <code>Take(10)</code> can stop early without reading the whole source.</p>
<p>The cost is that every enumeration runs the query again. If a method receives an <code>IEnumerable&lt;T&gt;</code>, calls <code>Any()</code> and then loops over it, the source may be read twice. With a database query behind it, that can mean two round trips, and the two results may not match.</p>
<p>When I need the result more than once, I call <code>ToList()</code> one time and use the list. I do not add <code>ToList()</code> after every step, because each call allocates a new list and loads all items into memory.</p>`,
      followUps: [
        'How is IQueryable different from IEnumerable when you add a Where call?',
        'When does an exception inside a Select lambda appear?',
        'Which return type would you choose for a repository method, and why?',
      ],
    },
    {
      id: 'await-and-threads',
      question:
        'What happens to the current thread when code reaches an await, and why can calling .Result cause trouble?',
      level: 'Mid',
      lookingFor:
        'Whether you can connect async and await to thread usage in a server, including the risk of blocking.',
      answer: `<p>If the awaited task is not finished, the method returns to its caller and the thread is free to do other work. The rest of the method runs later, when the task completes. If the task is already finished, the method simply continues on the same thread.</p>
<p>This matters most for input and output. While a web API waits for the database, there is nothing to compute. With <code>await</code>, the thread can serve another request during that time. One request does not become faster, but the server can handle more of them with the same threads.</p>
<pre><code>// Holds a thread while the database works
var blocked = LoadOrderAsync(id).Result;

// Gives the thread back while the database works
var order = await LoadOrderAsync(id);</code></pre>
<p><code>.Result</code> and <code>.Wait()</code> block the thread. In ASP.NET Core this can lead to thread pool starvation: all threads wait, and few are left to run the code that would finish the tasks. In a desktop app it can cause a deadlock, because the continuation needs the UI thread that is blocked.</p>
<p>So I keep the whole call chain async. For long CPU work, <code>await</code> alone does not help. That work still needs a thread, so I would move it to a background worker or limit it.</p>`,
      followUps: [
        'Why is async void dangerous outside event handlers?',
        'What does ConfigureAwait(false) do, and where is it still useful?',
        'How would you notice thread pool starvation in production?',
      ],
    },
    {
      id: 'captive-dependency',
      question:
        'A background service is a singleton and needs a DbContext that is registered as scoped. What is the problem, and how do you solve it?',
      level: 'Mid',
      lookingFor:
        'Whether you understand service lifetimes well enough to see the bug that a wrong combination creates.',
      answer: `<p>The singleton would keep the scoped object for the whole life of the application. This is called a captive dependency. For a <code>DbContext</code> it is serious: the context is not thread safe, its change tracker keeps growing, and it returns old copies of entities it already tracks.</p>
<p>The solution is to inject <code>IServiceScopeFactory</code> and create one scope for each unit of work:</p>
<pre><code>public sealed class SessionCleanup(IServiceScopeFactory scopes) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(10));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService&lt;AppDbContext&gt;();

            await db.Sessions
                .Where(s =&gt; s.ExpiresAt &lt; DateTimeOffset.UtcNow)
                .ExecuteDeleteAsync(stoppingToken);
        }
    }
}</code></pre>
<p>Each run gets a fresh context, and the context is disposed at the end of the loop body. In the Development environment, the default host validates scopes and throws an exception when a singleton asks for a scoped service. That check is off in Production by default, so I would not depend on finding the problem there.</p>
<p>If only the database context is needed, <code>IDbContextFactory</code> is a simpler choice. The scope is better when several scoped services must share the same context.</p>`,
      followUps: [
        'What happens when a singleton depends on a transient service?',
        'Who disposes a service that the container created, and when?',
        'What happens to this loop if one database call throws an exception?',
      ],
    },
    {
      id: 'ef-core-read-query',
      question:
        'An endpoint lists 50 orders with the customer name and the order total. It is slow and sends more than 100 SQL queries. How do you fix it?',
      level: 'Mid',
      lookingFor: 'Whether you can recognize an N+1 problem and shape an EF Core query around the data the page needs.',
      answer: `<p>This looks like an N+1 problem. The code loads the orders with one query, and then loads the customer and the lines separately for each order, usually through lazy loading or a query inside a loop. I would confirm it in the EF Core command log first.</p>
<p>For a read-only list, I would project directly to the data the page needs:</p>
<pre><code>var rows = await db.Orders
    .Where(o =&gt; o.Status == OrderStatus.Open)
    .OrderByDescending(o =&gt; o.CreatedAt)
    .Take(50)
    .Select(o =&gt; new OrderRow(
        o.Id,
        o.Customer.Name,
        o.Lines.Sum(l =&gt; l.Quantity * l.UnitPrice)))
    .ToListAsync(cancellationToken);</code></pre>
<p>EF Core turns this into one SQL statement. The database calculates the total, only the needed columns travel over the network, and no entities are tracked.</p>
<p><code>Include</code> would also remove the extra queries, but it loads full entities. If I include several collections, the join repeats rows and the result can become very large. <code>AsSplitQuery()</code> avoids that by sending one query per collection, at the cost of more round trips.</p>
<p>I would use <code>Include</code> with tracking when I want to change the order and save it. After the fix, I would check the query plan, because one query can still be slow without a suitable index.</p>`,
      followUps: [
        'What does AsNoTracking change, and does it matter for this projection?',
        'How would you write a test that fails if the N+1 problem returns?',
        'The user opens page 2,000 of the list. What happens to the query, and what would you change?',
      ],
    },
    {
      id: 'expected-failures-unions',
      question:
        'A method reserves stock. It can succeed, find the product sold out, or find too few items. How do you design its return type?',
      level: 'Mid',
      lookingFor:
        'Whether you separate expected results from real errors and can use the type system to make callers handle each case.',
      answer: `<p>I would return a type that lists the three results. "Sold out" is a normal business result, not a broken system, so I would not throw an exception for it. An exception is not visible in the method signature, so callers can forget it.</p>
<p>C# 15 has union types for this:</p>
<pre><code>public record Reserved(Guid ReservationId);
public record NotEnough(int Available);
public record SoldOut;

public union ReserveResult(Reserved, NotEnough, SoldOut);

static string Describe(ReserveResult result) =&gt; result switch
{
    Reserved r =&gt; $"Reserved: {r.ReservationId}",
    NotEnough n =&gt; $"Only {n.Available} left",
    SoldOut =&gt; "Sold out",
};</code></pre>
<p>The switch needs no default case, because the compiler knows all the possible types. If someone adds a fourth case later, the compiler warns about each switch that does not handle it. I would treat that warning as an error in the build.</p>
<p>I would still use exceptions for things the caller cannot reasonably handle, such as a lost database connection. In a project with an older C# version, an abstract record with derived records gives a similar design, but the compiler does not check that all cases are covered.</p>
<p>The cost is more types. For a simple lookup that can only find or not find something, a nullable return value is enough.</p>`,
      followUps: [
        'How would you map these results to HTTP status codes?',
        'Why is it risky to add a default case to this switch?',
        'When would you prefer the TryGetValue pattern?',
      ],
    },
    {
      id: 'bounded-concurrency',
      question:
        'You must fetch prices for 10,000 products from an external API as fast as is reasonable. How do you write this in .NET?',
      level: 'Senior',
      lookingFor:
        'Whether you control concurrency, cancellation and partial failure instead of starting all the work at once.',
      answer: `<p>I would run the calls in parallel with a fixed limit. A simple loop is slow because it waits for each call. <code>Task.WhenAll</code> over all 10,000 items starts everything at once, which can overload the API and use up connections. <code>Parallel.ForEachAsync</code> gives me the limit:</p>
<pre><code>var failures = new ConcurrentBag&lt;(int Id, string Reason)&gt;();
var options = new ParallelOptions
{
    MaxDegreeOfParallelism = 8,
    CancellationToken = cancellationToken,
};

await Parallel.ForEachAsync(productIds, options, async (id, token) =&gt;
{
    try
    {
        var price = await prices.GetAsync(id, token);
        await store.SaveAsync(id, price, token);
    }
    catch (Exception ex) when (!token.IsCancellationRequested)
    {
        failures.Add((id, ex.Message));
    }
});</code></pre>
<p>The <code>catch</code> is important. Without it, the first exception stops the loop from starting new items. The filter lets a real cancellation pass through, while an HTTP timeout is still recorded as a failure.</p>
<p>The number 8 is only a start. I would check the documented rate limit and measure. A concurrency limit is not a rate limit: eight fast calls can still be hundreds per second. For that I would add a rate limiter, and retry with growing delays on status 429.</p>
<p><code>store</code> must be safe for parallel use, so each save needs its own <code>DbContext</code>. If the job must survive a restart, I would put the items in a durable queue.</p>`,
      followUps: [
        'The process stops after 6,000 items. How do you continue without repeating all the work?',
        'When would you use a Channel instead of Parallel.ForEachAsync?',
        'How do you stop retries from making an API outage worse?',
      ],
    },
    {
      id: 'growing-memory',
      question:
        'The memory of an ASP.NET Core service grows for two days until the container is restarted. How do you find the cause?',
      level: 'Senior',
      lookingFor: 'Whether you follow evidence from metrics to a memory dump and know how managed objects stay alive.',
      answer: `<p>First I would find out which memory grows. If the managed heap grows after full garbage collections, something keeps references to objects. If the heap is stable but the process grows, I would look at native memory, for example a library that allocates outside the heap, or handles that are never released.</p>
<p>For the managed case, I would compare two points in time:</p>
<ol>
<li>Watch the heap size and the generation 2 size with <code>dotnet-counters</code> or the existing metrics.</li>
<li>Take one dump early and one later with <code>dotnet-gcdump</code>.</li>
<li>Compare them and find the types whose count keeps rising.</li>
<li>Follow the path to the root, which shows who holds these objects.</li>
</ol>
<p>Typical causes are a static dictionary used as a cache without a limit, an event handler that is never removed from a long-lived object, timers that are never disposed, and a singleton that holds scoped services. The garbage collector works correctly in all of these cases. The objects are still reachable, so it must keep them.</p>
<p>The fix depends on the cause, for example a <code>MemoryCache</code> with a size limit. Then I would run a load test and check that the heap becomes flat.</p>
<p>Growth is not always a leak. The runtime may use available memory because collecting less often is cheaper, so I would also check the container limit. A dump can contain personal data and pauses the process, so I would plan who may take it and when.</p>`,
      followUps: [
        'What is the large object heap, and how can it affect memory use?',
        'Why does an event subscription keep an object alive, and in which direction?',
        'If garbage collection frees memory, why do we still need IDisposable?',
      ],
    },
  ],
  mistakes: [
    'Saying that async makes code faster or always creates a new thread. It frees a thread while the code waits for input or output.',
    'Naming the three service lifetimes without explaining what goes wrong when they are combined badly.',
    'Adding ToList or Include everywhere to be safe, without looking at the SQL that EF Core sends.',
    'Catching Exception, writing a log line and continuing, without saying what state the operation is in after that.',
    'Suggesting GC.Collect as the solution for growing memory before finding out what keeps the objects alive.',
    'Claiming experience with the newest C# features and then not being able to explain which problem they solve.',
  ],
};

export default topic;
