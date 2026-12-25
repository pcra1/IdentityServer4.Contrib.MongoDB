import { test as base, expect, type Page } from '@playwright/test';
import { type Collection, type Document, MongoClient } from 'mongodb';
import { databaseName, identityServerUrl, mongoUrl } from '../settings.ts';

type Fixtures = {
  /** The collection that the package stores grants in, emptied before each test. */
  grants: Collection<Document>;
};

export const test = base.extend<Fixtures>({
  grants: async ({}, use) => {
    const client: MongoClient = await MongoClient.connect(mongoUrl);
    const grants: Collection<Document> = client.db(databaseName).collection('PersistedGrants');
    await grants.deleteMany({});
    await use(grants);
    await client.close();
  },
});

export { expect };

export async function signIn(page: Page, username: string = 'alice'): Promise<void> {
  await page.getByLabel('Username').fill(username);
  await page.getByLabel('Password').fill(username);
  await page.getByRole('button', { name: 'Sign in' }).click();
}

export async function revoke(page: Page, clientId: string): Promise<void> {
  await page.goto(`${identityServerUrl}/Grants`);
  await page
    .locator('form')
    .filter({ has: page.getByRole('heading', { name: clientId }) })
    .getByRole('button', { name: 'Revoke access' })
    .click();
  await expect(page.getByRole('heading', { name: clientId })).toHaveCount(0);
}
