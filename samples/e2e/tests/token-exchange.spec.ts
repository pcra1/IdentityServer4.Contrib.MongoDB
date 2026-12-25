import type { APIResponse } from '@playwright/test';
import { browserAppUrl, identityServerUrl, webAppUrl } from '../settings.ts';
import { expect, signIn, test } from './fixtures.ts';

test('the web app gets a token for the report job', async ({ page, grants }) => {
  await page.goto(`${webAppUrl}/Session`);
  await signIn(page);
  await page.getByRole('button', { name: 'Allow', exact: true }).click();
  await page.getByRole('button', { name: 'Exchange token' }).click();
  await expect(page.getByRole('status')).toHaveText('The API sees user 1 through the client report-job.');
});

test('the exchange is limited to a valid token and its scopes', async ({ page, request, grants }) => {
  await page.goto(`${browserAppUrl}/legacy-implicit.html`);
  await page.getByRole('button').click();
  await signIn(page);
  const callback = page.waitForRequest(/connect\/authorize\/callback/);
  await page.getByRole('button', { name: 'Allow', exact: true }).click();
  const location: string = (await (await (await callback).response())?.headerValue('location')) ?? '';
  const accessToken: string = new URLSearchParams(location.split('#')[1]).get('access_token') ?? '';

  const exchange = (form: Record<string, string>): Promise<APIResponse> =>
    request.post(`${identityServerUrl}/connect/token`, {
      form: {
        grant_type: 'urn:ietf:params:oauth:grant-type:token-exchange',
        subject_token: accessToken,
        subject_token_type: 'urn:ietf:params:oauth:token-type:access_token',
        scope: 'sample-api.read',
        client_id: 'report-job',
        client_secret: 'report-secret',
        ...form,
      },
    });

  const allowed: APIResponse = await exchange({});
  expect(allowed.status()).toBe(200);
  expect(await allowed.json()).toMatchObject({ issued_token_type: 'urn:ietf:params:oauth:token-type:access_token' });

  expect(await (await exchange({ scope: 'sample-api.read openid' })).json()).toMatchObject({ error: 'invalid_scope' });
  expect(await (await exchange({ scope: '' })).json()).toMatchObject({ error: 'invalid_scope' });
  expect(await (await exchange({ subject_token: 'made-up' })).json()).toMatchObject({ error: 'invalid_grant' });
  expect(await (await exchange({ client_secret: 'wrong' })).json()).toMatchObject({ error: 'invalid_client' });
});
