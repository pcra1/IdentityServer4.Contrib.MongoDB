import { beforeEach, expect, test } from 'vitest';
import { readImplicitResponse } from '@/legacy/implicit-flow';

beforeEach(() => sessionStorage.setItem('implicit-flow-state', 'expected'));

test('returns the token once, when the state matches', () => {
  const fragment = '#access_token=token&expires_in=300&state=expected';

  expect(readImplicitResponse(fragment)).toEqual({ accessToken: 'token', expiresInSeconds: 300 });
  expect(readImplicitResponse(fragment)).toEqual({ error: 'state_mismatch' });
});

test.each(['&state=other', ''])('rejects a token when the state is "%s"', state => {
  expect(readImplicitResponse(`#access_token=token&expires_in=300${state}`)).toEqual({ error: 'state_mismatch' });
});

test('ignores a page load without a response', () => {
  expect(readImplicitResponse('')).toBeNull();
});
