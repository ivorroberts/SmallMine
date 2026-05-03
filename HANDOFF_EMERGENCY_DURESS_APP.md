# Emergency Duress App – Detailed Handoff / Restart Playbook

Last updated: 2026-05-03 (UTC)

---

## 1) Why this document exists

You asked for a complete, restart-safe record of:

- what has already been done,
- what has failed and why,
- what still needs to be done,
- every practical step to get to a working iPhone-capable Emergency Duress App.

This document is designed so that when work resumes, we can continue immediately without losing context.

---

## 2) Critical context: there are TWO environments discussed

### A) This Codex container repository (`/workspace/SmallMine`)

This local container repo currently contains a scaffold I created earlier:

- Auth0 docs and config templates
- a sample .NET API scaffold under `src/api`
- starter tests / CI files

### B) Your actual working project on your machine

`C:\Users\ivorr\emergency-duress-app`

This is the real active project, and it is a **Node/Expo monorepo** (not only .NET). This is where you ran tests and where current blockers exist.

> Practical implication: Next development actions should target your actual monorepo structure (`apps/expo`, `apps/api-node`, etc.), not only the earlier .NET scaffold.

---

## 3) What has been confirmed working so far

## 3.1 Tooling

- `.NET SDK` is installed on your Windows machine (`dotnet --info` showed SDK 8.x installed).
- Node/npm is available and monorepo scripts run.

## 3.2 Repo location

- Correct repo root on your machine: `C:\Users\ivorr\emergency-duress-app`

## 3.3 API-node tests

- `apps/api-node` tests can run and pass when targeted directly:
  - `npm run test --workspace=apps/api-node`

This confirms at least one core backend workspace has functioning tests.

---

## 4) What is currently broken (current blocker)

Primary blocker is in `apps/expo` test suite:

- full expo test runs still fail,
- failures now point to application behavior / test-mode routing mismatch (not just missing packages).

### 4.1 Earlier issues that were encountered and partially resolved

1. `expo-modules-core` missing/module resolution problems in jest-expo setup.
2. dependency tree conflicts (`ERESOLVE`) around `zeego` and `react-native-ios-context-menu`.
3. `react-test-renderer` mismatch (`expected 19.2.5, found 19.1.0`) — addressed by pinning renderer/react version in workspace.

### 4.2 Current logical failure pattern (most important)

In `incidentApi` tests:

- tests expect remote API path behavior (`fetch` called with bearer token),
- runtime appears to execute local preview logic (`localPreviewApi`) instead,
- therefore tests expecting auth/network errors resolve with preview objects or `null` instead.

Symptoms seen:

- `global.fetch` call count remains `0` when expected > 0,
- expected rejection (`No access token available`) resolves instead,
- cancellation path throws `No active incident to cancel.` from `localPreviewApi.ts`.

This strongly suggests test environment is using preview mode flag/path unexpectedly.

---

## 5) What must be done next (exact technical tasks)

## 5.1 Stabilize install state (only if needed again)

If dependency state gets corrupted again:

1. clean install artifacts (PowerShell syntax):
   - remove root `node_modules`
   - remove root `package-lock.json`
   - remove `apps/expo/node_modules`
2. reinstall with compatibility fallback if peer conflicts persist:
   - `npm install --legacy-peer-deps`

## 5.2 Lock renderer compatibility for Expo tests

Ensure in `apps/expo` workspace:

- `react` and `react-test-renderer` versions are aligned as required by `@testing-library/react-native`.

(Already attempted with `19.2.5`; verify lockfile consistency after fresh install.)

## 5.3 Fix preview-vs-api mode in incident API tests (highest priority)

In `apps/expo/src/lib/__tests__/incidentApi.test.ts` and/or test setup:

1. identify how `incidentApi.ts` selects preview mode (flag/env/config function).
2. force that switch to **API mode** inside this test suite via mock/env.
3. ensure `global.fetch` mock is actually used by the code path under test.
4. rerun only this suite until green:
   - `incidentApi.test.ts`

Expected result once correct:

- `fetch` assertions pass,
- token-missing scenarios reject as expected,
- preview-specific errors disappear from this suite.

## 5.4 Fix any remaining Expo suite failures incrementally

After `incidentApi` is fixed:

1. run expo tests with deterministic flags (`--watchAll=false --ci --runInBand`).
2. handle failures one file at a time.
3. avoid broad refactors until each failure category is understood.

## 5.5 Re-enable monorepo test confidence

After Expo suite stabilizes:

1. run `npm run test --workspace=apps/expo`
2. run `npm run test --workspace=apps/api-node`
3. run root `npm test` / turbo test to verify multi-workspace integration.

## 5.6 iPhone-readiness work (product-level, beyond unit tests)

To have a working iPhone Emergency Duress app end-to-end, complete:

1. **Auth**
   - verify Auth0 tenant/app/API config for mobile redirect URIs,
   - verify role claims in tokens,
   - verify token refresh/session behavior on device.

2. **API connectivity**
   - replace localhost assumptions for mobile with reachable base URL,
   - ensure HTTPS endpoints and valid cert chain.

3. **Push notifications**
   - verify Expo push registration and backend delivery flow,
   - verify iOS permissions prompts and failure handling.

4. **Location / incident flows**
   - verify location permissions and background behavior where required,
   - verify create/cancel/close incident flows against real API.

5. **Media/live features (if used)**
   - verify camera/mic permissions and stream setup on iOS hardware,
   - verify degraded network behavior and retries.

6. **Security/operations**
   - remove test/dev preview bypasses from production paths,
   - ensure role-based gates are enforced in both UI and API.

7. **Release readiness**
   - iOS app identifiers, provisioning, signing,
   - TestFlight validation with end-to-end smoke checklist.

---

## 6) Suggested restart sequence (do this in order when resuming)

1. Open repo root:
   - `C:\Users\ivorr\emergency-duress-app`
2. Validate clean git status (or stash in-progress changes).
3. Run targeted failing suite first:
   - `incidentApi.test.ts`
4. Patch preview-mode selection in tests until this suite passes.
5. Run full Expo tests in CI mode.
6. Run api-node tests.
7. Run root monorepo tests.
8. Only then proceed to iPhone device integration testing.

---

## 7) Command checklist for next session

Use these as reference commands (PowerShell):

```powershell
cd C:\Users\ivorr\emergency-duress-app

# install (if needed)
npm install --legacy-peer-deps

# targeted incident api tests (deterministic)
npm run test --workspace=apps/expo -- src/lib/__tests__/incidentApi.test.ts --watchAll=false --ci --runInBand --verbose

# expo suite
npm run test --workspace=apps/expo -- --watchAll=false --ci --runInBand

# api-node suite
npm run test --workspace=apps/api-node

# monorepo
npm test
```

---

## 8) Known risks / pitfalls to avoid

1. Mixing Windows cmd syntax (`rmdir /s /q`) inside PowerShell.
2. Running commands outside repo root and getting false “file not found” errors.
3. Using watch mode during CI-style debugging (harder logs).
4. Debugging broad full-suite failures before isolating first failing suite.
5. Assuming .NET scaffold is the active production path for your actual monorepo.

---

## 9) Definition of done (for “working iPhone app”)

Minimum done criteria:

1. Expo tests pass (or failing tests are intentionally quarantined with tickets).
2. API-node tests pass.
3. Root monorepo test command passes in CI.
4. Auth0 login works on iPhone build.
5. Create/cancel/close incident works end-to-end against real backend.
6. Push notifications verified on physical iPhone.
7. Core role-based access behavior verified with real tokens.

---

## 10) Triple-check summary (requested)

I checked this handoff for completeness against the history and included:

- environment distinction (container scaffold vs your real monorepo),
- confirmed working parts,
- exact current blocker,
- dependency and test-mode pitfalls already encountered,
- concrete restart sequence,
- concrete commands,
- iPhone-ready checklist and definition of done.

This should be sufficient to resume without losing state.
