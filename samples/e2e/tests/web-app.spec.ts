import type { Page } from '@playwright/test';
import { identityServerUrl, webAppUrl } from '../settings.ts';
import { expect, revoke, signIn, test } from './fixtures.ts';

async function openSession(page: Page): Promise<void> {
  await page.goto(webAppUrl);
  await page.getByRole('link', { name: 'Sign in', exact: true }).click();
  await signIn(page);
  await expect(page.getByRole('heading', { name: 'Allow C# web app?' })).toBeVisible();
  await page.getByRole('button', { name: 'Allow', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Hello, Alice Smith' })).toBeVisible();
}

test('signs in, calls the API and refreshes the token until the grant is revoked', async ({ page, grants }) => {
  await openSession(page);
  await expect(page.getByText('web-app', { exact: true })).toBeVisible();

  expect(await grants.distinct('Type', { ClientId: 'web-app', SubjectId: '1' })).toEqual(['refresh_token']);

  const expiresAt: string = await page.getByTestId('expires-at').innerText();
  await page.getByRole('button', { name: 'Refresh token' }).click();
  await expect(page.getByRole('status')).toHaveText('The access token was refreshed.');
  await expect(page.getByTestId('expires-at')).not.toHaveText(expiresAt);

  await revoke(page, 'web-app');
  expect(await grants.countDocuments({ ClientId: 'web-app' })).toBe(0);

  await page.goto(`${webAppUrl}/Session`);
  await page.getByRole('button', { name: 'Refresh token' }).click();
  await expect(page.getByRole('alert')).toContainText('invalid_grant');
});

test('signs out of the app and the identity server', async ({ page, grants }) => {
  await openSession(page);
  await page.getByRole('button', { name: 'Sign out' }).click();
  await expect(page).toHaveURL(`${webAppUrl}/`);
  await expect(page.getByRole('link', { name: 'Sign in', exact: true })).toBeVisible();
  expect(await grants.countDocuments({ ClientId: 'web-app' })).toBe(0);

  await page.goto(`${identityServerUrl}/Grants`);
  await expect(page.getByLabel('Username')).toBeVisible();
});

test('signs out when the user signs out of the identity server', async ({ page }) => {
  await openSession(page);
  await page.goto(`${identityServerUrl}/Account/Logout`);
  await page.getByRole('main').getByRole('button', { name: 'Sign out' }).click();
  await expect(page).toHaveURL(`${identityServerUrl}/`);

  await page.goto(webAppUrl);
  await expect(page.getByRole('link', { name: 'Sign in', exact: true })).toBeVisible();
});

test('returns to the app when the user refuses consent', async ({ page, grants }) => {
  await page.goto(`${webAppUrl}/Session`);
  await signIn(page);
  await page.getByRole('button', { name: "Don't allow" }).click();
  await expect(page.getByRole('alert')).toHaveText("You didn't allow access, so you are not signed in.");
  expect(await grants.countDocuments({})).toBe(0);
});

test('returns to the app when the user cancels the login', async ({ page }) => {
  await page.goto(`${webAppUrl}/Session`);
  await page.getByRole('button', { name: 'Cancel' }).click();
  await expect(page).toHaveURL(`${webAppUrl}/?denied=true`);
});
