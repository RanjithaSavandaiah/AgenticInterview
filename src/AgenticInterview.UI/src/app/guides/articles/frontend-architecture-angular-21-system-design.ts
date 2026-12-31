import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'what-is-asked',
      title: 'What a frontend architecture interview is about',
      html: `
        <p>In this interview you rarely write much code. You get a task such as "Design the search page of a travel website" or "Our dashboard has become slow. What would you do?" The interviewer wants to hear how you divide a user interface, where data lives, and how you keep it fast and usable for everybody.</p>
        <p>We use one example: a page that searches flights. It has filters, a list with prices that change, and a details panel.</p>
        <p>Begin with questions: Which devices do people use? Should search engines find the page? How many results are there? How old may a price be? Who uses the page with a keyboard or a screen reader? Every answer changes the design.</p>
      `,
    },
    {
      id: 'components',
      title: 'Dividing a page into components',
      html: `
        <p>Divide by responsibility, not by size. For the flight search:</p>
        <table>
          <thead><tr><th>Part</th><th>Knows</th><th>Does not know</th></tr></thead>
          <tbody>
            <tr><td>Search page</td><td>Address of the page, which data is needed</td><td>How a price is displayed</td></tr>
            <tr><td>Filter panel</td><td>Current filters, reports changes</td><td>That there is a server</td></tr>
            <tr><td>Result list</td><td>A list of flights</td><td>Where it comes from</td></tr>
            <tr><td>Flight service</td><td>Server addresses and data format</td><td>Components</td></tr>
          </tbody>
        </table>
        <p>Parts that only receive data and report events are easy to test and to use again. In Angular they have <code>input()</code> and <code>output()</code> and nothing else.</p>
        <pre><code>@Component({
  selector: 'app-flight-list',
  template: \`
    @for (flight of flights(); track flight.id) {
      &lt;button type="button" (click)="selected.emit(flight.id)"&gt;
        {{ flight.from }} to {{ flight.to }}
      &lt;/button&gt;
    } @empty {
      &lt;p&gt;No flights match your filters.&lt;/p&gt;
    }
  \`,
})
export class FlightList {
  readonly flights = input.required&lt;Flight[]&gt;();
  readonly selected = output&lt;string&gt;();
}</code></pre>
        <p><strong>Follow-up:</strong> "When would you not split a component?" When both halves always change together. Two files that depend on each other are harder to read than one.</p>
      `,
    },
    {
      id: 'state',
      title: 'Where state belongs',
      html: `
        <p>Many problems in large user interfaces come from the same value being stored in two places. Go through these questions in this order:</p>
        <ol>
          <li><strong>Can it be calculated?</strong> Then do not store it. The number of results follows from the list.</li>
          <li><strong>Should a link or a reload keep it?</strong> Then it belongs in the address. Filters and the selected flight are good examples.</li>
          <li><strong>Does it come from the server?</strong> Then treat it as a copy that can become old.</li>
          <li><strong>Is it only for one component?</strong> Then keep it there, such as "panel is open".</li>
          <li><strong>Do distant parts need it?</strong> Only now think about a shared store.</li>
        </ol>
        <pre><code>readonly query = input('');          // from the address
readonly maxPrice = signal(500);

readonly flights = httpResource&lt;Flight[]&gt;(() =&gt; ({
  url: '/api/flights',
  params: { q: this.query() },
}));

readonly visible = computed(() =&gt;
  this.flights.hasValue()
    ? this.flights.value().filter((flight) =&gt; flight.price &lt;= this.maxPrice())
    : [],
);</code></pre>
        <p>When the query changes, the resource loads again and cancels the request that is still running. That prevents a classic error: a slow answer for an old search overwrites the new one. Even if you use another framework, name this problem. Interviewers like to ask about it.</p>
      `,
    },
    {
      id: 'change-detection',
      title: 'How the page finds out what changed',
      html: `
        <p>A framework has to know which parts of the page to update. For a long time, Angular used a library called zone.js. It noticed events, timers and requests, and then Angular checked the components. Signals make this more precise. A template remembers which signals it has read, so Angular knows which components a change affects. Applications can work without zone.js, which is called zoneless.</p>
        <p>With <code>OnPush</code>, a component is only checked if there is a reason: a changed input, an event in its template or a signal it reads. From this follows the rule that explains many "the page does not update" errors: do not change data in place, create a new value.</p>
        <pre><code>// Nobody notices this: it is still the same array.
this.flights().push(flight);

// A new array is a new value.
this.flights.update((flights) =&gt; [...flights, flight]);</code></pre>
        <p><strong>Follow-up:</strong> "When do you still use RxJS?" For streams of events over time, where you combine, delay or merge them. For a value that simply has a current state, a signal is easier to read.</p>
      `,
    },
    {
      id: 'loading',
      title: 'Loading: what comes when',
      html: `
        <p>Decide for each page where the HTML is created:</p>
        <table>
          <thead><tr><th>Strategy</th><th>Good for</th><th>Price</th></tr></thead>
          <tbody>
            <tr><td>In the browser</td><td>Tools behind a login</td><td>Empty page until the script has run</td></tr>
            <tr><td>At build time</td><td>Guides, help, marketing</td><td>New build for new content</td></tr>
            <tr><td>On the server per request</td><td>Pages with changing content that search engines should find</td><td>A server that renders, and more things that can fail</td></tr>
          </tbody>
        </table>
        <p>Then load only what is needed. Each route becomes its own file, and heavy parts wait until somebody needs them:</p>
        <pre><code>@defer (on viewport) {
  &lt;app-seat-map [flightId]="flightId()" /&gt;
} @placeholder {
  &lt;div class="seat-map-placeholder"&gt;&lt;/div&gt;
}</code></pre>
        <p>Give the placeholder the size of the later content. Otherwise the page jumps, and people click on the wrong button.</p>
      `,
    },
    {
      id: 'performance',
      title: 'Measuring speed',
      html: `
        <p>"I would optimize the performance" is not an answer. Name what you measure. The three Core Web Vitals are a good frame:</p>
        <ul>
          <li><strong>Largest Contentful Paint:</strong> When is the main content visible? Typical causes of delay are large images, slow servers and scripts that block.</li>
          <li><strong>Interaction to Next Paint:</strong> How long does the page take to react to a click? Long calculations and very long lists slow it down.</li>
          <li><strong>Cumulative Layout Shift:</strong> Does content move while loading? Images without a size and late banners are the usual reasons.</li>
        </ul>
        <p>For the slow dashboard, this order makes sense: measure with real users or a normal phone, find the slowest interaction, record it in the browser tools, change one thing, measure again. For a list with thousands of rows, show pages or draw only the visible rows. Always give items in <code>@for</code> a stable <code>track</code> expression, so that rows are moved instead of built again.</p>
      `,
    },
    {
      id: 'accessibility',
      title: 'Usable for everybody',
      html: `
        <p>Accessibility is part of the design, not a task for the end. Five points cover a lot:</p>
        <ol>
          <li>Use the right element. A <code>button</code> can be reached and pressed with the keyboard. A <code>div</code> with a click handler cannot.</li>
          <li>Every field has a visible label. A placeholder is not a label.</li>
          <li>The focus is visible, and it moves sensibly: into a dialog when it opens, back to the button when it closes.</li>
          <li>Changes are announced. For our search: <code>&lt;p role="status"&gt;42 flights found&lt;/p&gt;</code>.</li>
          <li>Color is never the only sign, and text has enough contrast.</li>
        </ol>
        <p>Say how you check it: unplug the mouse and use the page once, run an automatic check such as axe in the tests, and try a screen reader for the most important path. Automatic checks find only a part of the problems.</p>
      `,
    },
    {
      id: 'testing-and-failures',
      title: 'Testing and errors',
      html: `
        <p>Test what a user would notice. A component test types into the filter and expects fewer flights. It does not check a private field. A few tests in a real browser cover the paths that earn money: search, select, book.</p>
        <p>Then speak about the states everybody forgets. For each request there are at least four: loading, empty, error and content. For the flight search:</p>
        <ul>
          <li><strong>Loading:</strong> keep the old results visible and show that new ones are coming.</li>
          <li><strong>Empty:</strong> suggest which filter to relax.</li>
          <li><strong>Error:</strong> say what happened and offer to try again. Keep what the user has typed.</li>
          <li><strong>Old content:</strong> show when prices were last updated, and check again before booking.</li>
        </ul>
        <p>For practice, choose a page you use every day and explain in ten minutes how you would build it: questions, components, state, loading, speed, accessibility, errors. Then ask yourself which decision you are least sure about. That is the one the interviewer will ask about. More questions are on the page about <a href="/questions/angular-frontend">Angular and frontend</a>.</p>
      `,
    },
  ],
};

export default guide;
