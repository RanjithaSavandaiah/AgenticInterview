import { devices, expect } from '@playwright/test';
import { answer, startInterview, test } from './support';

test('the live demo shows a complete interview from the inside', async ({ page }) => {
  await page.goto('/demo/live');
  await page.getByRole('button', { name: 'Play the interview' }).click();

  await expect(page.getByRole('status')).toContainText('Finished');
  const conversation = page.getByRole('region', { name: 'Conversation' });
  await expect(conversation.getByRole('article')).toHaveCount(12);
  await expect(conversation.getByText('Kafka only guarantees the order within a partition')).toBeVisible();
  await expect(page.getByRole('region', { name: 'Resume search' }).getByRole('listitem').first()).toContainText(
    'outbox',
  );
  await expect(page.getByRole('region', { name: 'Notes for recruiters' })).toContainText('82');

  await page.getByRole('button', { name: 'search_candidate_resume' }).click();
  await expect(page.getByRole('region', { name: 'Span details' })).toContainText('gen_ai.tool.name');
});

test('the demo can be presented with the keyboard', async ({ page }) => {
  await page.goto('/demo');
  const heading = page.getByRole('heading', { level: 1 });
  await expect(heading).toHaveText('Overview');
  // The page is readable before it reacts to keys.
  await page.waitForLoadState('networkidle');

  const chapters = await page.getByRole('navigation', { name: 'Chapters' }).getByRole('link').allTextContents();
  for (const chapter of chapters.slice(1)) {
    await page.keyboard.press('ArrowRight');
    await expect(heading).toHaveText(chapter);
  }
});

test.describe('on a phone', () => {
  const { viewport, userAgent, isMobile, hasTouch } = devices['Pixel 7'];
  test.use({ viewport, userAgent, isMobile, hasTouch });

  const expectNoSidewaysScrolling = async (page: Parameters<typeof startInterview>[0]) =>
    expect(await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth)).toBe(
      0,
    );

  test('every public page fits and the menu leads to the demo', async ({ page }) => {
    for (const path of [
      '/',
      '/guides',
      '/about',
      '/pricing',
      '/contact',
      '/login',
      '/register',
      '/demo/live',
      '/demo/responsive',
    ]) {
      await page.goto(path);
      await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
      await expectNoSidewaysScrolling(page);
    }

    await page.goto('/about');
    await page.getByRole('button', { name: 'Menu' }).click();
    await page.getByRole('navigation', { name: 'Main' }).getByRole('link', { name: 'Demo' }).click();
    await expect(page).toHaveURL(/\/demo\/overview$/);
  });

  test('an interview can be taken', async ({ page }) => {
    await startInterview(page, 'Practice');
    await answer(page, 'I am a backend developer.');
    await expectNoSidewaysScrolling(page);
  });
});
