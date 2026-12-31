import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'two-formats',
      title: 'Phone screen and video panel are different',
      html: `
      <p>A remote interview can be a 20-minute call with one recruiter or a 90-minute video meeting with four people. Find out which one you have, because the preparation is different.</p>
      <table>
        <thead><tr><th></th><th>Phone screen</th><th>Video panel</th></tr></thead>
        <tbody>
          <tr><td>Usual goal</td><td>Check basics: experience, availability, salary, language</td><td>Check depth and cooperation</td></tr>
          <tr><td>What they notice</td><td>Only your voice and your words</td><td>Voice, face, shared screen, how you deal with several people</td></tr>
          <tr><td>Good answer length</td><td>About one minute, then a pause</td><td>Up to two or three minutes for complex topics</td></tr>
          <tr><td>Main risk</td><td>Long answers without any reaction from the other side</td><td>Technical problems and people speaking at the same time</td></tr>
          <tr><td>Your notes</td><td>Can lie open in front of you</td><td>Short key words near the camera</td></tr>
        </tbody>
      </table>
      <p>On the phone you cannot see whether the other person is nodding or typing. Give them a chance to speak: "That is the short version. Would you like more detail on the technical side?"</p>
      <p>In a panel, write down the names from left to right as people introduce themselves, with one word about their role. When someone asks a question, begin your answer with that person and include the others in the second half: "This may also matter for operations, because ..."</p>
      <p>If the invitation only says "call", ask: "Will this be a phone call or a video call, and who will take part?"</p>
    `,
    },
    {
      id: 'technical-setup',
      title: 'Technical setup: test it the day before',
      html: `
      <p>Do the test with the same device, room, network and program that you will use in the interview. A test at your friend's flat tells you little about your own connection.</p>
      <ol>
        <li><strong>Open the meeting link.</strong> Check whether the program needs an installation, an account or an update. Browser versions sometimes have fewer functions.</li>
        <li><strong>Start a test call</strong> with a friend or with your own phone as the second participant. Use headphones on one side, because two devices in one room produce an echo.</li>
        <li><strong>Share your screen.</strong> On some systems, especially macOS, you must give the program permission first and may have to restart it. Do not discover this during the interview.</li>
        <li><strong>Check the display name.</strong> It should be your name, not "iPad" or the name of a family member.</li>
        <li><strong>Prepare the network.</strong> A cable is usually more stable than Wi-Fi. If you have no cable, sit close to the router and pause large downloads and backups.</li>
        <li><strong>Prepare plan B.</strong> Install the program on your phone, charge it, and test whether you can use its mobile connection for the computer.</li>
      </ol>
      <p>For live coding, open the shared editor beforehand if you received a link. Increase the font size, and check that your keyboard layout works for brackets and special characters. If the company uses its own tool, ask whether there is a practice page.</p>
      <p>A work laptop from your current employer is a poor choice. It may block programs, show internal messages, or be monitored.</p>
    `,
    },
    {
      id: 'camera-light-background',
      title: 'Camera, light and background',
      html: `
      <p>You do not need special equipment. A normal laptop camera is fine if you do four things:</p>
      <ul>
        <li><strong>Raise the camera to eye level.</strong> A few books under the laptop are enough. Then use a separate keyboard if you have one, or test whether you can still type.</li>
        <li><strong>Put the light in front of you.</strong> Sit facing the window or a lamp. With a window behind you, your face becomes dark.</li>
        <li><strong>Leave some space.</strong> Head and shoulders should be visible, with a little room above your head.</li>
        <li><strong>Choose a calm background.</strong> A wall or a shelf is good. If you use background blur, check that it does not cut off parts of your head or hands.</li>
      </ul>
      <p>Move the window with the interviewer's face directly below the camera. You then look roughly in the right direction all the time. Look into the camera for important sentences, such as your first greeting or the end of an answer. You do not have to do it constantly, because you also want to see the reactions.</p>
      <p>If your own picture distracts you, hide it after the first check. Many programs have an option called "hide self view" or something similar.</p>
      <p>No quiet or private room? A library study room or a borrowed office can help. If that is not possible, say it once at the beginning: "I share a flat, so you may hear a door. I will mute myself if it gets loud." Then continue normally.</p>
    `,
    },
    {
      id: 'sound',
      title: 'Sound matters more than the picture',
      html: `
      <p>People can follow you with a poor picture. With poor sound they lose your answer. Record yourself for one minute in your interview program and listen to it through headphones.</p>
      <table>
        <thead><tr><th>You hear</th><th>Try this</th></tr></thead>
        <tbody>
          <tr><td>Echo, or an empty and hollow sound</td><td>Use a headset, move closer to the microphone, choose a room with curtains, carpet or a sofa</td></tr>
          <tr><td>Keyboard and fan noise</td><td>Use an external microphone or headset, place the laptop on a hard surface, close heavy programs</td></tr>
          <tr><td>A dull or broken voice with Bluetooth headphones</td><td>Use the laptop microphone together with the headphones, or a headset with a cable</td></tr>
          <tr><td>The beginning of words is missing</td><td>Switch off extra noise suppression, test again</td></tr>
        </tbody>
      </table>
      <p>Then switch off everything that makes a sound: phone, chat programs, calendar alerts, doorbell if possible. On the computer, use "do not disturb". It also stops private messages from appearing when you share your screen.</p>
      <p>For a phone screen, use earphones with a microphone. Your hands are free for notes, and you do not have to use the loudspeaker. Stay in one place with a good signal. Walking around can help some people think, but footsteps and wind are easy to hear.</p>
      <p>At the start, ask one question: "Can you hear me well?" It takes three seconds and prevents ten minutes of bad sound.</p>
    `,
    },
    {
      id: 'notes',
      title: 'Notes that help and do not distract',
      html: `
      <p>Notes are useful in a remote interview, as long as you do not read from them. Listeners notice quickly when a person reads, because the voice becomes even and the eyes move from left to right.</p>
      <p>Use one page with large letters. Write key words, not sentences:</p>
      <pre><code>OPENING     test engineer / claims portal / hospitals
PROJECT     booking system: double bookings, unique index
CONFLICT    release date, Friday deploy, checklist
NUMBERS     team of 6, about 40 services
QUESTIONS   first project? on-call? next steps?</code></pre>
      <p>Put the page next to the camera, or place a small window at the top of the screen. Paper has an advantage: it does not disappear when you share your screen. Keep the job advert and your CV within reach.</p>
      <p>Say it when you write: "I am taking a few notes, so you may hear me typing." Otherwise it can look as if you are answering an email.</p>
      <p>Ask before you use other help. For a coding task you can say: "May I look at the documentation for the date functions?" The same is true for AI tools. Rules vary between companies, and secret use can end the process. A hidden chat window is also difficult to use well while someone is waiting for your answer.</p>
    `,
    },
    {
      id: 'silence-and-delay',
      title: 'Silence, delay and speaking at the same time',
      html: `
      <p>Video and phone connections add a small delay. A short pause that feels natural in a room can feel strange online, and both sides may start to speak at the same moment.</p>
      <ul>
        <li><strong>Wait for one breath</strong> after a question before you answer. You avoid cutting off the last words.</li>
        <li><strong>If you both start,</strong> stop and say: "Please, go ahead." Do it once. If you both stop again, simply speak.</li>
        <li><strong>If you need time to think,</strong> announce it: "Let me think about that for a moment." Without this sentence, the others may believe that the connection is broken.</li>
        <li><strong>If you finished and nobody speaks,</strong> do not fill the gap with more details. Ask: "Does that answer your question?"</li>
        <li><strong>If you did not understand,</strong> say which part: "The sound dropped for a second. I heard 'how do you handle', and then I lost you."</li>
      </ul>
      <p>When you share your screen, describe what you do: "I am opening the order service now. The interesting part is this method." There can be a delay before the others see it. Ask once: "Can you see the file with the class <code>OrderService</code>?"</p>
      <p>If the silence comes from the content and not from the connection, the guide on <a href="/guides/when-you-do-not-know-the-answer">not knowing the answer</a> has ways to continue.</p>
    `,
    },
    {
      id: 'when-things-fail',
      title: 'When something fails',
      html: `
      <p>Technical problems are normal in remote work. Interviewers know them too. Stay factual, use your plan B, and do not apologize for five minutes.</p>
      <table>
        <thead><tr><th>Problem</th><th>What to do</th><th>What to say</th></tr></thead>
        <tbody>
          <tr><td>The picture freezes</td><td>Switch off your camera to reduce the load</td><td>"My connection is weak. I will turn off my video so that you can hear me better."</td></tr>
          <tr><td>The sound fails</td><td>Write in the chat, then join by phone</td><td>"I cannot hear you. I will leave and join again in one minute."</td></tr>
          <tr><td>You are thrown out</td><td>Join again, first on the same device, then on the phone</td><td>"I am back. The last thing I heard was your question about caching."</td></tr>
          <tr><td>Nobody joins</td><td>Check time zone and link, wait five minutes, then write</td><td>"I am in the meeting room for our interview at 10:00 CET. Is the link still correct?"</td></tr>
          <tr><td>Nothing works</td><td>Call or email, offer two new times</td><td>"My internet connection has failed. Could we continue by phone now, or tomorrow at 9:00 or 14:00?"</td></tr>
        </tbody>
      </table>
      <p>For this you need a phone number or email address outside the meeting invitation. Write it on paper before you start. If the network fails, you may not be able to open your mailbox.</p>
      <div class="guide-callout"><h4>Ten minutes before the start</h4><ul>
        <li>Restart done earlier, power cable connected, updates paused</li>
        <li>Only the needed windows open, notifications off</li>
        <li>Water, pen, paper, CV and contact number on the desk</li>
        <li>Correct microphone and camera selected</li>
        <li>Join three to five minutes early and wait calmly</li>
      </ul></div>
    `,
    },
  ],
};

export default guide;
