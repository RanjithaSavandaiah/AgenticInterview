import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'scope',
      title: 'Agree on the scope first',
      html: `
      <p>The task in this guide is: "Design a REST API for booking meeting rooms." It is short on purpose. Your first job is to make it smaller and clearer.</p>
      <p>Ask about users, rules and size:</p>
      <ul>
        <li>"Who calls the API? Only our own web app, or other companies too?"</li>
        <li>"Can a booking have any length, or are there fixed slots?"</li>
        <li>"Is a booking confirmed at once, or does someone approve it?"</li>
        <li>"Do we need payments or repeated bookings now?"</li>
      </ul>
      <p>Assume these answers: partners use the API too, times are flexible, bookings are confirmed at once, and there are no payments. Write down the most important rule where everyone can see it: <strong>two confirmed bookings for the same room must never overlap.</strong></p>
      <p>Then say your plan: "I will start with the resources and the create request. After that, I will cover repeated requests, changes at the same time, and security." The interviewer can now tell you what interests them most.</p>
    `,
    },
    {
      id: 'resources',
      title: 'Find resources and operations',
      html: `
      <p>Resources are the things that clients work with. Use nouns in the URL and let the HTTP method describe the action.</p>
      <table>
        <thead><tr><th>Request</th><th>Purpose</th><th>Success</th></tr></thead>
        <tbody>
          <tr><td>GET /v1/rooms</td><td>Search rooms</td><td>200</td></tr>
          <tr><td>GET /v1/rooms/12/availability?from=...&amp;to=...</td><td>Show free times</td><td>200</td></tr>
          <tr><td>POST /v1/bookings</td><td>Create a booking</td><td>201</td></tr>
          <tr><td>GET /v1/bookings</td><td>List bookings the caller may see</td><td>200</td></tr>
          <tr><td>GET /v1/bookings/b-501</td><td>Read a booking</td><td>200</td></tr>
          <tr><td>PATCH /v1/bookings/b-501</td><td>Change the time or title</td><td>200</td></tr>
          <tr><td>POST /v1/bookings/b-501/cancellation</td><td>Cancel, keep the history</td><td>200</td></tr>
        </tbody>
      </table>
      <p>The last line is a choice you should explain. "I do not use DELETE, because the booking stays visible as canceled." If canceled bookings were really removed, DELETE with 204 would be natural.</p>
      <p>A create request and its response:</p>
      <pre><code>POST /v1/bookings HTTP/1.1
Host: api.example.com
Authorization: Bearer &lt;token&gt;
Content-Type: application/json
Idempotency-Key: 7f9c2b1e-4a0d-4c55-9a53-1f0f6f3b2a10

{
  "roomId": 12,
  "startsAt": "2026-05-04T09:00:00Z",
  "endsAt": "2026-05-04T10:00:00Z",
  "title": "Planning"
}

HTTP/1.1 201 Created
Location: /v1/bookings/b-501
ETag: "1"
Content-Type: application/json

{
  "id": "b-501",
  "roomId": 12,
  "startsAt": "2026-05-04T09:00:00Z",
  "endsAt": "2026-05-04T10:00:00Z",
  "title": "Planning",
  "status": "confirmed"
}</code></pre>
      <p>The user ID is not in the body. The server takes it from the token. Times contain an offset, here Z for UTC. Also tell the interviewer that the start is included and the end is not, so bookings from 9 to 10 and from 10 to 11 can follow each other.</p>
    `,
    },
    {
      id: 'errors',
      title: 'Choose status codes and one error format',
      html: `
      <p>Choose a small set of codes and use them the same way everywhere:</p>
      <table>
        <thead><tr><th>Code</th><th>In this API</th></tr></thead>
        <tbody>
          <tr><td>400</td><td>The JSON is broken or a value has the wrong format</td></tr>
          <tr><td>401</td><td>The token is missing or not valid</td></tr>
          <tr><td>403</td><td>The caller is known but may not do this</td></tr>
          <tr><td>404</td><td>The booking does not exist, or the caller may not know that it exists</td></tr>
          <tr><td>409</td><td>The room is already booked at that time</td></tr>
          <tr><td>422</td><td>The format is right but a rule is broken, for example the end is before the start</td></tr>
          <tr><td>429</td><td>Too many requests</td></tr>
        </tbody>
      </table>
      <p>Some teams use 400 for all validation errors. That is fine too, if it is consistent and documented.</p>
      <p>For the body, use the standard format "problem details" from RFC 9457:</p>
      <pre><code>HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://api.example.com/problems/room-not-available",
  "title": "The room is not available",
  "status": 409,
  "detail": "Room 12 is already booked during this time.",
  "instance": "/v1/bookings",
  "traceId": "a81f03"
}</code></pre>
      <p>Clients should react to <code>type</code>, not to the text, because the text can change or be translated. <code>traceId</code> is an extra field that helps support staff find the log entry. Do not return stack traces, SQL text or the name of the person who has the other booking.</p>
    `,
    },
    {
      id: 'pagination',
      title: 'Return long lists in pages',
      html: `
      <p>A list without a limit works in the first month and causes trouble later. Set a default and a maximum from the start.</p>
      <pre><code>GET /v1/bookings?status=confirmed&amp;limit=50

{
  "items": [ ... ],
  "nextCursor": "eyJzIjoiMjAyNi0wNS0wNFQwOTowMDowMFoiLCJpIjoiYi01MDEifQ"
}</code></pre>
      <p>The client sends the cursor back as <code>?status=confirmed&amp;limit=50&amp;cursor=...</code>. When <code>nextCursor</code> is null, there are no more pages.</p>
      <p>Compare the two usual options:</p>
      <ul>
        <li><strong>Page number or offset:</strong> easy, and users can jump to page 7. Deep pages get slow, and new rows can cause duplicates or gaps between two pages.</li>
        <li><strong>Cursor:</strong> stays fast with a suitable index and is stable when rows are added. Users cannot jump to any page.</li>
      </ul>
      <p>The cursor needs a clear order. Sorting by <code>startsAt</code> alone is not enough, because many bookings start at 9. Sort by <code>startsAt</code> and then <code>id</code>, and store both values in the cursor. The cursor is encoded, not secret, so check permissions again for every page.</p>
    `,
    },
    {
      id: 'idempotency',
      title: 'Make repeated requests safe',
      html: `
      <p>A partner sends a booking, the server saves it, and the connection breaks before the answer arrives. The partner tries again. Without protection, the second request gets a 409, although the first one succeeded. In an API without the overlap rule, it would create a duplicate.</p>
      <p>The <code>Idempotency-Key</code> header solves this. It is a widely used convention, so your documentation must describe the exact behavior:</p>
      <ol>
        <li>The client creates a random key for one intended booking and uses the same key for each retry.</li>
        <li>The server stores the key together with the caller, a hash of the request and the response. Caller and key have a unique constraint.</li>
        <li>Same key and same content: the server returns the stored response.</li>
        <li>Same key and different content: the server returns 422, because the client has a bug.</li>
        <li>The first request is still running: the second one waits for it at the unique constraint. Set a time limit. When it is reached, return 409 with its own error type.</li>
      </ol>
      <p>Save the key and the booking in the same database transaction. Otherwise, a crash between the two steps brings the problem back. Define how long keys are stored, for example 24 hours.</p>
    `,
    },
    {
      id: 'concurrency',
      title: 'Protect data when two people act at once',
      html: `
      <p>There are two different problems here. Keep them apart in your answer.</p>
      <h3>Two new bookings for one room</h3>
      <p>Checking first and inserting afterwards leaves a gap in which another request can insert. Let the database enforce the rule. In PostgreSQL:</p>
      <pre><code>CREATE EXTENSION IF NOT EXISTS btree_gist;

CREATE TABLE bookings (
  id        text PRIMARY KEY,
  room_id   integer NOT NULL,
  user_id   text NOT NULL,
  title     text NOT NULL,
  starts_at timestamptz NOT NULL,
  ends_at   timestamptz NOT NULL,
  status    text NOT NULL,
  version   integer NOT NULL DEFAULT 1,
  CHECK (starts_at &lt; ends_at),
  EXCLUDE USING gist (
    room_id WITH =,
    tstzrange(starts_at, ends_at) WITH &amp;&amp;
  ) WHERE (status = 'confirmed')
);</code></pre>
      <p>The API translates a violation of this constraint into the 409 response from above.</p>
      <h3>Two changes to one booking</h3>
      <p>Two colleagues open the same booking. One changes the title, the other changes the time from old data. The ETag prevents a silent overwrite:</p>
      <pre><code>PATCH /v1/bookings/b-501 HTTP/1.1
Host: api.example.com
Authorization: Bearer &lt;token&gt;
If-Match: "1"
Content-Type: application/merge-patch+json

{ "title": "Planning for May" }</code></pre>
      <p>The server compares the version in the same statement that writes:</p>
      <pre><code>UPDATE bookings
SET title = 'Planning for May', version = version + 1
WHERE id = 'b-501' AND version = 1;</code></pre>
      <p>One changed row means success, and the response contains <code>ETag: "2"</code>. If no row changed but the booking exists, return 412 Precondition Failed. The client loads the booking again and shows the difference. If <code>If-Match</code> is missing, you can require it with 428 Precondition Required.</p>
    `,
    },
    {
      id: 'security-limits-versions',
      title: 'Security, rate limits and versions',
      html: `
      <p><strong>Check each object.</strong> A valid token is not enough. For <code>GET /v1/bookings/b-501</code>, the server must check that this caller may see this booking. Put the rule into the query, for example with the organization ID from the token, so that a developer cannot easily forget it. IDs that are hard to guess are helpful, but they do not replace the check.</p>
      <p><strong>Accept only known fields.</strong> A client must not be able to set <code>status</code> or <code>userId</code> by adding it to the JSON. Use separate request types instead of the database entity. Use HTTPS everywhere, and do not write tokens to logs.</p>
      <p><strong>Limit by caller.</strong> Give each partner its own limit, and use a stricter one for expensive searches. When it is reached, tell the client when to return:</p>
      <pre><code>HTTP/1.1 429 Too Many Requests
Retry-After: 30
Content-Type: application/problem+json

{
  "type": "https://api.example.com/problems/rate-limit",
  "title": "Too many requests",
  "status": 429
}</code></pre>
      <p>Clients should wait at least this long and add a small random delay, so that they do not all return in the same second.</p>
      <p><strong>Change carefully.</strong> New optional fields do not need a new version if clients ignore fields they do not know. Removing a field, changing its type or making an optional input required does. This design uses <code>/v1</code> in the path because it is easy to see and test. A header also works. More important is the plan: publish an end date, measure who still uses the old version and contact them.</p>
    `,
    },
    {
      id: 'close-the-answer',
      title: 'Finish with trade-offs and open points',
      html: `
      <p>Keep the last minutes for a review. Go through one booking from start to end and look for gaps. Then name what you decided and what is still open:</p>
      <blockquote><p>"The database guarantees that bookings do not overlap. Retries are safe because of the idempotency key, and changes need the current ETag. I chose cursors, so users cannot jump to page 7. Two points are open: how we inform people when a room is closed, and how we handle repeated bookings. For repeated bookings, I would first ask what should happen if one date is taken."</p></blockquote>
      <p>For practice, use the same steps with another subject, such as a library or a repair shop. Set a timer for 35 minutes and write real requests, not only boxes. Then check three questions: What happens if this request is sent twice? What happens if two people send it together? Who must not be able to send it?</p>
      <p>The transaction part of <a href="/guides/sql-interview-guide">the SQL interview guide</a> explains the database side in more detail.</p>
    `,
    },
  ],
};

export default guide;
