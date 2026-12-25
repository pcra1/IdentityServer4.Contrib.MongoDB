import type { Page } from '@playwright/test';
import type { Document, WithId } from 'mongodb';
import { apiUrl, browserAppUrl, identityServerUrl } from '../settings.ts';
import { expect, revoke, signIn, test } from './fixtures.ts';

async function openSession(page: Page): Promise<void> {
  await page.goto(browserAppUrl);
  await page.getByRole('button', { name: 'Sign in' }).click();
  await signIn(page, 'bob');
  await expect(page.getByRole('heading', { name: 'Hello, Bob Smith' })).toBeVisible();
}

test('signs in, calls the API and refreshes the token until the grant is revoked', async ({ page, grants }) => {
  await openSession(page);
  await expect(page).toHaveURL(`${browserAppUrl}/`);
  await expect(page.getByText('browser-app', { exact: true })).toBeVisible();

  const [first]: WithId<Document>[] = await grants.find({ Type: 'refresh_token' }).toArray();
  await page.getByRole('button', { name: 'Refresh token' }).click();
  await expect(page.getByRole('status')).toHaveText('The access token was refreshed.');

  // The refresh stored a new token in place of the first one.
  const [latest]: WithId<Document>[] = await grants
    .find({ Type: 'refresh_token', ConsumedTime: null })
    .toArray();
  expect(latest.Key).not.toBe(first.Key);

  await revoke(page, 'browser-app');
  await page.goto(browserAppUrl);
  await page.getByRole('button', { name: 'Refresh token' }).click();
  await expect(page.getByRole('alert')).toContainText('invalid_grant');
});

test('signing out ends the refresh token', async ({ page, grants }) => {
  await openSession(page);
  expect(await grants.countDocuments({ ClientId: 'browser-app' })).toBe(1);

  await page.getByRole('button', { name: 'Sign out' }).click();
  await expect(page.getByRole('button', { name: 'Sign in' })).toBeVisible();
  expect(await grants.countDocuments({ ClientId: 'browser-app' })).toBe(0);
});

test('the API only accepts access tokens', async ({ page, request, grants }) => {
  await openSession(page);
  const user: { access_token: string; id_token: string } = JSON.parse(
    await page.evaluate(() => Object.values({ ...sessionStorage }).find(value => value.includes('"access_token"')) ?? ''),
  );
  const statusFor = async (headers: Record<string, string>): Promise<number> =>
    (await request.get(`${apiUrl}/me`, { headers })).status();

  expect(await statusFor({ Authorization: `Bearer ${user.access_token}` })).toBe(200);
  expect(await statusFor({ Authorization: `Bearer ${user.id_token}` })).toBe(401);
  expect(await statusFor({})).toBe(401);
});

test('only the origins stored in MongoDB can call the token endpoint', async ({ request }) => {
  const allowedOrigin = async (origin: string): Promise<string | undefined> => {
    const response = await request.post(`${identityServerUrl}/connect/token`, { headers: { Origin: origin } });
    return response.headers()['access-control-allow-origin'];
  };

  expect(await allowedOrigin(browserAppUrl)).toBe(browserAppUrl);
  expect(await allowedOrigin('https://evil.example')).toBeUndefined();
});
