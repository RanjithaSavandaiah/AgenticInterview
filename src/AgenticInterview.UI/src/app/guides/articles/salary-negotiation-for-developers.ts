import type { GuideBody } from '../guide.model';

const guide: GuideBody = {
  sections: [
    {
      id: 'research-your-range',
      title: 'Research a realistic range',
      html: `
      <p>You need a number before the first call, because a recruiter may ask on day one. "I am flexible" is not a preparation. It leaves the decision to the other side.</p>
      <p>Plan one hour and collect at least five data points:</p>
      <ul>
        <li><strong>Job adverts with salary ranges</strong> for similar roles in the same country or region.</li>
        <li><strong>Salary websites and surveys.</strong> Check the year, the country, and whether the figure includes bonus and shares. Self-reported data can be wrong, so use several sources.</li>
        <li><strong>Public pay scales</strong>, for example collective agreements or public sector tables, where they exist.</li>
        <li><strong>Recruiters.</strong> You can ask: "What range do you currently see for backend developers with about five years of experience in this area?"</li>
        <li><strong>People you know.</strong> Ask in a way that is easy to answer: "Would you consider 60,000 low, normal or high for this role?"</li>
      </ul>
      <p>Compare like with like. The same title can mean different work, and the same number has a different value in another city, as a freelancer, or with a 35-hour week.</p>
      <p>Rules on pay transparency differ by country, and in some countries by region. In some places employers must publish a range or tell you on request. In others they do not have to. Some places also limit questions about your previous salary. Check a current official source for the place where you would be employed. This article is general information and not legal advice.</p>
    `,
    },
    {
      id: 'three-numbers',
      title: 'Write down three numbers',
      html: `
      <p>Turn the research into three numbers before anyone asks you. Write them on paper, and always note what they include.</p>
      <table>
        <thead><tr><th>Number</th><th>Meaning</th><th>Example, yearly before tax</th></tr></thead>
        <tbody>
          <tr><td>Opening number</td><td>High, but you can explain it with your research and experience</td><td>70,000</td></tr>
          <tr><td>Target</td><td>You would accept gladly</td><td>65,000</td></tr>
          <tr><td>Lower limit</td><td>Below this you decline, unless something else changes</td><td>60,000</td></tr>
        </tbody>
      </table>
      <p>The amounts are only an example. The lower limit is the most important one, because it is hard to calculate calmly during a call. Base it on your costs, your current total pay and your alternatives. Keep it to yourself.</p>
      <h3>Compare complete packages</h3>
      <p>Imagine two offers. Offer A has a salary of 62,000 plus a target bonus of 10 percent. Offer B has 66,000 and no bonus. If the bonus is paid in full, A gives you 68,200. If only half is paid, it is 65,100, which is less than B. So ask: "How much of the target bonus was paid in the last three years?"</p>
      <p>Do the same with holidays, pension payments, travel costs and working hours. Shares in a private company are uncertain. Ask how they are valued, when they become yours and what happens if you leave. For the decision itself, check whether you could live with the offer if the shares were worth nothing.</p>
    `,
    },
    {
      id: 'when-to-name-a-number',
      title: 'When to name a number',
      html: `
      <p>There is no rule that fits every case. It depends on how much you know.</p>
      <ul>
        <li><strong>The advert shows a range:</strong> Refer to it. "I have seen the range of 60,000 to 75,000. With my experience in payment systems, I see myself in the upper part."</li>
        <li><strong>You do not know the range:</strong> Ask first. "Which range have you planned for this position?"</li>
        <li><strong>They insist and your research is good:</strong> Name a number with its conditions. "Based on what I know so far, I am looking for around 70,000 a year for a full-time position. I would like to look at the complete package."</li>
        <li><strong>Your research is weak:</strong> Ask for a little time. "I would like to understand the responsibilities better before I give you a number. Can we talk about it after the technical interview?"</li>
      </ul>
      <p>Asking for the range early protects both sides. If the maximum is far below your limit, you can end the process politely after ten minutes.</p>
      <p>Be careful with a range of your own. If you say "60,000 to 70,000", the other side may hear 60,000. Use a range only if you would be happy with its lower end.</p>
      <p>The strongest moment for details is after the company has decided that it wants you and before you have accepted. Up to that point, keep the subject short and return to the role.</p>
    `,
    },
    {
      id: 'sentences-for-typical-situations',
      title: 'Sentences for typical situations',
      html: `
      <p>Prepare these sentences in your own words and say them aloud a few times. After the sentence with the number, stop talking. A pause is not a no.</p>
      <h3>"What do you earn at the moment?"</h3>
      <p>"I would prefer to talk about this role. For the tasks we discussed, I am looking for around 70,000." Do not give a false figure. It can damage trust and may cause problems later.</p>
      <h3>The offer is lower than you expected</h3>
      <p>"Thank you for the offer. I would like to work with the team. The base salary is lower than I expected for a role with on-call duty and technical lead tasks. Would 68,000 be possible?"</p>
      <h3>"That is above our budget."</h3>
      <p>"Thank you for telling me. How far can you go? And if the base salary is fixed, which other parts of the package can we look at?"</p>
      <h3>You have another offer</h3>
      <p>"I have a written offer of 67,000 from another company and need to answer by Friday. Your role interests me more because of the product. If you can offer 67,000, I am ready to accept." Say this only if every part is true.</p>
      <h3>They want an answer now</h3>
      <p>"I am happy about the offer, and I want to read it carefully. I will give you my answer by Thursday at noon."</p>
      <h3>You want a raise in your current job</h3>
      <p>"Since last spring I have been responsible for the deployment pipeline and for two new colleagues. I would like my salary to reflect this. I am thinking of 66,000. What would you need from me to decide?"</p>
      <p>The pattern is always the same: a friendly start, one or two reasons connected to the work, one number, one question. Rent or a colleague's salary is a weak reason, because it says nothing about the value of your work.</p>
    `,
    },
    {
      id: 'negotiate-other-things',
      title: 'Negotiate more than the salary',
      html: `
      <p>Sometimes the base salary is really fixed, for example by a pay scale. Then ask for something that costs the company less or comes from another budget. Choose one or two points that matter to you. A list of eight requests is hard to process.</p>
      <table>
        <thead><tr><th>Topic</th><th>How to ask</th></tr></thead>
        <tbody>
          <tr><td>Holiday</td><td>"Could we agree on five additional days of paid holiday?"</td></tr>
          <tr><td>Working hours</td><td>"Would a week of 36 hours be possible at the same salary?"</td></tr>
          <tr><td>Remote work</td><td>"Can we write three remote days a week into the contract?"</td></tr>
          <tr><td>Training</td><td>"Could we agree on one conference and five learning days a year?"</td></tr>
          <tr><td>One-time payment</td><td>"I would lose my yearly bonus if I leave now. Could a signing bonus cover that?"</td></tr>
          <tr><td>Job level</td><td>"The tasks sound like the senior level. Can we look at the criteria together?"</td></tr>
          <tr><td>Later review</td><td>"Can we agree on a salary review after six months, with written goals?"</td></tr>
          <tr><td>Start date</td><td>"I would like to start on 1 March instead of 1 February."</td></tr>
        </tbody>
      </table>
      <p>Calculate what a point is worth. At 62,000 a year and about 260 paid working days, one day is worth roughly 238. Five extra days of holiday are therefore worth about 1,190 a year.</p>
      <p>A review after six months is useful only if it is concrete. "We will look at it later" is friendly, but it is not an agreement. Ask who decides, on which date, and by which goals.</p>
    `,
    },
    {
      id: 'get-it-in-writing',
      title: 'Get it in writing and compare calmly',
      html: `
      <p>After a call, send a short summary on the same day:</p>
      <blockquote><p>"Thank you for the good conversation. As I understood it, we agreed on a base salary of 66,000 a year, 30 days of holiday, two remote days per week and a start on 1 March. Please let me know if I have missed anything. I look forward to the written offer."</p></blockquote>
      <p>Read the contract before you resign from your current job. Check these points:</p>
      <ul>
        <li>Base salary, number of payments per year and conditions for the bonus</li>
        <li>Working hours and how overtime is handled</li>
        <li>On-call duty and payment for it</li>
        <li>Probation period and notice period</li>
        <li>Place of work and remote days</li>
        <li>Rules about side projects, inventions and work for competitors</li>
        <li>Training costs or bonuses that you must pay back if you leave</li>
      </ul>
      <p>If a point is unclear, ask: "Could you explain what this paragraph means in practice?" For important legal questions, speak to a lawyer, a trade union or an official advice service in your country.</p>
      <p>When you compare two offers, include what you learned about the daily work. Your answers from <a href="/guides/questions-to-ask-your-interviewer">the questions you asked in the interview</a> belong in the same table as the salary.</p>
    `,
    },
    {
      id: 'how-to-decline',
      title: 'How to decline and stay on good terms',
      html: `
      <p>Decline as soon as you are sure. The company can then contact another candidate. A short message is enough, and you do not have to give a detailed reason.</p>
      <h3>The salary does not fit</h3>
      <blockquote><p>"Thank you for the offer and for the time you all took. I have thought about it carefully and will not accept, because the salary is too far from what I need. I enjoyed the conversation with the team. If a suitable role with a different range opens later, I would be glad to hear from you."</p></blockquote>
      <h3>You choose another company</h3>
      <blockquote><p>"Thank you for the offer. I have decided to accept a role that fits my current plans better. I appreciated the open discussion about your architecture, and I wish you success with the search."</p></blockquote>
      <p>Expect one more question: "What would we have to change?" Decide beforehand whether such a change exists. If yes, name it exactly: "With a base salary of 68,000 I would accept today." If no, say: "Thank you, but my decision is final."</p>
      <p>Once you have accepted an offer, do not use it to collect higher ones. If something serious changes, tell the company quickly and check what your contract says.</p>
      <div class="guide-callout"><h4>Before the call</h4><ul>
        <li>Three numbers on paper, with the date of your research</li>
        <li>Two reasons based on your work</li>
        <li>One alternative to a higher base salary</li>
        <li>One sentence to ask for time</li>
      </ul></div>
    `,
    },
  ],
};

export default guide;
