import { cleanup, fireEvent, render, screen } from '@testing-library/react';
import { type AuthContextProps, useAuth } from 'react-oidc-context';
import { afterEach, expect, test, vi } from 'vitest';
import { App } from '@/App';

vi.mock('react-oidc-context');

function mockAuth(auth: Partial<AuthContextProps>): void {
  vi.mocked(useAuth).mockReturnValue(auth as AuthContextProps);
}

afterEach(cleanup);

test('starts the sign-in when the user asks for it', () => {
  const signinRedirect = vi.fn(async () => {});
  mockAuth({ signinRedirect });

  render(<App />);
  fireEvent.click(screen.getByRole('button', { name: 'Sign in' }));

  expect(signinRedirect).toHaveBeenCalledOnce();
});

test('shows why the sign-in failed', () => {
  mockAuth({ error: Object.assign(new Error('access_denied'), { source: 'signinCallback' as const }) });

  render(<App />);

  expect(screen.getByRole('alert').textContent).toContain('access_denied');
});
