import { identityServerUrl } from '../settings.ts';
import { expect, signIn, test } from './fixtures.ts';

const authorizeQuery: string = new URLSearchParams({
  client_id: 'browser-app',
  redirect_uri: 'http://localhost:5173/callback',
  response_type: 'code',
  scope: 'openid',
  code_challenge: 'E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM',
  code_challenge_method: 'S256',
}).toString();

// The second one is the kind of URL behind CVE-2024-39694: browsers drop the tab, which leaves //evil.example.
const returnUrls: string[] = [
  'https://evil.example/',
  `/\t/evil.example/connect/authorize/callback?${authorizeQuery}`,
  `//evil.example/connect/authorize/callback?${authorizeQuery}`,
];

for (const returnUrl of returnUrls) {
  const loginUrl: string = `${identityServerUrl}/Account/Login?ReturnUrl=${encodeURIComponent(returnUrl)}`;
  const name: string = JSON.stringify(returnUrl.split('?')[0]);

  test(`login does not redirect to ${name}`, async ({ page }) => {
    await page.goto(loginUrl);
    await signIn(page);
    await expect(page).toHaveURL(`${identityServerUrl}/`);
  });

  test(`cancel does not redirect to ${name}`, async ({ page }) => {
    await page.goto(loginUrl);
    await page.getByRole('button', { name: 'Cancel' }).click();
    await expect(page).toHaveURL(`${identityServerUrl}/`);
  });
}
