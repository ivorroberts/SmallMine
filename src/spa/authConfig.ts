export type AuthConfig = {
  clientId: string;
  endpoint: string;
  audience: string;
};

const missing = (name: string) => {
  throw new Error(`[AuthConfig] Missing required env var: ${name}`);
};

export const authConfig: AuthConfig = {
  clientId: process.env.EXPO_PUBLIC_AUTH_CLIENT_ID ?? missing("EXPO_PUBLIC_AUTH_CLIENT_ID"),
  endpoint: process.env.EXPO_PUBLIC_AUTH_ENDPOINT ?? missing("EXPO_PUBLIC_AUTH_ENDPOINT"),
  audience: process.env.EXPO_PUBLIC_AUTH_AUDIENCE ?? "http://localhost:5052/"
};
