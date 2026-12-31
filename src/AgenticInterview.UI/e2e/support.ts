import { Page, test as base, expect } from '@playwright/test';

type Conditions = 'Practice' | 'Exam';
import { randomUUID } from 'node:crypto';

/** Every test runs without the internet, because fonts and ads would make it slow and unpredictable. */
export const test = base.extend({
  context: async ({ context }, use) => {
    await context.route(
      (url) => url.hostname !== 'localhost',
      (route) => route.abort(),
    );
    await use(context);
  },
});

export const password = 'correct horse battery';

export async function signUp(page: Page): Promise<string> {
  const email = `${randomUUID()}@example.com`;
  await page.goto('/register');
  await page.getByLabel('Display Name').fill('Ada Lovelace');
  await page.getByLabel('Email').fill(email);
  await page.getByLabel('Password').fill(password);
  await page.getByRole('button', { name: 'Create Free Account' }).click();
  await expect(page).toHaveURL(/\/start$/);
  return email;
}

export async function uploadDocuments(page: Page, conditions: Conditions = 'Exam'): Promise<void> {
  const file = (name: string, content: string) => ({ name, mimeType: 'text/plain', buffer: Buffer.from(content) });
  await page.locator('#resumeUpload').setInputFiles(file('resume.txt', 'Ten years of C# and distributed systems.'));
  await page.locator('#jdUpload').setInputFiles(file('Senior Developer.txt', 'We build payment services with .NET.'));
  await page.getByLabel('Conditions').selectOption(conditions);
  await page.getByRole('button', { name: 'Start interview' }).click();
  await expect(page).toHaveURL(/\/interview\//);
}

/** Registers, uploads the documents and enters the room. Returns once the interviewer has said hello. */
export async function startInterview(page: Page, conditions: Conditions = 'Exam'): Promise<void> {
  await signUp(page);
  await uploadDocuments(page, conditions);
  if (conditions === 'Exam') {
    await page.getByRole('button', { name: 'Allow Access' }).click();
  }
  await page.getByRole('button', { name: 'Start Interview' }).click();
  await expect(messagesFrom(page, 'Moderator')).toHaveCount(1);
}

export const messagesFrom = (page: Page, speaker: string) =>
  page.locator('.message').filter({ has: page.locator('.sender', { hasText: speaker }) });

export async function answer(page: Page, text: string): Promise<void> {
  await page.getByLabel('Your answer').fill(text);
  await page.getByRole('button', { name: 'Send' }).click();
  await expect(messagesFrom(page, 'Candidate').filter({ hasText: text })).toBeVisible();
}
