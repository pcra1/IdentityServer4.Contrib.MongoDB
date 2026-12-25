import { useQuery } from '@tanstack/react-query';
import { LogOut, RefreshCw } from 'lucide-react';
import type { User } from 'oidc-client-ts';
import { type ReactElement, useState } from 'react';
import { useAuth } from 'react-oidc-context';
import { getCaller } from '@/api/sample-api';
import { DetailsList } from '@/components/details-list';
import { Button } from '@/components/ui/button';
import { Card, CardTitle } from '@/components/ui/card';

type RefreshState = 'idle' | 'refreshing' | 'refreshed' | 'failed';

export function Session({ user }: { user: User }): ReactElement {
  const auth = useAuth();
  const [refreshState, setRefreshState] = useState<RefreshState>('idle');

  const caller = useQuery({
    queryKey: ['caller', user.access_token],
    queryFn: ({ signal }) => getCaller(user.access_token, signal),
  });

  async function refresh(): Promise<void> {
    setRefreshState('refreshing');
    // Uses the refresh token. Resolves to null when the identity server rejects it.
    const refreshed: User | null = await auth.signinSilent();
    setRefreshState(refreshed ? 'refreshed' : 'failed');
  }

  return (
    <>
      <h1 className="text-3xl font-semibold">Hello, {user.profile.name}</h1>

      <Card>
        <CardTitle>What the API sees</CardTitle>
        {caller.isPending && <p className="text-muted-foreground">Calling the API…</p>}
        {caller.isError && (
          <p role="alert" className="text-destructive">
            The API call failed: {caller.error.message}
          </p>
        )}
        {caller.isSuccess && (
          <DetailsList
            details={[
              { label: 'User', value: caller.data.subjectId ?? '' },
              { label: 'Client', value: caller.data.clientId ?? '' },
              { label: 'Scopes', value: caller.data.scopes.join(', ') },
            ]}
          />
        )}
      </Card>

      <Card>
        <CardTitle>Access token</CardTitle>
        <p>
          Expires at{' '}
          <time data-testid="expires-at">{new Date((user.expires_at ?? 0) * 1000).toLocaleTimeString()}</time>
        </p>
        {refreshState === 'refreshed' && <p role="status">The access token was refreshed.</p>}
        {refreshState === 'failed' && (
          <p role="alert" className="text-destructive">
            The refresh token was rejected. Sign out and in again.
          </p>
        )}
        <div className="mt-4 flex flex-wrap gap-3">
          <Button onClick={() => void refresh()} disabled={refreshState === 'refreshing'}>
            <RefreshCw /> Refresh token
          </Button>
          <Button variant="outline" onClick={() => void auth.signoutRedirect()}>
            <LogOut /> Sign out
          </Button>
        </div>
      </Card>
    </>
  );
}
