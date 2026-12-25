import { LogIn } from 'lucide-react';
import type { ReactElement } from 'react';
import { useAuth } from 'react-oidc-context';
import { Button } from '@/components/ui/button';

export function SignIn(): ReactElement {
  const auth = useAuth();

  return (
    <>
      <h1 className="text-3xl font-semibold">React browser app</h1>
      {auth.error && (
        <p role="alert" className="text-destructive">
          You are not signed in: {auth.error.message}
        </p>
      )}
      <p>Signs you in with the identity server, then calls an API straight from the browser.</p>
      <div>
        <Button onClick={() => void auth.signinRedirect()}>
          <LogIn /> Sign in
        </Button>
      </div>
      <p className="text-sm text-muted-foreground">
        For existing apps only:{' '}
        <a href="/legacy-implicit.html" className="underline">
          the legacy implicit flow
        </a>
      </p>
    </>
  );
}
