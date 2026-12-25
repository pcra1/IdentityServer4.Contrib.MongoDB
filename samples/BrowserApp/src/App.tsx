import type { ReactElement, ReactNode } from 'react';
import { useAuth } from 'react-oidc-context';
import { Session } from '@/components/session';
import { SignIn } from '@/components/sign-in';

export function App(): ReactElement {
  const { isLoading, activeNavigator, user } = useAuth();

  // isLoading is also true while tokens are refreshed, which should leave the session on screen.
  if (activeNavigator !== 'signinSilent' && (isLoading || activeNavigator)) {
    return <Layout>Loading…</Layout>;
  }

  return <Layout>{user ? <Session user={user} /> : <SignIn />}</Layout>;
}

function Layout({ children }: { children: ReactNode }): ReactElement {
  return <main className="mx-auto grid max-w-2xl gap-5 px-6 py-10">{children}</main>;
}
