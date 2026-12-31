import type { QuestionTopic } from '../question.model';

const topic: QuestionTopic = {
  slug: 'devops-cloud',
  title: 'DevOps and cloud',
  description:
    'DevOps and cloud interview questions with worked answers on CI/CD, containers, Kubernetes, infrastructure as code, safe releases, secrets, SLOs and recovery.',
  introduction: `<p>DevOps interviews test whether you can deliver changes safely and keep a service running. Most include a practical situation: a deployment failed, a container restarts, or an alert wakes you at night. The interviewer wants to hear your order of steps, not a list of tools.</p>
<p>Junior candidates should be able to explain a pipeline, a container and basic cloud services. Mid-level candidates are asked to find faults and choose a release method. Senior candidates discuss reliability targets, recovery, access control and cost.</p>
<p>To prepare, take a small application and run it completely: build it in a pipeline, deploy it with code, add monitoring, break it on purpose and restore it. Write down what surprised you. That gives you real examples.</p>
<p>If the company uses another cloud provider, explain the general idea and name the service you know. The principles transfer well, and it is better to say honestly which details you would look up.</p>`,
  questions: [
    {
      id: 'continuous-integration-delivery-deployment',
      question: 'What is the difference between continuous integration, continuous delivery and continuous deployment?',
      level: 'Junior',
      lookingFor: 'Whether you see a pipeline as a way to reduce risk, not only as an automation tool.',
      answer: `<p>Continuous integration means that developers merge small changes often, and each change is built and tested automatically. Continuous delivery means that the main branch is always ready for release, but a person decides when to release. Continuous deployment removes that decision: every change that passes all checks goes to production.</p>
<p>The purpose is to find problems while the change is still small. If ten small changes are released one by one, it is easy to see which one caused an error. If they are released together after a month, the search takes much longer.</p>
<p>For a web shop, a pipeline could compile the code, run unit tests, build one container image, deploy it to a test environment and run a few checks of the login and checkout. The same image then goes to production. We don't build it again, because a second build could contain different dependencies.</p>
<p>Continuous deployment needs reliable tests, monitoring and a quick way back. Without them, it only delivers errors faster. For a regulated product or a mobile app with a store review, continuous delivery with a planned release may fit better.</p>`,
      followUps: [
        'Which checks would you run first in a pipeline, and why?',
        'What would you do about a test that sometimes fails without a real error?',
        'How can you deploy code before the feature is ready for users?',
      ],
    },
    {
      id: 'container-versus-virtual-machine',
      question:
        'How is a container different from a virtual machine, and when would you still choose a virtual machine?',
      level: 'Junior',
      lookingFor: 'Whether you understand the isolation model and its practical consequences.',
      answer: `<p>A virtual machine includes a complete operating system with its own kernel. It runs on virtual hardware provided by a hypervisor. A container is a group of isolated processes that share the kernel of the host. The image contains the application and its libraries, but not a separate kernel.</p>
<p>Because of this, containers usually start faster and use less memory. They also package the dependencies. A Python service with exactly the right library versions behaves the same on my laptop and in the test environment, as long as the processor architecture and configuration also fit.</p>
<p>The shared kernel is also the main limit. Isolation is normally weaker than between virtual machines, so I would be careful about running untrusted code from different customers on one host. A Linux container also needs a Linux kernel. On Windows or macOS, tools such as Docker Desktop run one in a small virtual machine.</p>
<p>I would choose a virtual machine for software that needs its own kernel settings, for older applications that expect a full server, or for stronger separation. In practice we often combine both: the containers run on virtual machines in the cloud.</p>`,
      followUps: [
        'What happens to files written inside a container when it is replaced?',
        'How would you make a container image smaller and safer?',
        'Why should the process in a container not run as root?',
      ],
    },
    {
      id: 'kubernetes-pod-keeps-restarting',
      question: 'After a deployment, a Kubernetes pod keeps restarting. How do you find the cause?',
      level: 'Mid',
      lookingFor: 'Whether you investigate in a clear order and protect users before looking for the root cause.',
      answer: `<p>I first check whether users are affected. If the new version causes errors, I roll back and investigate afterwards. If the old pods still serve traffic, I have time to look.</p>
<pre><code>kubectl get pods
kubectl describe pod &lt;name&gt;
kubectl logs &lt;name&gt; --previous</code></pre>
<p><code>describe</code> shows events, the last exit code and failed probes. The <code>--previous</code> option is important, because it shows the logs of the container that stopped, not the one that has just started.</p>
<p>Then I follow the evidence:</p>
<ul>
<li>An exception at startup often means a missing setting, secret or database permission.</li>
<li>The reason <code>OOMKilled</code> means that the container exceeded its memory limit. I check for a leak before I raise the limit.</li>
<li>A failed liveness probe means that Kubernetes restarted it. Maybe the application only needs more time to start, so a startup probe would help.</li>
</ul>
<p>For example, if the liveness probe checks the database, a short database outage can restart all healthy pods and make things worse. I would move such a check to the readiness probe, if it is needed at all. After the fix, I would add a check to the pipeline so the same mistake is found earlier.</p>`,
      followUps: [
        'What is the difference between a readiness probe and a liveness probe?',
        'What would you check if the pod stays in the Pending state instead?',
        'How would you debug an image that contains no shell?',
      ],
    },
    {
      id: 'infrastructure-as-code-drift',
      question:
        'Someone changed a cloud resource by hand, although you use infrastructure as code. How do you handle it?',
      level: 'Mid',
      lookingFor: 'Whether you treat code as the source of truth but avoid damaging production.',
      answer: `<p>I find out why the change was made before I overwrite it. The difference between the code and the real environment is called drift. An automatic correction could remove an emergency fix that keeps production alive.</p>
<p>With Terraform, <code>terraform plan</code> compares the configuration and state with the real resources and shows what it would change. Suppose a colleague increased the size of a database during an incident. The plan now wants to make it smaller again. I would talk to the colleague and look at the audit log of the cloud account.</p>
<p>If the change is right, I add it to the code, get a review and check that the new plan shows no difference. If it is wrong, I apply the code at a suitable time. I read the plan carefully, because some changes replace a resource instead of updating it.</p>
<p>To reduce future drift, I would run a plan on a schedule and send differences to the team. Most people should have read-only access to production. We still need a documented emergency access, because a pipeline can also fail during an incident. The rule is then that each manual change is brought back into code the next day.</p>`,
      followUps: [
        'Where would you store the Terraform state, and how would you protect it?',
        'How would you bring an existing resource under Terraform control?',
        'How do you review a plan with several hundred changes?',
      ],
    },
    {
      id: 'rolling-blue-green-canary',
      question: 'How would you choose between a rolling, a blue-green and a canary release?',
      level: 'Mid',
      lookingFor: 'Whether you match the release method to risk, cost and the ability to go back.',
      answer: `<p>I choose based on how much damage a bad version could cause and how quickly we need to go back.</p>
<table>
<thead><tr><th>Method</th><th>How it works</th><th>Main limit</th></tr></thead>
<tbody>
<tr><td>Rolling</td><td>Replace instances step by step</td><td>Going back also takes time</td></tr>
<tr><td>Blue-green</td><td>Prepare a second environment, then switch traffic</td><td>Needs extra capacity</td></tr>
<tr><td>Canary</td><td>Send a small share of traffic to the new version first</td><td>Needs good measurements and enough traffic</td></tr>
</tbody>
</table>
<p>For an internal tool, rolling is normally enough. For a payment service, I would use a canary: first 5 percent of requests, then more if error rate and response time stay close to the old version. With only a few requests per hour, 5 percent tells us almost nothing, so blue-green would be more useful.</p>
<p>The database is the difficult part in all three. Old and new versions may run at the same time. To rename a column, I first add the new one and write to both. Then I copy old data and move the reads. I remove the old column in a later release. If we delete it immediately, switching traffic back will not repair the application.</p>`,
      followUps: [
        'Which measurements would stop a canary release automatically?',
        'How do feature flags change your choice?',
        'What happens to user sessions during a blue-green switch?',
      ],
    },
    {
      id: 'secrets-in-a-pipeline',
      question: 'How should a build pipeline get access to the cloud and to application secrets?',
      level: 'Mid',
      lookingFor: 'Whether you limit long-lived credentials and know how to respond when one leaks.',
      answer: `<p>For cloud access, I would use short-lived credentials through OpenID Connect if the pipeline and cloud provider support it. GitHub Actions, for example, can request a token that identifies the repository and branch. The cloud checks it and returns temporary access for one role.</p>
<p>That role gets only the permissions it needs. A job that uploads files to one storage bucket should not be able to change users. The trust rule should also accept only the correct repository and, for production, a protected branch or environment.</p>
<p>Application passwords and API keys belong in a secret manager. The application reads them at runtime with its own identity. They should not be in the repository or in a container image, because old commits and image layers keep them even after someone deletes the file.</p>
<p>If a key was committed, I replace and disable it first. Removing it from Git history comes later, since someone may already have copied it. Then I check the access logs.</p>
<p>Masking secrets in logs helps, but it is not complete protection. A build script can still send a value elsewhere, so code from unknown contributors must not run with production access.</p>`,
      followUps: [
        'How would you rotate a database password without downtime?',
        'What risk comes from third-party actions or plugins in a pipeline?',
        'How would you find secrets that are already in old commits?',
      ],
    },
    {
      id: 'slo-and-error-budget',
      question: 'How would you define a reliability target for a service and use it in daily work?',
      level: 'Senior',
      lookingFor: 'Whether you connect technical measurements to users and to decisions about priorities.',
      answer: `<p>I start with what users notice, then choose a measurement, a target and a rule for what happens when we miss it.</p>
<p>For an online checkout, the measurement could be the share of valid requests that succeed within one second. This is a service level indicator. The target, or SLO, could be 99.9 percent over 30 days. The remaining 0.1 percent is the error budget. If the service were completely down, that would be about 43 minutes in 30 days.</p>
<p>The budget helps with decisions. If much of it is left, we can release often and try riskier changes. If it is nearly used, we give more time to reliability work. Product and engineering must agree on this rule before the first bad week, otherwise it will be ignored.</p>
<p>I would also use it for alerts. A page at night should mean that we are using the budget quickly and a person must act. High CPU alone can be a note for the next day, because users may not feel it.</p>
<p>A higher target is not always better. I would measure current performance first, and I would not promise more than our critical dependencies allow without a fallback.</p>`,
      followUps: [
        'How is an SLO different from an SLA?',
        'What would you do if the budget is used up by a failing cloud provider?',
        'How would you set a target for a service with very little traffic?',
      ],
    },
    {
      id: 'disaster-recovery-plan',
      question: 'How would you plan recovery if an entire cloud region became unavailable?',
      level: 'Senior',
      lookingFor: 'Whether you derive the solution from business limits and prove that recovery works.',
      answer: `<p>I would first agree on two limits for each service. The recovery time objective, or RTO, says how long it may be unavailable. The recovery point objective, or RPO, says how much recent data we may lose, measured in time. These numbers decide the architecture and the cost.</p>
<p>An internal reporting tool might accept one day for both. Then backups in another region plus infrastructure code can be enough. An order system with an RTO of 30 minutes and an RPO of one minute needs a database replica and a prepared environment in the second region.</p>
<p>Running fully in two regions can reduce the outage further. But it costs more, and simultaneous writes create conflicts. I would only choose it when the business loss justifies it.</p>
<p>Replication is not a backup. If someone deletes a table by mistake, the deletion is copied too. We also need backups that let us return to an earlier point, protected by separate permissions.</p>
<p>The plan must include DNS, secrets, container images, quotas and the person who decides to switch. I would test a restore regularly and practice the full switch, including the way back.</p>`,
      followUps: [
        'How would you avoid both regions accepting writes after a network problem?',
        'Which dependencies are often forgotten in such a plan?',
        'How would you explain the cost to a manager who sees no immediate benefit?',
      ],
    },
  ],
  mistakes: [
    'Listing tools from your CV without explaining a decision you made with them.',
    'Searching for the root cause for a long time while users still see errors, instead of rolling back first.',
    'Restarting a service or raising a memory limit and calling the problem solved.',
    'Claiming that backups exist without saying when a restore was last tested.',
    'Giving a pipeline administrator rights because it is easier than defining the needed permissions.',
    'Choosing Kubernetes for a small service without mentioning the work needed to operate it.',
  ],
};

export default topic;
