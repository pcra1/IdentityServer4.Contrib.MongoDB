/**
 * The OAuth 2.0 implicit flow, written out because current libraries such as oidc-client-ts no longer support it.
 * The access token comes back in the URL, where other scripts, extensions and the browser history can see it.
 * It is here for existing apps only: use the authorization code flow with PKCE, as the rest of this app does.
 */
const authorizeEndpoint: string = 'https://localhost:5001/connect/authorize';
const stateKey: string = 'implicit-flow-state';

export type ImplicitResult = { accessToken: string; expiresInSeconds: number } | { error: string };

export function startImplicitFlow(): void {
  // Ties the response to this browser tab, so another site can't plant its own token here.
  const state: string = crypto.randomUUID();
  sessionStorage.setItem(stateKey, state);

  const parameters: URLSearchParams = new URLSearchParams({
    client_id: 'browser-app-implicit',
    redirect_uri: `${window.location.origin}/legacy-implicit.html`,
    response_type: 'token',
    scope: 'sample-api.read',
    state,
  });
  window.location.assign(`${authorizeEndpoint}?${parameters}`);
}

/** Reads the response from the URL fragment, or returns null when there is none. */
export function readImplicitResponse(fragment: string): ImplicitResult | null {
  const response: URLSearchParams = new URLSearchParams(fragment.replace(/^#/, ''));
  if (!response.has('access_token') && !response.has('error')) {
    return null;
  }

  const expectedState: string | null = sessionStorage.getItem(stateKey);
  sessionStorage.removeItem(stateKey);
  if (!expectedState || response.get('state') !== expectedState) {
    return { error: 'state_mismatch' };
  }

  const accessToken: string | null = response.get('access_token');
  return accessToken
    ? { accessToken, expiresInSeconds: Number(response.get('expires_in')) }
    : { error: response.get('error') ?? 'unknown_error' };
}
