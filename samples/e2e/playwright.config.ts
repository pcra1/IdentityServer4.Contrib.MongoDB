import { defineConfig, devices } from '@playwright/test';
import {
  apiUrl,
  browserAppUrl,
  databaseName,
  externalProviderUrl,
  identityServerUrl,
  mongoUrl,
  webAppUrl,
} from './settings.ts';

// Set USE_LOCAL_PACKAGE=true to test the package source in this repository instead of the NuGet version.
const useLocalPackage: boolean = process.env.USE_LOCAL_PACKAGE === 'true';

export default defineConfig({
  testDir: './tests',
  workers: 1, // the tests share the users and grants in one database
  forbidOnly: !!process.env.CI,
  use: {
    ...devices['Desktop Chrome'],
    ignoreHTTPSErrors: true, // the browser doesn't have to trust the development certificate
    trace: 'retain-on-failure',
    launchOptions: { executablePath: process.env.CHROMIUM_PATH },
  },
  webServer: [
    {
      // Drops the test database first, because the server adds the clients and resources when it starts.
      command: `node reset-database.ts && dotnet run --project ../IdentityServer -p:UseLocalPackage=${useLocalPackage}`,
      url: `${identityServerUrl}/.well-known/openid-configuration`,
      env: { MongoDB__ConnectionString: mongoUrl, MongoDB__Database: databaseName },
    },
    {
      command: 'dotnet run --project ../ExternalProvider',
      url: `${externalProviderUrl}/.well-known/openid-configuration`,
    },
    { command: 'dotnet run --project ../WebApp', url: webAppUrl },
    { command: 'dotnet run --project ../Api', url: `${apiUrl}/me` },
    { command: 'npm run dev --prefix ../BrowserApp', url: browserAppUrl },
  ].map(server => ({ ...server, ignoreHTTPSErrors: true, timeout: 120_000, reuseExistingServer: false })),
});
