import { WebStorageStateStore } from 'oidc-client-ts';
import type { AuthProviderProps } from 'react-oidc-context';

export const oidcConfig: AuthProviderProps = {
  authority: 'https://localhost:5001',
  client_id: 'browser-app',
  redirect_uri: `${window.location.origin}/callback`,
  post_logout_redirect_uri: `${window.location.origin}/`,

  // offline_access asks for a refresh token, which is used to renew the access token before it expires.
  scope: 'openid profile email sample-api.read offline_access',
  automaticSilentRenew: true,

  // The ID token leaves out the profile claims, such as the user's name, so read them from the user info endpoint.
  loadUserInfo: true,

  // Signing out doesn't end the refresh token by itself.
  revokeTokensOnSignout: true,

  // Any script on the page can read these tokens. For high-value APIs, keep them on a server instead,
  // as the C# web app does.
  userStore: new WebStorageStateStore({ store: window.sessionStorage }),

  // Drop the authorization code from the address bar.
  onSigninCallback: () => window.history.replaceState({}, document.title, '/'),
};
