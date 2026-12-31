// Runs the real API with an empty database and the offline model, serving the production build of the UI.
import { execFileSync, spawn } from 'node:child_process';
import { existsSync, mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';

const recruiter = { email: 'recruiter@example.com', password: 'recruiter password', displayName: 'Grace' };
const port = Number(process.env.PORT);
const setupPort = port + 1;
const project = resolve(import.meta.dirname, '../../AgenticInterview.Api');
const localSdk = resolve(import.meta.dirname, '../../../.dotnet');
const dotnet = existsSync(localSdk) ? join(localSdk, 'dotnet') : 'dotnet';
const data = mkdtempSync(join(tmpdir(), 'interview-e2e-'));

const env = {
  ...process.env,
  ASPNETCORE_ENVIRONMENT: 'E2E',
  ASPNETCORE_WEBROOT: resolve(import.meta.dirname, '../dist/agentic-interview.ui/browser'),
  ConnectionStrings__DefaultConnection: `Data Source=${join(data, 'app.db')}`,
  ConnectionStrings__VectorDbConnection: `Data Source=${join(data, 'vectors.db')}`,
  AI__Mode: 'Offline',
  Interview__TechnicalQuestions: '2',
  Interview__BehavioralQuestions: '1',
  RateLimiting__RequestsPerMinute: '10000',
  RateLimiting__LoginAttemptsPerMinute: '10000',
  RateLimiting__DemosPerMinute: '10000',
  Demo__ThinkingTime: process.env.DEMO_THINKING_TIME ?? '00:00:00.050',
  Access__RecruiterEmails__0: recruiter.email,
};

execFileSync(dotnet, ['build', project, '-c', 'Release', '-v', 'q', '--nologo'], { stdio: 'inherit' });

const start = (listenOn) =>
  spawn(dotnet, [join(project, 'bin/Release/net11.0/AgenticInterview.Api.dll')], {
    cwd: project,
    env: { ...env, PORT: String(listenOn) },
    stdio: 'inherit',
  });

async function register() {
  for (;;) {
    try {
      return await fetch(`http://localhost:${setupPort}/api/auth/register`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(recruiter),
      });
    } catch {
      await new Promise((retry) => setTimeout(retry, 250));
    }
  }
}

// The recruiter role is only given to accounts that exist when the application starts. The first run uses another
// port, because Playwright begins as soon as the real one answers.
const firstRun = start(setupPort);
await register();
const stopped = new Promise((exited) => firstRun.once('exit', exited));
firstRun.kill();
await stopped;

const server = start(port);
for (const signal of ['SIGINT', 'SIGTERM']) {
  process.on(signal, () => server.kill());
}
server.once('exit', (code) => process.exit(code ?? 0));
