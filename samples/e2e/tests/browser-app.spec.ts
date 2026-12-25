import type { Document, WithId } from 'mongodb';
import { browserAppUrl, identityServerUrl } from '../settings.ts';
import { expect, revoke, signIn, test } from './fixtures.ts';

test('signs in, calls the API and refreshes the token until the grant is revoked', async ({ page, grants }) => {
  await page.goto(browserAppUrl);
  await page.getByRole('button', { name: 'Sign in' }).click();
  await signIn(page, 'bob');
  await expect(page.getByRole('heading', { name: 'Hello, Bob Smith' })).toBeVisible();
  await expect(page).toHaveURL(`${browserAppUrl}/`);
  await expect(page.getByText('browser-app', { exact: true })).toBeVisible();

  const [first]: WithId<Document>[] = await grants.find({ Type: 'refresh_token' }).toArray();
  await page.getByRole('button', { name: 'Refresh token' }).click();
  await expect(page.getByRole('status')).toHaveText('The access token was refreshed.');

  // Single-use tokens: the refresh stored a new one, and the first can't be used again.
  const [latest]: WithId<Document>[] = await grants
    .find({ Type: 'refresh_token', ConsumedTime: null })
    .toArray();
  expect(latest.Key).not.toBe(first.Key);

  await revoke(page, 'browser-app');
  await page.goto(browserAppUrl);
  await page.getByRole('button', { name: 'Refresh token' }).click();
  await expect(page.getByRole('alert')).toContainText('The refresh token was rejected.');

  await page.getByRole('button', { name: 'Sign out' }).click();
  await expect(page.getByRole('button', { name: 'Sign in' })).toBeVisible();
});

test('only the origins stored in MongoDB can call the token endpoint', async ({ request }) => {
  const allowedOrigin = async (origin: string): Promise<string | undefined> => {
    const response = await request.post(`${identityServerUrl}/connect/token`, { headers: { Origin: origin } });
    return response.headers()['access-control-allow-origin'];
  };

  expect(await allowedOrigin(browserAppUrl)).toBe(browserAppUrl);
  expect(await allowedOrigin('https://evil.example')).toBeUndefined();
});
