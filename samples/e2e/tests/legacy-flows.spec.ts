import { browserAppUrl, webAppUrl } from '../settings.ts';
import { expect, signIn, test } from './fixtures.ts';

test('hybrid flow: signs in, refreshes and signs out with its own client', async ({ page, grants }) => {
  await page.goto(webAppUrl);
  await page.getByRole('link', { name: 'Sign in with the hybrid flow' }).click();
  await signIn(page);
  await expect(page.getByRole('heading', { name: 'Hello, Alice Smith' })).toBeVisible();
  await expect(page.getByText('web-app-hybrid', { exact: true })).toBeVisible();

  await page.getByRole('button', { name: 'Refresh token' }).click();
  await expect(page.getByRole('status')).toHaveText('The access token was refreshed.');

  await page.getByRole('button', { name: 'Sign out' }).click();
  await expect(page).toHaveURL(`${webAppUrl}/`);
  await expect(page.getByRole('link', { name: 'Sign in', exact: true })).toBeVisible();
  expect(await grants.countDocuments({ ClientId: 'web-app-hybrid' })).toBe(0);
});

test('implicit flow: calls the API and remembers the consent', async ({ page, grants }) => {
  await page.goto(`${browserAppUrl}/legacy-implicit.html`);
  await page.getByRole('button', { name: 'Get a token with the implicit flow' }).click();
  await signIn(page);
  await page.getByRole('button', { name: 'Allow', exact: true }).click();
  await expect(page.getByText('browser-app-implicit', { exact: true })).toBeVisible();
  await expect(page).toHaveURL(`${browserAppUrl}/legacy-implicit.html`); // without the token
  expect(await grants.distinct('Type', { ClientId: 'browser-app-implicit' })).toEqual(['user_consent']);

  await page.reload();
  await expect(page.getByText('browser-app-implicit', { exact: true })).toHaveCount(0);
  await page.getByRole('button', { name: 'Get a token with the implicit flow' }).click();
  await expect(page.getByText('browser-app-implicit', { exact: true })).toBeVisible(); // no login or consent page
});

test('implicit flow: rejects a token that it did not ask for', async ({ page }) => {
  await page.goto(`${browserAppUrl}/legacy-implicit.html#access_token=planted&expires_in=300&state=guess`);
  await expect(page.getByRole('alert')).toContainText('state_mismatch');
});
