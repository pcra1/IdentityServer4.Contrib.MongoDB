import axios, { type AxiosInstance, type AxiosResponse } from 'axios';

export type Caller = {
  subjectId: string | null;
  clientId: string | null;
  scopes: string[];
};

const client: AxiosInstance = axios.create({ baseURL: 'https://localhost:5003' });

/** Asks the API who is calling, according to the access token. */
export async function getCaller(accessToken: string, signal?: AbortSignal): Promise<Caller> {
  const response: AxiosResponse<Caller> = await client.get<Caller>('/me', {
    headers: { Authorization: `Bearer ${accessToken}` },
    signal,
  });
  return response.data;
}
