import type { QuestionTopic } from '../question.model';

const topic: QuestionTopic = {
  slug: 'hr-screening',
  title: 'Recruiter and HR screening',
  description:
    'Recruiter screening questions with example answers: introduction, motivation, strengths, weaknesses, career gaps, changing jobs, salary and notice period.',
  introduction: `<p>The first call with a recruiter often lasts 20 to 30 minutes. The recruiter checks whether the basic facts fit: experience, motivation, location, working model, start date and salary. They may not test your technical skills in depth, but they often decide whether you meet the hiring team.</p>
<p>Prepare short answers of about one minute. Read the job advert again and mark the three requirements that match you best. Have your notice period, possible start date and salary range ready. Also prepare two questions of your own, for example about the next steps or the reason the position is open.</p>
<p>The example answers below come from fictional candidates. Use them to understand the structure, then write notes with your own facts. Be honest, because details may be compared with your CV or discussed again later. You can keep private matters private. A short, calm and true answer is enough.</p>`,
  questions: [
    {
      id: 'tell-me-about-yourself',
      question: 'Tell me about yourself.',
      level: 'Junior',
      lookingFor: 'Whether you can select the parts of your background that matter for this job.',
      answer: `<p><strong>Example answer:</strong> "I'm a junior data analyst with one and a half years of experience in retail. At the moment I prepare weekly sales reports for 40 shops, mainly with SQL and Power BI. Last year I automated one report that my team had built by hand every Monday, which saved us about three hours a week.</p>
<p>Before that, I studied economics and wrote my final project about customer returns. That is where I noticed that I enjoy finding the reason behind a number.</p>
<p>I'm now looking for a role where I work more closely with product teams. Your advert mentions testing changes in the online shop, and that is the direction I want to grow in."</p>
<p><strong>Why it works:</strong> The answer follows a simple order: present, relevant past, future. It takes about a minute and includes one result that the recruiter can ask about. It ends with a link to the position, so the conversation can continue naturally.</p>
<p>It does not repeat the full CV or include private details such as age or family. If you have no work experience, use a project, an internship or voluntary work.</p>`,
      followUps: [
        'What was the most difficult part of automating that report?',
        'Which tasks in your current role do you enjoy least?',
        'What made you choose this field?',
      ],
    },
    {
      id: 'why-this-company',
      question: 'Why do you want to work for us, and why in this role?',
      level: 'Junior',
      lookingFor: 'Whether your interest is specific and based on a realistic picture of the job.',
      answer: `<p><strong>Example answer:</strong> "Two things interested me. First, the role combines customer support with improving the help articles. In my current job I answer around 30 requests a day, and I started a list of questions that came up repeatedly. I wrote five articles from that list, and I would like to do more of that work.</p>
<p>Second, your software is made for small medical practices. I worked at the reception of a practice for a year, so I know how stressful a full waiting room is when a program does not respond. I tried your public demo and found the appointment view easy to understand. I was less sure how a user would correct a double booking, so I would like to learn how you handle that."</p>
<p><strong>Why it works:</strong> The answer connects facts about the role with things the candidate has already done. The comment about the demo shows real preparation without empty praise.</p>
<p>A sentence such as "you are a leading company" could be sent to anyone. If salary or a short commute also matters to you, that is normal, but it should not be the only reason.</p>`,
      followUps: [
        'What do you think will be the hardest part of this role?',
        'What else would you like to know about our product?',
        'Which other types of roles are you applying for?',
      ],
    },
    {
      id: 'greatest-strength',
      question: 'What is your greatest strength?',
      level: 'Junior',
      lookingFor: 'Whether you know what you do well, can prove it, and see its value for this position.',
      answer: `<p><strong>Example answer:</strong> "I'm good at making unclear tasks clear before work starts. In my current role as an office coordinator, colleagues often send short requests such as 'please organize the training'. I found that we later changed rooms, dates or the number of people.</p>
<p>I made a list of six questions that I ask at the beginning. For our last three training days, I had the final details in the first week, and we did not need to change a booking. Two colleagues now use the same list.</p>
<p>Your advert says that this person will organize events with several departments, so I think this would help from the first month. I know that some tasks are small and don't need all six questions, so I try not to slow people down."</p>
<p><strong>Why it works:</strong> The candidate names one strength, not five. An example proves it, and the last part connects it to the job. The small limit at the end makes the answer more believable.</p>
<p>To find your own strength, think about what colleagues regularly ask you to help with. Then choose the one that matches an important task in the advert.</p>`,
      followUps: [
        'What would your current manager say your strength is?',
        'When has this strength caused a problem?',
        'Can you give me a second example from a different situation?',
      ],
    },
    {
      id: 'greatest-weakness',
      question: 'What is a weakness you are working on?',
      level: 'Junior',
      lookingFor: 'Whether you are honest about your limits and take practical steps to improve.',
      answer: `<p><strong>Example answer:</strong> "I used to wait too long before showing unfinished work. In one project I spent four days on a presentation and then learned that my manager had expected a different focus. Half of it had to be changed.</p>
<p>Now I share a rough outline on the first day and ask one clear question: is this the right direction? I also put a review date in the calendar, because otherwise I would still postpone it. For the last two presentations, the corrections were small.</p>
<p>I still find it uncomfortable to show something incomplete, especially to people I don't know well. But I have seen that it saves time for everyone."</p>
<p><strong>Why it works:</strong> The weakness is real and had a cost, but it does not make the candidate unsuitable for the job. The largest part of the answer is about the change. The candidate also admits that the topic is not completely solved.</p>
<p>Do not present a strength as a weakness, for example "I'm a perfectionist". Also avoid a weakness in a central skill for the role. If the job is mainly bookkeeping, "I often make mistakes with numbers" would raise a fair concern.</p>`,
      followUps: [
        'How do you notice that you are falling back into the old habit?',
        'What feedback did you receive in your last review?',
        'What support from a manager would help you with this?',
      ],
    },
    {
      id: 'gap-in-cv',
      question: 'I see a gap of about a year in your CV. Can you tell me about it?',
      level: 'Mid',
      lookingFor: 'A clear explanation and confidence that you are ready to work now.',
      answer: `<p><strong>Example answer:</strong> "Yes, I stopped working for eleven months to care for a close family member. That situation has ended, and I'm available full time again.</p>
<p>For most of that time I could not work on my professional skills, and I don't want to pretend otherwise. In the last three months I prepared for my return. I updated my knowledge of our accounting software, completed a short course on the new version and helped a local association with its annual accounts.</p>
<p>In my previous job I was responsible for the monthly closing of two companies. I feel confident about that work."</p>
<p><strong>Why it works:</strong> The reason takes one sentence, without private details. The candidate then speaks about the present and gives evidence of being ready. The tone is calm and does not apologize.</p>
<p>The same structure works for travel, study, health or a long job search. You can say "I took time off for a personal reason, which is now resolved" and leave it there. Do not change dates to hide a gap. If the employer discovers it later, the wrong date will be a bigger problem than the gap itself.</p>`,
      followUps: [
        'What has changed in your field during that time?',
        'What kind of start would help you to return successfully?',
        'What are you looking for in your next position?',
      ],
    },
    {
      id: 'why-leaving-current-job',
      question: 'Why do you want to leave your current job?',
      level: 'Mid',
      lookingFor: 'Whether your reason is reasonable and whether this role can actually solve it.',
      answer: `<p><strong>Example answer:</strong> "I have been with my current employer for four years, and I have learned a lot about running online campaigns. In the last year, the company moved most strategy work to an external agency. My role is now mainly checking and publishing content.</p>
<p>I spoke with my manager about it in spring. We found one project where I could plan the budget myself, but there is no permanent role like that in the near future. I understand the decision, but it is not the direction I want to take.</p>
<p>In your position, planning and budget are part of the daily work. That is the main reason I applied. Could you tell me how much of the planning is done inside the team?"</p>
<p><strong>Why it works:</strong> The candidate describes a fact, not a complaint, and has tried to solve the problem first. The reason fits the new job.</p>
<p>If you were dismissed or your position was removed, say so briefly and move on to what you want next. If the real reason is a conflict, stay factual: "We had different expectations about how the team should work."</p>`,
      followUps: [
        'What would have to change for you to stay?',
        'What will you miss about your current job?',
        'How would you react if priorities changed here as well?',
      ],
    },
    {
      id: 'salary-expectation',
      question: 'What are your salary expectations?',
      level: 'Mid',
      lookingFor: 'Whether both sides are in a similar range before they invest more time.',
      answer: `<p><strong>Example answer:</strong> "Based on the responsibilities in the advert and salaries I have seen for similar roles in this region, I'm looking for 62,000 to 68,000 euros gross per year for full-time work. The exact number depends on the complete package, for example bonus, pension contribution and remote work. Does that fit the range you have planned?"</p>
<p>If the recruiter answers that the limit is 60,000, the candidate could say: "That is slightly below my range. I'm still interested, and I would like to understand the role better before I decide. Is there flexibility in other parts of the package?"</p>
<p><strong>Why it works:</strong> The answer is specific, gives a reason and says whether the number is annual and gross. The question at the end turns it into a conversation. The numbers are only an example, not a guide for your market.</p>
<p>Check several salary sources, compare the same location and level, and decide your minimum before the call. The lower end of your range should be an amount you would really accept, because an employer may offer exactly that.</p>
<p>You can also ask for the planned range first. Be ready with your own number anyway.</p>`,
      followUps: [
        'Which parts of the package matter most to you besides salary?',
        'Is there a minimum below which you would not continue?',
        'How did you arrive at that range?',
      ],
    },
    {
      id: 'notice-period-and-counter-offer',
      question: 'When could you start, and what would you do if your current employer made a counter-offer?',
      level: 'Senior',
      lookingFor: 'Whether your start date is reliable and whether your decision to move is serious.',
      answer: `<p><strong>Example answer:</strong> "My contract has a notice period of three months to the end of a month. If I sign in January, I could start on 1 May. I may ask to leave earlier, but I can't promise that, because I lead a team of eight and want to hand over properly. I also have one week of holiday booked in June.</p>
<p>About a counter-offer: my main reason for moving is the kind of responsibility, not only money. I have already discussed a larger role with my director, and the company does not plan one. A higher salary would not change that. I would listen politely, but I don't expect it to change my decision."</p>
<p><strong>Why it works:</strong> The date is calculated, not guessed. The candidate separates what is certain from what is only possible. Mentioning the holiday early avoids a surprise.</p>
<p>Check the notice period in your contract before the call. If an earlier start is important to the employer, offer to ask, but do not agree to a date you cannot keep. It is also wise to wait for a signed contract before you resign, because a friendly phone call is not yet a confirmed job.</p>`,
      followUps: [
        'How would you organize the handover of your team?',
        'Are you in the final stage with any other company?',
        'What do you need from us to make a decision?',
      ],
    },
  ],
  mistakes: [
    'Giving dates, job titles or salary figures that do not match your CV or later statements.',
    'Reading prepared answers word by word, which is easy to hear in a phone call.',
    'Sharing private health or family details because a question about a gap feels uncomfortable.',
    'Naming a salary without saying whether it is annual or monthly, gross or net, full time or part time.',
    'Promising an early start before checking the notice period in the contract.',
    'Ending the call without asking what happens next and when you will hear back.',
  ],
};

export default topic;
