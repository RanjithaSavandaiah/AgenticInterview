import { expect } from '@playwright/test';
import { readFile } from 'node:fs/promises';
import { answer, messagesFrom, startInterview, test } from './support';

test('a candidate completes an interview and downloads the report', async ({ page }) => {
  await startInterview(page);
  await expect(messagesFrom(page, 'Moderator')).toContainText(
    "Hi Ada, good to meet you! I'm Sofia. We're AI interviewers",
  );

  await answer(page, 'I am a backend developer.');
  await expect(messagesFrom(page, 'Technical Interviewer')).toHaveCount(1);

  await page.locator('.monaco-editor').first().click();
  await page.keyboard.press('ControlOrMeta+A');
  await page.keyboard.type('return 42;');
  await page.getByRole('button', { name: 'Submit code' }).click();
  await expect(messagesFrom(page, 'Candidate').filter({ hasText: 'return 42;' })).toBeVisible();
  await expect(messagesFrom(page, 'Technical Interviewer')).toHaveCount(2);

  await answer(page, 'With a load test.');
  await expect(messagesFrom(page, 'Behavioral Interviewer')).toHaveCount(1);
  await answer(page, 'We talked it through.');

  const result = page.getByRole('dialog', { name: 'Interview completed' });
  await expect(result).toContainText('80/100');

  const download = page.waitForEvent('download');
  await result.getByRole('link', { name: 'Download report' }).click();
  const report = await readFile(await (await download).path());
  expect(report.subarray(0, 5).toString()).toBe('%PDF-');

  await page.reload();
  await expect(page.getByRole('dialog', { name: 'Interview completed' })).toBeVisible();
});

test('a candidate practices with hints and learns from the feedback', async ({ page }) => {
  await startInterview(page, 'Practice');
  await answer(page, 'I am a backend developer, and I basically build payment services.');
  await expect(messagesFrom(page, 'Technical Interviewer')).toHaveCount(1);

  await page.getByRole('button', { name: 'Give me a hint' }).click();
  await expect(messagesFrom(page, 'Candidate').filter({ hasText: 'Could you give me a hint?' })).toBeVisible();
  await expect(messagesFrom(page, 'Technical Interviewer')).toHaveCount(2);

  // Copying is fine while practicing.
  await page.evaluate(() => document.dispatchEvent(new ClipboardEvent('copy')));
  await page.getByRole('button', { name: 'Finish interview' }).click();
  await page.getByRole('link', { name: 'See detailed feedback' }).click();

  await expect(page.getByRole('heading', { level: 1, name: 'Senior Developer' })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'What to practice next' })).toBeVisible();
  await expect(page.getByText('You said "basically" 1 time.')).toBeVisible();
  await page.getByText('A stronger answer').click();
  await expect(page.getByText('Start with the result')).toBeVisible();

  await page.getByRole('link', { name: 'My interviews' }).first().click();
  await expect(page.getByRole('link', { name: 'Senior Developer' })).toBeVisible();
  await expect(page.getByRole('note')).toContainText('deleted after 30 days');

  await page.getByRole('link', { name: 'Senior Developer' }).click();
  page.once('dialog', (dialog) => void dialog.accept());
  await page.getByRole('button', { name: 'Delete interview' }).click();
  await expect(page.getByText('You have not taken an interview yet')).toBeVisible();
});

test('a candidate can finish early', async ({ page }) => {
  await startInterview(page);
  await page.getByRole('button', { name: 'Finish interview' }).click();

  await expect(page.getByRole('dialog', { name: 'Interview completed' })).toBeVisible();
});

test('the third violation ends the interview', async ({ page }) => {
  await startInterview(page);
  await expect(page.getByRole('button', { name: 'Submit code' })).toBeEnabled();
  const violate = () => page.evaluate(() => document.dispatchEvent(new ClipboardEvent('copy')));

  await violate();
  await expect(page.getByRole('status')).toHaveText('Warnings: 1 of 3');
  await violate();
  await expect(page.getByRole('status')).toHaveText('Warnings: 1 of 3');

  for (const expected of ['Warnings: 2 of 3', 'Warnings: 3 of 3']) {
    // Violations within five seconds count as one.
    await page.waitForTimeout(5_100);
    await violate();
    await expect(page.getByRole('status')).toHaveText(expected);
  }

  await expect(page.getByRole('dialog', { name: 'Interview terminated' })).toContainText(
    'Maximum proctoring strikes exceeded.',
  );
});

test('a recruiter follows an interview and terminates it', async ({ page, browser }) => {
  await startInterview(page);

  const recruiter = await (await browser.newContext()).newPage();
  await recruiter.goto('/hr-dashboard');
  await recruiter.getByLabel('Email').fill('recruiter@example.com');
  await recruiter.getByLabel('Password').fill('recruiter password');
  await recruiter.getByRole('button', { name: 'Sign In' }).click();
  await expect(recruiter).toHaveURL(/\/hr-dashboard$/);

  // Other tests run at the same time; the newest interview of the list is not necessarily this one.
  const transcript = recruiter.getByRole('log');
  const answerText = `I maintain service ${Date.now()}.`;
  await answer(page, answerText);
  await expect(async () => {
    for (const session of await recruiter.locator('.session').all()) {
      await session.click();
      await expect(transcript).toContainText('Hi Ada');
      if ((await transcript.textContent())!.includes(answerText)) {
        return;
      }
    }
    await recruiter.getByRole('button', { name: 'Refresh' }).click();
    throw new Error('not listed yet');
  }).toPass();
  await expect(recruiter.locator('.assessment')).toContainText('communicates clearly');

  await answer(page, 'Another live answer.');
  await expect(transcript).toContainText('Another live answer.');

  await recruiter.getByLabel('Reason for termination').fill('The position has been filled.');
  await recruiter.getByRole('button', { name: 'Terminate interview' }).click();

  await expect(page.getByRole('dialog', { name: 'Interview terminated' })).toContainText(
    'The position has been filled.',
  );
  await recruiter.context().close();
});
