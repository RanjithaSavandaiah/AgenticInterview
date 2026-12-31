import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'where-you-meet-them',
      title: 'Where you may meet an AI interviewer',
      html: `
        <p>Software now takes part in interviews in three different ways. It helps to know which one you are facing, because each needs a different preparation.</p>
        <table>
          <thead><tr><th>Form</th><th>What happens</th><th>What to prepare</th></tr></thead>
          <tbody>
            <tr><td>Recorded questions</td><td>You see a question and record an answer. Nobody reacts.</td><td>Short, complete answers and a clear ending</td></tr>
            <tr><td>Conversation with an AI</td><td>A voice or text system asks, listens and asks further questions.</td><td>Concrete examples that survive follow-up questions</td></tr>
            <tr><td>AI beside a person</td><td>A person leads the interview, software writes notes or a summary.</td><td>The same as for any interview, with clear key sentences</td></tr>
          </tbody>
        </table>
        <p>If the invitation does not say it, ask: "Could you tell me whether I will talk to a person, and whether software is used to evaluate the interview?" This is a normal question, and the answer also tells you something about the company.</p>
      `,
    },
    {
      id: 'how-they-work',
      title: 'What happens between your answer and the next question',
      html: `
        <p>Systems differ, but most conversational ones follow the same steps:</p>
        <ol>
          <li><strong>Speech becomes text.</strong> Names, abbreviations and technical terms are misheard most often.</li>
          <li><strong>The system waits for a pause.</strong> It has to guess whether you are finished or thinking.</li>
          <li><strong>A language model reads the conversation.</strong> It gets instructions, the job description, often your resume, and what has been said so far.</li>
          <li><strong>It writes the next question.</strong> Rules may check the question before you hear it.</li>
          <li><strong>Text becomes speech.</strong></li>
        </ol>
        <p>Afterwards, a model usually compares your answers with criteria for the role and writes a summary or a score.</p>
        <p>Two things follow from this. The system mainly knows your <em>words</em>: a smile or a drawing in the air does not reach it. And everything it knows about you comes from the conversation and the documents, so an important fact has to be said aloud.</p>
      `,
    },
    {
      id: 'strengths-and-limits',
      title: 'What they do well, and what they do not',
      html: `
        <p>An AI interviewer is patient, asks everybody similar questions and does not get tired in the afternoon. You can practice with one at any time, and nobody watches.</p>
        <p>It also has clear limits:</p>
        <ul>
          <li>It can misunderstand you and build the next question on the misunderstanding.</li>
          <li>It can state something false in a confident tone, also about technology.</li>
          <li>It cannot tell you how the team works or whether you would like your manager.</li>
          <li>Scores can be unfair, for example when speech recognition works less well for an accent. A responsible company has a person who looks at the result.</li>
        </ul>
        <p>So treat the score of a practice interview as a hint, not as a verdict. The useful part is the reason behind it. If the feedback says that an example was missing, you can check that yourself.</p>
      `,
    },
    {
      id: 'speaking-so-that-you-are-understood',
      title: 'Speak so that you are understood',
      html: `
        <p>The following habits help with software, and with people on a bad line as well:</p>
        <ul>
          <li><strong>Begin with the point.</strong> "Yes, I have led a migration. It was a customer database with ..." The answer is recognizable even if the end is cut off.</li>
          <li><strong>Say abbreviations in full once.</strong> "We used RAG, retrieval-augmented generation."</li>
          <li><strong>Announce pauses.</strong> "Let me think for a moment." Otherwise a long silence may count as the end of your answer.</li>
          <li><strong>Close the answer.</strong> "That was the most important decision in this project."</li>
          <li><strong>Correct misunderstandings at once.</strong> "I think that was misheard. I said PostgreSQL, not MySQL."</li>
        </ul>
        <p>You do not have to speak like a robot, and you should not repeat keywords from the advert in every sentence. Language models look at the meaning. A concrete example that shows a skill is stronger than its name.</p>
        <div class="guide-callout">
          <h4>Before you start</h4>
          <ul>
            <li>Use a headset or a quiet room, and close other programs that use the microphone.</li>
            <li>Test the connection and the browser on the day before.</li>
            <li>Keep the resume you sent and the advert in front of you.</li>
            <li>Find out whom to contact if the system fails.</li>
          </ul>
        </div>
      `,
    },
    {
      id: 'follow-ups',
      title: 'Prepare for follow-up questions',
      html: `
        <p>A conversational system reacts to what you say. Every noun in your answer can become the next question. This is an example:</p>
        <blockquote>
          <p><strong>You:</strong> "I made our search faster with a cache."</p>
          <p><strong>Interviewer:</strong> "How did you decide how long entries stay in the cache?"</p>
          <p><strong>You:</strong> "Prices change once a night, so everything expires at three in the morning. For stock levels that would have been too old, so we did not cache them."</p>
          <p><strong>Interviewer:</strong> "What happened when somebody corrected a price during the day?"</p>
        </blockquote>
        <p>You cannot learn such a conversation by heart. You can take three of your projects and answer these questions for each: Why this way? What was the alternative? What went wrong? How did you know that it worked? What would you change today?</p>
        <p>Mention only technologies you can talk about for two minutes. If a question goes beyond your knowledge, say so and explain how you would find out. There is a separate guide with dialogues for that: <a href="/guides/when-you-do-not-know-the-answer">what to say when you do not know the answer</a>.</p>
      `,
    },
    {
      id: 'using-ai-to-prepare',
      title: 'Using AI tools to prepare, honestly',
      html: `
        <p>AI tools are good training partners. These requests give useful results:</p>
        <ul>
          <li>"Here is a job advert. Which ten questions would you ask, and what would you want to learn from each?"</li>
          <li>"Here is my answer. Which claims would you doubt? Ask me three follow-up questions, one at a time."</li>
          <li>"Explain the difference between optimistic and pessimistic locking. Then ask me to explain it in my own words, and correct me."</li>
        </ul>
        <p>Do not let a tool write your answers. A polished text that is not yours is easy to notice, because it falls apart at the second follow-up. Check technical statements in the official documentation. And do not paste confidential code, customer data or names from your current job into any tool.</p>
        <h3>Hidden help during a real interview</h3>
        <p>There are programs that listen in and show answers on the screen. Leave them alone. It is deception, and an offer obtained that way can be withdrawn. It is also bad for your performance: reading and speaking at the same time creates odd pauses, and you only half hear the question. Finally, you would get a job for which you may not be ready. If you need support, for example because of a disability, ask for it openly beforehand. Many companies can offer more time or another format.</p>
      `,
    },
    {
      id: 'privacy',
      title: 'Questions about your data',
      html: `
        <p>An interview contains personal information, and sometimes your voice and face. You may ask what happens to it:</p>
        <ul>
          <li>Is the conversation recorded? As sound, video or only as text?</li>
          <li>Who sees the recording and the evaluation?</li>
          <li>Does a person make the decision, or at least review it?</li>
          <li>How long is the data kept, and how can I have it deleted?</li>
          <li>Is it used to train models?</li>
        </ul>
        <p>One polite email is enough: "I am looking forward to the interview. Could you please tell me how the recording is used and when it is deleted?" Rules on automated decisions and personal data differ between countries. If something seems wrong to you, a data protection authority or an advice service in your country can tell you what applies.</p>
        <p>The same questions make sense for practice tools. Remove your address and phone number from a resume before you upload it, and read how long results are kept.</p>
      `,
    },
    {
      id: 'training-plan',
      title: 'A training plan for three evenings',
      html: `
        <ol>
          <li><strong>First evening, content.</strong> Choose three projects and write down keywords for the five questions from the section about follow-ups. Say each project aloud in 90 seconds.</li>
          <li><strong>Second evening, conversation.</strong> Take a mock interview by voice. Do not stop when something goes wrong. Afterwards, read the transcript and mark every sentence that says nothing.</li>
          <li><strong>Third evening, repair.</strong> Take the two weakest answers and give them again, with an example and a clear ending. Then test the technology for the real interview.</li>
        </ol>
        <p>Compare the transcripts of the second and third evening. Look for three things: Does the point come in the first two sentences? Is there an example? Can you hear where the answer ends? If you can say yes three times, you are well prepared, whoever asks the questions.</p>
      `,
    },
  ],
};

export default guide;
