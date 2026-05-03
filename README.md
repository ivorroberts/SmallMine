# Emergency Duress App - Authentication Setup

This repository contains the Auth0 authentication setup guidance for the Emergency Duress App. Follow the steps below to configure Auth0, connect the SPA and API, and validate role-based access control. For Auth0-specific background and best practices, refer to the official documentation: https://auth0.com/docs.

## Overview

The app uses Auth0 with OAuth 2.0 and OpenID Connect (OIDC), implementing the **Authorization Code Flow with PKCE** for the SPA and **JWT Bearer authentication** for the API.

## Auth0 Setup

### 1) Create an Auth0 account

1. Sign up at [Auth0](https://auth0.com/).
2. Log in to the dashboard: https://manage.auth0.com.

### 2) Create and configure the API

In **Applications → APIs**, select **Create API** and configure:

- **Name**: `Emergency Duress API`
- **Identifier (Audience)**: `http://localhost:5052/` (or your production API URL)
- **Signing Algorithm**: `RS256`

In **API Settings**:

- Enable **RBAC (Role-Based Access Control)**
- Enable **Add Permissions in the Access Token**

### 3) Create applications

**SPA (Single Page Application)**

1. Go to **Applications → Create Application**.
2. Name: `Emergency Duress App (SPA)`
3. Type: **Single Page Application**
4. Configure settings:
   - **Allowed Callback URLs**: `http://localhost:3000/sign-in`
   - **Allowed Logout URLs**: `http://localhost:3000`
   - **Allowed Web Origins**: `http://localhost:3000`

**API (Machine to Machine)**

1. Go to **Applications → Create Application**.
2. Name: `Emergency Duress API (Machine to Machine)`
3. Type: **Machine to Machine**
4. Select the API created in step 2.
5. Grant required permissions.
6. Save the **Client ID** and **Client Secret** for backend configuration.

## Configuration Values

### SPA (.env)

Create a `.env` file based on `.env.example` and fill in the Auth0 values:

```bash
EXPO_PUBLIC_AUTH_CLIENT_ID=YOUR_SPA_CLIENT_ID
EXPO_PUBLIC_AUTH_ENDPOINT=https://YOUR_AUTH0_DOMAIN.auth0.com
```

### API (appsettings)

Update `appsettings.json` (or environment-specific overrides):

```json
{
  "Authentication": {
    "Authority": "https://YOUR_AUTH0_DOMAIN.auth0.com",
    "Audience": "http://localhost:5052/",
    "RoleClaimType": "emergency_app/roles"
  }
}
```

**Configuration reference**

| Setting | Description | Example |
| --- | --- | --- |
| `Authority` | Auth0 domain URL | `https://dev-8b2x36lk8vrap754.us.auth0.com` |
| `Audience` | API audience identifier | `http://localhost:5052/` |
| `RoleClaimType` | Claim type used for roles | `emergency_app/roles` |

## Custom Claims (Roles)

Add roles to tokens using an Auth0 Action:

1. Go to **Actions → Library**.
2. Create a new **Post Login** action with the following code:

```js
exports.onExecutePostLogin = async (event, api) => {
  const namespace = "emergency_app";
  if (event.authorization) {
    api.idToken.setCustomClaim(`${namespace}/roles`, event.authorization.roles);
    api.accessToken.setCustomClaim(
      `${namespace}/roles`,
      event.authorization.roles
    );
  }
};
```

## Role-Based Access Control

Available roles:

- `user`: Standard user with access to emergency features
- `security`: Security responder with access to incident management
- `manager`: Company manager with access to all incident information
- `admin`: Administrator with full system access

### API authentication (Program.cs)

```csharp
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.Authority = builder.Configuration["Authentication:Authority"];
    options.Audience = builder.Configuration["Authentication:Audience"];
    options.TokenValidationParameters = new TokenValidationParameters
    {
        RoleClaimType = builder.Configuration["Authentication:RoleClaimType"]
    };
});
```

### Protecting API endpoints

```csharp
[Authorize(Roles = "admin")]
[HttpGet]
public async Task<IActionResult> GetAdminData()
{
    // Only accessible to users with admin role
}
```

### Frontend role checks

```js
const { user } = useAuth();
const isAdmin = user?.roles.includes("admin");

return (
  <>
    {isAdmin && <AdminPanel />}
  </>
);
```

## Security Testing

1. Test SPA authentication using Auth0 Universal Login.
2. Verify PKCE in browser dev tools.
3. Test API authentication (Postman or curl):
   - Generate a token using Machine to Machine credentials.
   - Call API endpoints with a `Bearer` token.
4. Confirm custom role claims exist in access and ID tokens.
5. Validate role-based access control on protected routes.

## Security Considerations

- Always use HTTPS in production.
- Keep Auth0 secrets out of source control.
- Rotate secrets regularly.
- Use `offline_access` only when refresh tokens are required.

## Troubleshooting

**Invalid Redirect URI**
- Ensure the redirect URI matches the SPA callback URL.
- For Expo, use `makeRedirectUri()`.

**Token Refresh Failures**
- Verify refresh tokens are stored and not revoked.
- Confirm scopes include `offline_access`.

**Missing Custom Claims**
- Validate the Action is deployed and bound to the Login flow.
- Confirm the namespace matches `emergency_app`.

## Local Development

- Configure Auth0 values in `.env` and `appsettings.Development.json`.
- Use environment variables in production or a secure secret store.

## Project Starter (Current Repository State)

This repository now includes starter implementation files:

- API starter at `src/api` with JWT Bearer + role claim mapping.
- Protected sample endpoint at `GET /api/admin/data` requiring `admin` role.
- Anonymous health endpoint at `GET /health`.
- SPA auth config helper at `src/spa/authConfig.ts` reading Auth0 values from environment variables.

### Run API locally

```bash
cd src/api
dotnet restore
dotnet run
```

### Local prerequisites

- Install the **.NET 8 SDK** on your machine.
- Verify installation:

```bash
dotnet --info
```

- From repo root, verify the test command is available:

```bash
dotnet test tests/EmergencyDuress.Api.Tests/EmergencyDuress.Api.Tests.csproj
```

- Or run the helper script (checks dotnet, restore, and tests):

```bash
./scripts/check-dotnet.sh
```

### Run integration tests

```bash
dotnet test tests/EmergencyDuress.Api.Tests/EmergencyDuress.Api.Tests.csproj
```

### Continuous Integration

This repository includes a GitHub Actions workflow at `.github/workflows/dotnet-ci.yml` that runs:

- `dotnet restore` for the API project
- `dotnet build` for the API project
- `dotnet test` for the API integration test project

Current integration tests cover:

- `GET /health` is public.
- `GET /api/admin/data` returns `401` when unauthenticated.
- `GET /api/admin/data` returns `403` for authenticated non-admin users.
- `GET /api/admin/data` returns `200` for authenticated admin users.
