import { externalProviderUrl, identityServerUrl, webAppUrl } from '../settings.ts';
import { expect, test } from './fixtures.ts';

test('signs in and out through the external provider', async ({ page, grants }) => {
  await page.goto(`${webAppUrl}/Session`);
  await page.getByRole('link', { name: 'Example provider' }).click();
  await expect(page).toHaveURL(new RegExp(`^${externalProviderUrl}/`));
  await page.getByRole('button', { name: 'Continue as Carol' }).click();
  await page.getByRole('button', { name: 'Allow', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Hello, Carol Jones' })).toBeVisible();
  expect(await grants.countDocuments({ ClientId: 'web-app', Type: 'refresh_token' })).toBe(1);

  await page.getByRole('button', { name: 'Sign out' }).click();
  await expect(page).toHaveURL(`${webAppUrl}/`);

  // Signed out of all three: the provider asks who you are again.
  await page.goto(`${webAppUrl}/Session`);
  await page.getByRole('link', { name: 'Example provider' }).click();
  await expect(page.getByRole('button', { name: 'Continue as Carol' })).toBeVisible();
});

test('the challenge page only accepts external providers', async ({ request }) => {
  const response = await request.get(`${identityServerUrl}/ExternalLogin/Challenge?scheme=idsrv`);
  expect(response.status()).toBe(404);
});

test('an external login does not redirect to another site', async ({ page }) => {
  await page.goto(`${identityServerUrl}/ExternalLogin/Challenge?scheme=example-provider&returnUrl=//evil.example/`);
  await page.getByRole('button', { name: 'Continue as Carol' }).click();
  await expect(page).toHaveURL(`${identityServerUrl}/`);
});
