import AxeBuilder from '@axe-core/playwright';
import { expect } from '@playwright/test';
import { password, signUp, test } from './support';

test('visitors are asked to sign in and then continue where they wanted to go', async ({ page }) => {
  const email = await signUp(page);
  await page.goto('/');
  await page.getByRole('button', { name: 'Sign Out' }).click();
  await expect(page.getByRole('link', { name: 'Sign In' })).toBeVisible();

  await page.goto('/start');
  await expect(page).toHaveURL(/\/login\?returnUrl=%2Fstart$/);

  await page.getByLabel('Email').fill(email);
  await page.getByLabel('Password').fill('wrong password');
  await page.getByRole('button', { name: 'Sign In' }).click();
  await expect(page.getByText('The email or password is incorrect.')).toBeVisible();

  await page.getByLabel('Password').fill(password);
  await page.getByRole('button', { name: 'Sign In' }).click();
  await expect(page).toHaveURL(/\/start$/);
});

test('a reload keeps the user signed in and on the page', async ({ page }) => {
  await signUp(page);
  await page.reload();

  await expect(page).toHaveURL(/\/start$/);
  await expect(page.getByText('3 of 3 free interviews')).toBeVisible();
});

test('candidates cannot open the dashboard or the interviews of others', async ({ page }) => {
  await signUp(page);
  await page.goto('/hr-dashboard');
  await expect(page).toHaveURL('/');

  const response = await page.request.get('/api/interviews/active');
  expect(response.status()).toBe(403);
});

test('a file that is not a document is explained', async ({ page }) => {
  await signUp(page);
  const fake = { name: 'resume.pdf', mimeType: 'application/pdf', buffer: Buffer.from('not a pdf') };
  await page.locator('#resumeUpload').setInputFiles(fake);
  await page.locator('#jdUpload').setInputFiles(fake);
  await page.getByRole('button', { name: 'Start interview' }).click();

  await expect(page.getByRole('alert')).toContainText('The resume must be a valid PDF, DOCX or TXT file.');
});

test('an account can be deleted', async ({ page }) => {
  const email = await signUp(page);
  await page.goto('/account');
  await page.getByLabel('Password').fill(password);
  await page.getByRole('button', { name: 'Delete my account' }).click();
  await expect(page).toHaveURL('/');

  const login = await page.request.post('/api/auth/login', { data: { email, password } });
  expect(login.status()).toBe(401);
});

test('unknown addresses are a real 404 with a helpful page', async ({ page }) => {
  const response = await page.goto('/guides/no-such-guide');

  expect(response!.status()).toBe(404);
  await expect(page.getByRole('heading', { level: 1 })).toHaveText('This page does not exist');
});

test.describe('without JavaScript', () => {
  test.use({ javaScriptEnabled: false });

  test('every page of the sitemap is complete, unique and mostly content', async ({ page, request }) => {
    test.slow();
    const sitemap = await (await request.get('/sitemap.xml')).text();
    const paths = [...sitemap.matchAll(/<loc>([^<]+)<\/loc>/g)].map(([, url]) => new URL(url).pathname);
    expect(paths.length).toBeGreaterThan(40);

    const titles = new Set<string>();
    for (const path of paths) {
      const response = await page.goto(path, { waitUntil: 'domcontentloaded' });
      expect(response!.status(), path).toBe(200);
      await expect(page.getByRole('heading', { level: 1 }), path).toBeVisible();
      expect((await page.locator('body').innerText()).split(/\s+/).length, path).toBeGreaterThan(120);
      titles.add(await page.title());
    }
    expect(titles.size).toBe(paths.length);
  });
});

test('the public pages work and are accessible', async ({ page }) => {
  test.slow();
  const errors: string[] = [];
  page.on('pageerror', (error) => errors.push(error.message));
  page.on('console', (message) => message.text().includes('NG0') && errors.push(message.text()));

  for (const path of [
    '/',
    '/guides',
    '/guides/tell-me-about-yourself',
    '/questions',
    '/questions/behavioral',
    '/about',
    '/pricing',
    '/contact',
    '/privacy-policy',
    '/terms',
    '/login',
    '/register',
    '/demo/patterns',
  ]) {
    await page.goto(path);
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
    await page.waitForLoadState('networkidle');
    const { violations } = await new AxeBuilder({ page }).withTags(['wcag2a', 'wcag2aa']).analyze();
    errors.push(...violations.flatMap(({ id, nodes }) => nodes.map((node) => `${path} ${id} ${node.target}`)));
  }

  expect(errors).toEqual([]);
});

test('the table of contents scrolls within the guide', async ({ page }) => {
  await page.goto('/guides');
  await page.locator('.guide-card a').first().click();
  await expect(page).toHaveURL(/\/guides\/.+/);
  const url = page.url();

  await page.locator('.article-sidebar a[href*="#"]').last().click();

  await expect(page).toHaveURL((current) => current.href.startsWith(`${url}#`));
  const target = page.locator(`#${new URL(page.url()).hash.slice(1)}`);
  await expect(target).toBeInViewport();
});
