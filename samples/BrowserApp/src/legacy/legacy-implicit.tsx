import { useQuery } from '@tanstack/react-query';
import type { ReactElement } from 'react';
import { getCaller } from '@/api/sample-api';
import { DetailsList } from '@/components/details-list';
import { Button } from '@/components/ui/button';
import { Card, CardTitle } from '@/components/ui/card';
import { type ImplicitResult, startImplicitFlow } from '@/legacy/implicit-flow';

export function LegacyImplicit({ result }: { result: ImplicitResult | null }): ReactElement {
  return (
    <main className="mx-auto grid max-w-2xl gap-5 px-6 py-10">
      <h1 className="text-3xl font-semibold">Legacy: implicit flow</h1>
      <p>
        Don't use this for new apps: the access token travels in the URL, and there is no refresh token. The{' '}
        <a href="/" className="text-primary underline">
          main app
        </a>{' '}
        shows the authorization code flow with PKCE, which replaces it.
      </p>
      {result && 'error' in result && (
        <p role="alert" className="text-destructive">
          The identity server didn't return a token: {result.error}
        </p>
      )}
      {result && 'accessToken' in result && <ApiResult {...result} />}
      <div>
        <Button variant="outline" onClick={startImplicitFlow}>
          Get a token with the implicit flow
        </Button>
      </div>
    </main>
  );
}

function ApiResult({ accessToken, expiresInSeconds }: { accessToken: string; expiresInSeconds: number }): ReactElement {
  const caller = useQuery({
    queryKey: ['caller', accessToken],
    queryFn: ({ signal }) => getCaller(accessToken, signal),
  });

  return (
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
            { label: 'Token lifetime', value: `${expiresInSeconds} seconds` },
          ]}
        />
      )}
    </Card>
  );
}
