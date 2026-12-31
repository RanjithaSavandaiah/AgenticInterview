import type { QuestionTopic } from '../question.model';

const topic: QuestionTopic = {
  slug: 'angular-frontend',
  title: 'Angular and frontend',
  description:
    'Angular interview questions with worked answers: signals, component communication, change detection, RxJS, data loading, accessible dialogs, performance and frontend security.',
  introduction: `<p>Angular has changed a lot in recent versions. Signals are the normal way to hold state, components are standalone, and in Angular 22 <code>OnPush</code> is the default change detection strategy. Many companies still maintain older code with NgModules, Zone.js and decorators. A good interview answer shows that you know the current approach and can also read the older one.</p>
<p>Interviewers often begin with a small component and ask what happens when a value changes. After that, they move to data loading, forms, performance and security. For senior roles, expect open questions such as a slow page, where the way you investigate matters more than the final answer.</p>
<p>To prepare, build one small feature with a list, a filter and an edit form. Then explain where each piece of state lives and why. Use the browser developer tools while you do it. Also practice general frontend topics such as keyboard access, focus and HTTP caching, because a frontend role is more than one framework.</p>`,
  questions: [
    {
      id: 'signal-computed-effect',
      question: 'What is the difference between signal, computed and effect, and when would you use each one?',
      level: 'Junior',
      lookingFor: 'Whether you can separate state, derived state and side effects in a component.',
      answer: `<p>A <code>signal</code> holds a value that I can change. A <code>computed</code> derives a value from other signals and is read-only. An <code>effect</code> runs code when the signals it reads change.</p>
<pre><code>export class Cart {
  readonly items = signal&lt;CartItem[]&gt;([]);

  readonly total = computed(() =&gt;
    this.items().reduce((sum, item) =&gt; sum + item.price * item.quantity, 0),
  );

  constructor() {
    effect(() =&gt; {
      localStorage.setItem('cart', JSON.stringify(this.items()));
    });
  }
}</code></pre>
<p>The items are the real state. The total can always be calculated from them, so it is a <code>computed</code>. Angular runs the calculation when someone reads the total, and keeps the result until <code>items</code> changes. Writing to <code>localStorage</code> is outside Angular's reactive system, so it belongs in an <code>effect</code>.</p>
<p>A common mistake is an effect that copies one signal into another. It works, but the values can be different for a short time, and the flow is harder to follow. If a value can be calculated, I use <code>computed</code>. If it must also be editable, for example a selected option that resets when the list changes, I use <code>linkedSignal</code>.</p>
<p>So I reach for <code>effect</code> last, mostly for storage, logging, or a library that draws outside Angular.</p>`,
      followUps: [
        'How does Angular know which signals a computed depends on?',
        'What happens if a computed reads a signal only inside an if branch?',
        'When would you still choose an Observable instead of a signal?',
      ],
    },
    {
      id: 'component-communication',
      question:
        'How can a parent and a child component exchange data, and what do you do when the components are far apart?',
      level: 'Junior',
      lookingFor: 'Whether you choose a simple data flow and know when a shared service is justified.',
      answer: `<p>The parent passes data down with an <code>input</code>, and the child reports events up with an <code>output</code>. If both sides need to change the same value, I use <code>model</code>, which supports two-way binding.</p>
<pre><code>@Component({
  selector: 'app-rating',
  template: \`
    @for (star of stars; track star) {
      &lt;button type="button" [disabled]="locked()" (click)="value.set(star)"&gt;
        {{ star }}
      &lt;/button&gt;
    }
  \`,
})
export class Rating {
  readonly value = model.required&lt;number&gt;();
  readonly locked = input(false);
  protected readonly stars = [1, 2, 3, 4, 5];
}</code></pre>
<p>The parent writes <code>&lt;app-rating [(value)]="score" /&gt;</code>. The child does not know who uses it, so I can reuse it and test it alone.</p>
<p>For components that are far apart, passing the value through many layers makes every layer depend on data it does not use. Then I put the state in a service with a private writable signal, a public read-only signal, and methods that change it. All components inject the service.</p>
<p>The limit is scope. A service with <code>providedIn: 'root'</code> lives as long as the application, so old data can appear when the user returns to a page. For state that belongs to one page, I provide the service in that page component. Filters that users want to share belong in the URL.</p>`,
      followUps: [
        'What is the difference between input() and input.required()?',
        'When would you use content projection instead of an input?',
        'How would you test the Rating component?',
      ],
    },
    {
      id: 'onpush-and-mutation',
      question:
        'A child component shows a list of tags. The parent calls push on the array, but the child does not update. Why?',
      level: 'Mid',
      lookingFor: 'Whether you understand what tells Angular to check a component, and why immutable updates matter.',
      answer: `<p>The array is still the same object, so Angular sees no change. A component with <code>OnPush</code>, the default in Angular 22, is checked when it gets a new input value, when an event from its own template fires, when a signal read in its template changes, or when code calls <code>markForCheck()</code>. Changing the inside of an array triggers none of these for the child.</p>
<pre><code>readonly tags = signal&lt;string[]&gt;([]);

addWrong(tag: string) {
  this.tags().push(tag); // same array, no notification
}

addRight(tag: string) {
  this.tags.update((tags) =&gt; [...tags, tag]); // new array
}</code></pre>
<p>By default, a signal compares the old and the new value with <code>Object.is</code>. A new array has a new reference, so everything that reads the signal is notified, including any <code>computed</code>.</p>
<p>The bug is confusing because the wrong version sometimes seems to work. If a click in the parent calls <code>addWrong</code>, the parent is checked because of the click, and its own template may show the new tag. The child still shows the old list.</p>
<p>Copying has a cost, but for normal lists it is small compared with updating the page. In old code, someone may set the strategy to <code>Eager</code> to hide the problem. That checks the component far more often and does not repair <code>computed</code> values, so I would fix the update.</p>`,
      followUps: [
        'How does an application without Zone.js know when to run change detection?',
        'How would you update one field of one object in a large array?',
        'What does the async pipe do for an OnPush component?',
      ],
    },
    {
      id: 'choose-flattening-operator',
      question:
        'You have a search box and a Save button. Both send HTTP requests through RxJS. Which mapping operator do you use for each?',
      level: 'Mid',
      lookingFor: 'Whether you choose operators by thinking about overlapping requests, not by habit.',
      answer: `<p>I would use <code>switchMap</code> for the search and <code>exhaustMap</code> for the Save button. The question behind the choice is: what should happen when a new event arrives while the last request is still running?</p>
<ul>
<li><code>switchMap</code> cancels the old request. Only the newest search matters.</li>
<li><code>exhaustMap</code> ignores new events. A double click must not save twice.</li>
<li><code>concatMap</code> waits and keeps the order, for example for a series of autosaves.</li>
<li><code>mergeMap</code> runs everything in parallel, for example for independent file uploads.</li>
</ul>
<pre><code>readonly results = toSignal(
  toObservable(this.term).pipe(
    debounceTime(250),
    distinctUntilChanged(),
    switchMap((term) =&gt;
      this.api.search(term).pipe(catchError(() =&gt; of&lt;Product[]&gt;([]))),
    ),
  ),
  { initialValue: [] },
);</code></pre>
<p>The <code>catchError</code> is inside <code>switchMap</code> on purpose. If it were outside, the first error would end the whole stream and the search box would stop working. In a real page I would also show an error message instead of an empty list.</p>
<p><code>switchMap</code> is risky for writes. It cancels the request in the browser, but the server may already have processed it. Also, <code>exhaustMap</code> only protects one browser tab. The server still needs its own protection against duplicate saves.</p>`,
      followUps: [
        'How would you show a loading state in this stream?',
        'What problem can appear if you use mergeMap for the search?',
        'How can the server detect that two save requests are the same?',
      ],
    },
    {
      id: 'http-resource-or-client',
      question: 'When would you load data with httpResource, and when would you call HttpClient directly?',
      level: 'Mid',
      lookingFor: 'Whether you see the difference between data that follows state and a command that a user starts.',
      answer: `<p>I use <code>httpResource</code> for data that a page reads and that depends on signals. I use <code>HttpClient</code> for commands, such as creating or deleting something.</p>
<pre><code>export class OrderPage {
  readonly orderId = input.required&lt;string&gt;();

  protected readonly order = httpResource&lt;Order&gt;(
    () =&gt; \`/api/orders/\${this.orderId()}\`,
  );
}</code></pre>
<pre><code>@if (order.hasValue()) {
  &lt;h1&gt;Order {{ order.value().number }}&lt;/h1&gt;
} @else if (order.error()) {
  &lt;p&gt;The order could not be loaded.&lt;/p&gt;
} @else {
  &lt;p&gt;Loading order...&lt;/p&gt;
}</code></pre>
<p>When <code>orderId</code> changes, Angular sends a new request and cancels the old one if it is still running. Value, error and loading state are signals, so I do not need three fields and a subscription. I check <code>hasValue()</code> before I read <code>value()</code>, because reading the value in the error state throws.</p>
<p>That automatic behavior is wrong for a command. A delete must run once, when the user confirms it, not because a signal changed. There I call <code>HttpClient</code> and then reload the resource.</p>
<p><code>httpResource</code> uses <code>HttpClient</code> internally, so interceptors still work. One limit is that the type <code>Order</code> is only a promise to the compiler. The response is not checked unless I pass a <code>parse</code> function. It is also not a shared cache between pages.</p>`,
      followUps: [
        'How do you prevent the request while orderId is still empty?',
        'Where would you handle a 401 response for the whole application?',
        'How would you test this component without a real server?',
      ],
    },
    {
      id: 'accessible-dialog',
      question: 'Build a dialog that asks "Delete this project?". What must work for keyboard and screen reader users?',
      level: 'Mid',
      lookingFor: 'Whether you know the behavior a dialog needs and use the platform before writing your own code.',
      answer: `<p>Focus must move into the dialog, stay out of the page behind it, and return to the button that opened it. Escape must close it, and a screen reader must announce its title. The native <code>&lt;dialog&gt;</code> element gives me most of this when I open it with <code>showModal()</code>.</p>
<pre><code>&lt;dialog #dialog aria-labelledby="delete-title" (close)="closed.emit(dialog.returnValue)"&gt;
  &lt;form method="dialog"&gt;
    &lt;h2 id="delete-title"&gt;Delete this project?&lt;/h2&gt;
    &lt;p&gt;All 12 files will be removed. You cannot undo this.&lt;/p&gt;
    &lt;button value="cancel" autofocus&gt;Cancel&lt;/button&gt;
    &lt;button value="delete"&gt;Delete project&lt;/button&gt;
  &lt;/form&gt;
&lt;/dialog&gt;</code></pre>
<p>The first focus is on Cancel, so pressing Enter by accident does not delete anything. The button says "Delete project", not "Yes", because a user may hear only the button text.</p>
<p>There is one detail to handle. Escape closes the dialog without changing <code>returnValue</code>. If the dialog is reused, an old value of "delete" could still be there, so I set <code>returnValue</code> to an empty string before I call <code>showModal()</code>.</p>
<p>If the project is really deleted, the button that opened the dialog may disappear too. Then I move the focus myself, for example to the list heading. I would test all of this with only the keyboard and with a screen reader. Automatic checks do not find problems with focus order.</p>`,
      followUps: [
        'What is the difference between show() and showModal()?',
        'When is an undo message better than a confirmation dialog?',
        'How would you announce that the project was deleted?',
      ],
    },
    {
      id: 'slow-table-page',
      question:
        'A page with a table of 5,000 rows reacts slowly when the user types in the filter. How do you investigate and improve it?',
      level: 'Senior',
      lookingFor: 'Whether you measure first and can separate script time, rendering time and network time.',
      answer: `<p>I would measure before I change anything. I record the typing in the browser's Performance panel and check where the time goes: my filter code, Angular's update, or layout and paint. Angular DevTools shows which components are checked and how long that takes.</p>
<p>With 5,000 rows, the likely cause is the number of DOM elements. The best fix is to render fewer rows, with paging or with virtual scrolling:</p>
<pre><code>&lt;cdk-virtual-scroll-viewport itemSize="48" class="orders"&gt;
  &lt;app-order-row
    *cdkVirtualFor="let order of filteredOrders(); trackBy: byId"
    [order]="order"
  /&gt;
&lt;/cdk-virtual-scroll-viewport&gt;</code></pre>
<p>Then I look at the smaller causes:</p>
<ul>
<li>The filter should be a <code>computed</code>, not a method call in the template that runs on every check.</li>
<li>In a normal <code>@for</code>, <code>track order.id</code> lets Angular reuse rows. If the objects are new after each request, tracking by object identity builds all rows again.</li>
<li>A short debounce avoids filtering after every key.</li>
<li>A heavy chart below the table can wait inside <code>@defer (on viewport)</code>.</li>
</ul>
<p>Virtual scrolling has a price. The browser's page search finds only visible rows, row heights should be fixed, and screen readers need extra information about the total count. For many business tables, paging on the server is simpler and also reduces the download. Afterwards I repeat the same recording on a slow device to prove the improvement.</p>`,
      followUps: [
        'The filter itself takes 300 ms. What are your options?',
        'Which user-facing metric would you watch in production for this problem?',
        'When would you move the filter to the server?',
      ],
    },
    {
      id: 'route-guard-security',
      question: 'An admin page is protected by a route guard, and the access token is in localStorage. Is this secure?',
      level: 'Senior',
      lookingFor:
        'Whether you know which decisions the browser can never make safely, and how script injection changes the risk.',
      answer: `<p>The guard alone is not security. It improves navigation, but all the code runs on the user's machine. Anyone can call the API directly or change the script. The server must check the permission on every request.</p>
<pre><code>export const adminGuard: CanActivateFn = () =&gt; {
  const auth = inject(AuthService);
  const router = inject(Router);
  return auth.isAdmin() || router.createUrlTree(['/forbidden']);
};</code></pre>
<p>I keep a guard like this so that users do not land on a page that only shows errors. I do not put secrets in the admin bundle, because its files can be downloaded.</p>
<p>The token in <code>localStorage</code> is a second problem. Any script on the page can read it, so one cross-site scripting bug can send the token to an attacker. A safer design keeps tokens on the server and gives the browser a session cookie with <code>HttpOnly</code>, <code>Secure</code> and <code>SameSite</code>. The browser sends this cookie automatically, so I also need protection against cross-site request forgery.</p>
<p>The cookie does not make script injection harmless. An injected script can still send requests as the user while the page is open. So prevention comes first: Angular escapes interpolated values and sanitizes HTML bindings, and I avoid <code>bypassSecurityTrustHtml</code> for user content. A strict Content Security Policy adds another layer.</p>`,
      followUps: [
        'What is the difference between canActivate and canMatch for a lazy route?',
        'How does Angular help with an XSRF token, and what must the server do?',
        'How would you react if an admin loses the role while the page is open?',
      ],
    },
  ],
  mistakes: [
    'Using effect to keep two signals in sync when a computed or a linkedSignal describes the relation directly.',
    'Subscribing inside another subscribe, which makes cancellation and error handling hard to control.',
    'Naming performance tricks before asking what was measured and which part of the page is slow.',
    'Treating a hidden button or a route guard as an access check.',
    'Describing accessibility as adding ARIA attributes, without mentioning native elements, keyboard use and focus.',
    'Knowing only the newest syntax, or only the old one, and not being able to explain how a project would move between them.',
  ],
};

export default topic;
