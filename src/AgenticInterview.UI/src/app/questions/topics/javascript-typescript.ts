import type { QuestionTopic } from '../question.model';

const topic: QuestionTopic = {
  slug: 'javascript-typescript',
  title: 'JavaScript and TypeScript',
  description:
    'JavaScript and TypeScript interview questions with worked answers: closures, copies, the event loop, this, promises, unknown, discriminated unions and generics.',
  introduction: `<p>JavaScript questions often come as a short piece of code and the question "What does this print?". The interviewer is less interested in the output than in your reasoning. Read the code line by line, say what is stored where, and only then give the result. A wrong result with clear reasoning is easier to correct than a lucky guess.</p>
<p>TypeScript questions test a different skill. You should know what the compiler can prove, and where it only believes you. Types disappear when the code is compiled, so data from an API still needs a check at runtime. Since TypeScript 6, <code>strict</code> is on by default, and the examples below assume it.</p>
<p>To prepare, write small examples in the browser console or in Node.js. Predict the output first, then run them. For types, take a function that uses <code>any</code> and improve it step by step until wrong calls no longer compile. Practice explaining each step in one or two sentences, because that is what the interview asks for.</p>`,
  questions: [
    {
      id: 'closures-in-loops',
      question:
        'A loop from 0 to 2 starts a timer that logs the loop variable. Why does var print 3 three times while let prints 0, 1, 2?',
      level: 'Junior',
      lookingFor: 'Whether you understand that a closure keeps a variable, not a copy of its value.',
      answer: `<p>With <code>var</code>, all three callbacks share one variable. With <code>let</code>, each round of the loop gets its own variable.</p>
<pre><code>for (var i = 0; i &lt; 3; i++) {
  setTimeout(() =&gt; console.log(i)); // 3, 3, 3
}

for (let j = 0; j &lt; 3; j++) {
  setTimeout(() =&gt; console.log(j)); // 0, 1, 2
}</code></pre>
<p>The callback is a closure. It remembers the variable from the place where it was created, not the value at that moment. The timers run after the loop has finished. By then the shared <code>i</code> is 3, so every callback reads 3. In the second loop, JavaScript creates a new <code>j</code> for each round, and each callback keeps its own one.</p>
<p>Closures are useful for private state. For example, a function can create a counter variable and return another function that increases it. No other code can change the counter directly.</p>
<p>There is also a cost. A closure keeps its variables in memory for as long as the function can be reached. If I register an event handler that uses a large array and never remove the handler, the array cannot be freed. So I remove handlers that are no longer needed, and I use <code>const</code> and <code>let</code> instead of <code>var</code>.</p>`,
      followUps: [
        'How could you get 0, 1, 2 with var, without using let?',
        'Write a function once(fn) that runs fn only the first time.',
        'What does it mean that let has a temporal dead zone?',
      ],
    },
    {
      id: 'shallow-and-deep-copy',
      question:
        'You copy an object with the spread operator and change a nested field. Why does the original change too?',
      level: 'Junior',
      lookingFor: 'Whether you know how object references work and can choose the right kind of copy.',
      answer: `<p>The spread operator makes a shallow copy. It creates a new outer object, but nested objects are copied as references. Both objects then point to the same nested object.</p>
<pre><code>const original = { name: 'Ada', address: { city: 'London' } };

const shallow = { ...original };
shallow.name = 'Grace';
shallow.address.city = 'Paris';

console.log(original.name);         // 'Ada'
console.log(original.address.city); // 'Paris'</code></pre>
<p>To change one nested field safely, I copy each level on the path:</p>
<pre><code>const moved = {
  ...original,
  address: { ...original.address, city: 'Rome' },
};</code></pre>
<p>This is the usual pattern for UI state. Parts that did not change keep the same reference, so a framework can see quickly what is new.</p>
<p>If I need a fully independent copy, I use <code>structuredClone(original)</code>. It handles nested objects, dates, maps and circular references. It throws an error for functions, and an instance of my own class loses its methods because the prototype is not kept. The older trick with <code>JSON.parse(JSON.stringify(x))</code> has more problems: dates become strings and <code>undefined</code> fields disappear.</p>
<p>I would not make a deep copy by default. For large data it costs time and memory, and it hides the question of who is allowed to change the object.</p>`,
      followUps: [
        'What does Object.freeze protect, and what does it not protect?',
        'How is the readonly modifier in TypeScript different from Object.freeze?',
        'How would you compare two objects by their content?',
      ],
    },
    {
      id: 'event-loop-order',
      question:
        'In which order does this code print when it mixes normal code, a promise, an async function and a timer?',
      level: 'Mid',
      lookingFor: 'Whether you have a correct model of the call stack, microtasks and tasks.',
      answer: `<p>My example is this code, and it prints A, D, F, C, E, B:</p>
<pre><code>console.log('A');
setTimeout(() =&gt; console.log('B'), 0);
Promise.resolve().then(() =&gt; console.log('C'));

(async () =&gt; {
  console.log('D');
  await null;
  console.log('E');
})();

console.log('F');</code></pre>
<p>First, all the normal code runs until the call stack is empty. That prints A, D and F. The async function starts immediately and runs like normal code until its first <code>await</code>.</p>
<p>Next, JavaScript empties the microtask queue. Promise callbacks and the code after an <code>await</code> go there, in the order they were added. That prints C and E. Only then does the event loop take the next task, which is the timer. So a delay of 0 does not mean "now". It means "not before the current work and all microtasks are done".</p>
<p>This has a practical effect. In the browser, rendering and clicks also wait for the current task and its microtasks. A calculation of 500 milliseconds freezes the page, even inside an <code>async</code> function, because <code>async</code> does not move work to another thread. I would split the work into smaller tasks or move it to a web worker. A chain of microtasks that never ends would also block the page.</p>`,
      followUps: [
        'What changes in the output if the async function awaits a fetch call?',
        'How would you process 100,000 items without freezing the page?',
        'What is the difference between queueMicrotask and setTimeout with 0?',
      ],
    },
    {
      id: 'lost-this',
      question:
        'A class method works when you call it directly, but fails when you pass it as an event handler. What is wrong?',
      level: 'Mid',
      lookingFor: 'Whether you know that the call decides the value of this, and can choose a clean fix.',
      answer: `<p>The method has lost its <code>this</code>. For a normal function, <code>this</code> is decided by how the function is called, not by where it was written. When I pass <code>counter.increment</code>, I pass only the function, without the object.</p>
<pre><code>class Counter {
  count = 0;
  increment() {
    this.count++;
  }
}

const counter = new Counter();

button.addEventListener('click', counter.increment);         // wrong
button.addEventListener('click', () =&gt; counter.increment()); // correct</code></pre>
<p>In the wrong line, the browser calls the function with the button as <code>this</code>. There is no error, but the code writes a <code>count</code> property on the button, and the counter stays at 0. In a plain call such as <code>const f = counter.increment; f()</code>, <code>this</code> is <code>undefined</code> and the code throws.</p>
<p>The arrow function fixes it because the method is called on <code>counter</code> again. Another option is a class field: <code>increment = () =&gt; { this.count++; }</code>. An arrow function has no own <code>this</code> and uses the one from the constructor. The price is one function per instance instead of one shared method on the prototype, and a subclass cannot call it with <code>super</code>.</p>
<p>If I must remove the listener later, I keep the function in a variable. <code>removeEventListener</code> needs the same function object, so a new arrow function does not work.</p>`,
      followUps: [
        'What do call, apply and bind do?',
        'Can you change the this value of an arrow function with bind?',
        'How can TypeScript report this mistake at compile time?',
      ],
    },
    {
      id: 'promise-concurrency',
      question:
        'You need to load details for 500 items. What is wrong with await in a loop, and what is wrong with one big Promise.all?',
      level: 'Mid',
      lookingFor: 'Whether you can control how many async operations run at once and what happens when one fails.',
      answer: `<p>With <code>await</code> in a loop, each request waits for the one before it. At 100 milliseconds each, 500 requests take about 50 seconds. One <code>Promise.all</code> over all items starts 500 requests at once. That can overload the server or hit a rate limit. I would run a small number in parallel:</p>
<pre><code>async function mapLimit&lt;T, R&gt;(
  items: readonly T[],
  limit: number,
  fn: (item: T) =&gt; Promise&lt;R&gt;,
): Promise&lt;R[]&gt; {
  const results = new Array&lt;R&gt;(items.length);
  let next = 0;

  const worker = async () =&gt; {
    while (next &lt; items.length) {
      const index = next++;
      results[index] = await fn(items[index]);
    }
  };

  await Promise.all(Array.from({ length: limit }, worker));
  return results;
}</code></pre>
<p>Each worker takes the next item when it is free. <code>next++</code> is safe because JavaScript does not interrupt a function between two <code>await</code> points. The results keep the original order.</p>
<p>Failure needs a decision. <code>Promise.all</code> rejects on the first error, but it does not stop work that is already running. Here the other workers would even take new items. If one error makes the result useless, I pass an <code>AbortSignal</code> to stop the rest. If partial results are fine, I catch errors inside <code>fn</code> and return a success or error object.</p>
<p>First, though, I would ask whether the API can return many items in one request. That is usually better than 500 calls.</p>`,
      followUps: [
        'When would you use Promise.allSettled or Promise.any?',
        'How would you add a timeout to each request?',
        'How would you add retries without sending all of them at the same moment?',
      ],
    },
    {
      id: 'unknown-at-the-boundary',
      question:
        'An API response is typed with "as User", and the application still crashes in production. How is that possible, and what do you change?',
      level: 'Mid',
      lookingFor: 'Whether you know that types are gone at runtime and can validate data at the edge of the program.',
      answer: `<p><code>as User</code> does not check anything. It tells the compiler to believe me. Types are removed when the code is compiled, so if the server sends a different shape, the program continues with wrong data and fails later, often far from the cause.</p>
<p>I would treat the response as <code>unknown</code> and check it once, where it enters the program:</p>
<pre><code>interface User {
  id: number;
  email: string;
}

function isUser(value: unknown): value is User {
  return (
    typeof value === 'object' &amp;&amp; value !== null &amp;&amp;
    'id' in value &amp;&amp; typeof value.id === 'number' &amp;&amp;
    'email' in value &amp;&amp; typeof value.email === 'string'
  );
}

async function loadUser(id: number): Promise&lt;User&gt; {
  const response = await fetch(\`/api/users/\${id}\`);
  if (!response.ok) throw new Error(\`HTTP \${response.status}\`);

  const body: unknown = await response.json();
  if (!isUser(body)) throw new Error('Unexpected user response');
  return body;
}</code></pre>
<p><code>unknown</code> accepts every value, like <code>any</code>, but I cannot use it before I narrow it. <code>any</code> turns the checks off, and this spreads to every variable that receives the value.</p>
<p>A type guard has a weakness: the compiler does not verify that my checks match the interface. If I add a field and forget the check, nothing warns me. For larger models I would use a schema library and derive the type from the schema, or generate a client from the OpenAPI description.</p>`,
      followUps: [
        'When is a type assertion acceptable?',
        'What does the satisfies operator do that as does not?',
        'Should the application reject a response that has additional fields?',
      ],
    },
    {
      id: 'impossible-states',
      question:
        'A component has the fields isLoading, error and data. What is the problem with this model, and how would you type it better?',
      level: 'Senior',
      lookingFor:
        'Whether you can design types that rule out invalid states and keep code correct when new cases are added.',
      answer: `<p>The three fields allow combinations that make no sense, such as loading with an error and old data. Every reader must guess which field wins. I would describe each valid state once, with a discriminated union:</p>
<pre><code>type RequestState&lt;T&gt; =
  | { status: 'idle' }
  | { status: 'loading' }
  | { status: 'success'; data: T }
  | { status: 'error'; message: string };

function assertNever(value: never): never {
  throw new Error(\`Unexpected state: \${JSON.stringify(value)}\`);
}

function describe(state: RequestState&lt;string[]&gt;): string {
  switch (state.status) {
    case 'idle': return 'Enter a search term';
    case 'loading': return 'Searching...';
    case 'success': return \`\${state.data.length} results\`;
    case 'error': return state.message;
    default: return assertNever(state);
  }
}</code></pre>
<p>After the check on <code>status</code>, TypeScript knows which fields exist. I cannot read <code>data</code> in the loading state by mistake. If someone adds a new status, <code>assertNever(state)</code> no longer compiles, so the compiler shows every place that needs a decision.</p>
<p>The model must follow the real requirement. If the page should show old results while it reloads, that is a valid state too, and I would add <code>previous?: T</code> to the loading case.</p>
<p>For a simple switch with two values, a boolean is still better. The union becomes useful when some fields only make sense together. Data from outside must still be validated, because the union only protects code that the compiler sees.</p>`,
      followUps: [
        'How would you prevent a move from idle directly to success?',
        'What happens to the narrowing if you destructure status before the switch?',
        'How would you introduce this type into a large existing code base?',
      ],
    },
    {
      id: 'typed-event-emitter',
      question: 'Write an event emitter in TypeScript where a wrong event name or a wrong payload does not compile.',
      level: 'Senior',
      lookingFor: 'Whether you can use generics, keyof and indexed access types to connect two parameters.',
      answer: `<p>I would describe all events in one type that maps each name to its payload. The class then uses this type for both <code>on</code> and <code>emit</code>:</p>
<pre><code>class Emitter&lt;Events extends object&gt; {
  private readonly handlers: {
    [K in keyof Events]?: Set&lt;(payload: Events[K]) =&gt; void&gt;;
  } = {};

  on&lt;K extends keyof Events&gt;(name: K, handler: (payload: Events[K]) =&gt; void) {
    const set = (this.handlers[name] ??= new Set());
    set.add(handler);
    return () =&gt; {
      set.delete(handler);
    };
  }

  emit&lt;K extends keyof Events&gt;(name: K, payload: Events[K]) {
    this.handlers[name]?.forEach((handler) =&gt; handler(payload));
  }
}

interface AppEvents {
  login: { userId: string };
  itemAdded: number;
}

const events = new Emitter&lt;AppEvents&gt;();
const stop = events.on('login', (e) =&gt; console.log(e.userId));
events.emit('login', { userId: 'u1' });
// events.emit('login', 42);  does not compile
stop();</code></pre>
<p>The important part is <code>K</code>. TypeScript infers it from the first argument, and <code>Events[K]</code> then gives the matching payload type for the second one. If I wrote <code>keyof Events</code> twice without <code>K</code>, the name and the payload would not be connected.</p>
<p><code>on</code> returns a function that removes the handler, so the caller does not need to keep the handler.</p>
<p>Two behaviors need a decision. If one handler throws, the remaining handlers do not run. Also, an emitter hides who reacts to an event. For a direct relation between two modules, a normal function call is easier to follow.</p>`,
      followUps: [
        'How would you support events that have no payload?',
        'What should happen when a handler throws an error?',
        'What changes if handlers may be async?',
      ],
    },
  ],
  mistakes: [
    'Giving the output of a code example without explaining the steps, so the interviewer cannot see where the reasoning went wrong.',
    'Saying that async code runs in parallel on several threads. JavaScript code in one page or process normally runs on one thread.',
    'Using any or a type assertion to silence an error without saying what the compiler was warning about.',
    'Forgetting that a rejected promise needs handling, especially when a promise is started and not awaited.',
    'Writing very clever types for a small problem. Simple types that the team can read are usually the better answer.',
  ],
};

export default topic;
