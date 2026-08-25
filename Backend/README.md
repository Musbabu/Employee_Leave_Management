# Employee Leave Management System — Full Stack

ASP.NET Core 8 (Clean Architecture) + Angular 18.

## ⚠️ Read before demoing
Built without internet/SDK access to actually compile or run either project —
reviewed carefully by hand, but your first `dotnet build` / `npm install` is the
real test. You've already confirmed the backend runs and works correctly against
Swagger — the DTO shape fix in this version is untested against the live frontend,
so run both together and watch for console errors before you demo.

## Structure
```
LeaveMgmt.sln
src/
  LeaveMgmt.Domain/          → entities, repository interfaces (no dependencies)
  LeaveMgmt.Application/      → DTOs, service interfaces, business logic
  LeaveMgmt.Infrastructure/   → EF Core, repositories, JWT, password hashing
  LeaveMgmt.Api/              → controllers, Program.cs
Frontend/
  src/app/core/                → auth, leave service, interceptor, guard
  src/app/pages/               → login, employee, manager (standalone components)
```

## Run the backend

```bash
cd src/LeaveMgmt.Api
dotnet restore
dotnet ef migrations add InitialCreate --project ../LeaveMgmt.Infrastructure --startup-project .
dotnet ef database update --project ../LeaveMgmt.Infrastructure --startup-project .
dotnet run
```

Runs at **http://localhost:5000**. Swagger at **http://localhost:5000/swagger**
(already confirmed working). Seeds 4 demo users, password `password123` for all.

## Run the frontend

```bash
cd Frontend
npm install
npm start
```

Runs at **http://localhost:4200**, proxies `/api/*` to port 5000
(`proxy.conf.json`). Start the backend first.

## What changed in this version
Earlier Clean Architecture build returned raw EF entities from
`LeaveRequestService` (nested `user.name`, `leaveType.name` etc.) — the Angular
frontend expects flat fields (`employeeName`, `leaveTypeName`, `actionByName`).
Added `LeaveRequestDto` / `LeaveRequestLogDto` in the Application layer and
updated `LeaveRequestService` to map entities → DTOs before returning, matching
exactly what the frontend already reads. No frontend changes were needed —
ASP.NET Core serializes C# PascalCase properties to camelCase JSON by default,
which is what the Angular templates expect.

## Demo accounts (password: password123)
| Role     | Email              |
|----------|--------------------|
| Manager  | sana@company.com  |
| Employee | ali@company.com   |
| Employee | bilal@company.com |
| Employee | hira@company.com  |

## NgRx (added)
State now lives in a central Store instead of component-local signals calling
services directly.

```
Frontend/src/app/store/
  auth/    → login/logout state, actions, reducer, effects, selectors
  leave/   → leave types, my requests, balance, all requests, stats, logs, filter
```

Flow: component dispatches an action → an Effect in `*.effects.ts` calls the API
→ dispatches a success/failure action → the reducer updates the Store → components
read state back via `store.select(...)` and the `async` pipe in templates.

`main.ts` wires it up via `provideStore(...)`, `provideEffects(...)`, and
`provideStoreDevtools(...)` — install the Redux DevTools browser extension to
watch actions fire in real time, useful to show your reviewer the data flow.

package.json now includes `@ngrx/store`, `@ngrx/effects`, `@ngrx/store-devtools` —
run `npm install` again to pull them in.
