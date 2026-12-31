# FairShift

FairShift is a web app for planning volunteer shifts at events. Coordinators create events and shifts,
volunteers say when they are free and what skills they have, and the app shows each volunteer only the
shifts they can actually take, without breaking fairness and safety rules.

The project has two parts:

| Folder               | What it is                                                         |
| -------------------- | ------------------------------------------------------------------ |
| `fairshift-api`      | Backend REST API built with ASP.NET Core (.NET 10) and SQL Server   |
| `fairshift-frontend` | Frontend web app built with Angular 19 and Angular Material         |

## Architecture & Design Decisions

FairShift uses a hybrid structure: a layered backend and a role-based frontend. The two apps sit
side by side so the API and the UI can be built, tested, and run independently.

### Folder & Code Organization

The backend is layered across five projects:

- `FairShift.WebAPI` — HTTP controllers, auth, and Swagger. Controllers do not contain business logic.
- `FairShift.WebAPI.Service` — rules, matching strategies, assignments, and notifications. Code is
  grouped by feature (`Rules`, `Strategies`, `Assignments`, and so on).
- `FairShift.WebAPI.Repository` — EF Core, entities, request/response models, and data access.
- `FairShift.WebAPI.Common` — shared exceptions and messages.
- `FairShift.WebAPI.Test` — xUnit tests.

Dependencies run `WebAPI → Service → Repository`. That direction is enforced by project references,
so a controller cannot reach the database directly.

The frontend groups screens by role under `src/app/views/` (`auth`, `admin`, `coordinator`,
`volunteer`, `welcome`). HTTP calls live in `services/`, login state and route guards in `core/`,
and reusable UI in `shared/`.

This layout fits FairShift because the same assignment rules are used for apply, manual assign, and
auto-assign, while the screens differ by role. Layers keep those rules in one place. Role folders
keep the coordinator, volunteer, and admin flows apart.

### Key Tech Choices

- **ASP.NET Core (.NET 10) and EF Core.** FairShift is a REST API with role checks, validation, and
  several related tables (users, events, shifts, assignments). ASP.NET Core already provides
  controllers, dependency injection, JWT authentication, and Swagger, so those pieces stay in one
  framework. .NET 10 was the SDK available on the build machine. EF Core maps the C# entities to
  SQL Server, runs migrations, and lets services query through repositories. A Node API would have
  needed a second language and a separate ORM for the same relational model. Hand-written SQL would
  have been harder to keep in step with the entity model as features grew.
- **SQL Server LocalDB.** The data is relational: a volunteer belongs to events, a shift belongs to
  an event, and an assignment links a volunteer to a shift. LocalDB is SQL Server that installs with
  Visual Studio, so the demo can run on one Windows machine with a trusted connection and no extra
  database server. PostgreSQL or a full SQL Server instance would add another install for the same
  local demo. SQLite is simpler to copy as a file, but LocalDB matches the SQL Server tooling already
  used to create, inspect, and back up `FairShiftDb`.
- **Angular 19 and Angular Material.** The UI is a logged-in SPA with role-based routes: admin,
  coordinator, volunteer, and new-member screens. Angular gives routing, guards, HTTP interceptors,
  and standalone components in one framework, which fits that role split. Angular 19 was the version
  used for this project. Material supplies the tables, dialogs, form fields, and snackbars these
  screens need, and one teal theme (`#0F766E`) keeps the look consistent. React would also work for
  an SPA, but Angular's built-in router and DI map cleanly onto the existing `views/`, `core/`, and
  `services/` layout.
- **JWT and BCrypt.** After login, the Angular app calls the API with a Bearer token. A JWT carries
  the user id, platform-admin flag, and event memberships, and it expires after 2 hours, so the API
  does not keep a server session. Cookie sessions would tie the SPA more tightly to one origin.
  BCrypt stores only a slow salted hash of each password. A fast hash such as plain SHA would be
  cheaper to brute-force if the database leaked.
- **xUnit with in-memory fakes.** The important behaviour is in rules, matching strategies, and
  assignment flow. xUnit tests those services with fake repositories and a fixed clock, so a test
  can check "max hours exceeded" or "pending assignment expired" without SQL Server. That keeps the
  suite fast and repeatable. Testing only through the live API and database would be slower and
  harder to isolate.

### AI Steering

The first setup prompt asked for Clean Architecture folders (`FairShift.Domain`,
`FairShift.Application`, `FairShift.Infrastructure`, `FairShift.Api`). Before any application code
was generated, the plan was redirected to layered sibling projects (`WebAPI`, `Service`,
`Repository`, `Common`, `Test`), and those rules were written into the project instruction file so
later prompts followed the same layers.

The AI was also asked to write a plan and wait for confirmation first. Features were then built as
vertical slices (API, UI, and tests) instead of generating the whole system in one pass.

### Master prompt

The prompt below created the initial plan and project rules. No application code was written from
this prompt alone.

<details>
<summary>Master prompt used for the initial setup (14 Dec 2026)</summary>

```text
c:\5. LnC\FairShift - Volunteer Shift Matching & Fairness Planner.docx
You are a senior full-stack engineer. I am a solo developer and must deliver a working demo of
"FairShift - Volunteer Shift Matching & Fairness Planner" by 28 December 2026. Today is 14 December 2026.

CONTEXT
- Read docs/problem-statement.docx fully. It is the source of truth for roles, business rules
  (BR-xx), rule engine, matching strategies and priorities (Must / Should / Could).
- UI reference: screenshots in docs/ui/ (Login, Coordinator Dashboard, Events & Shifts, Shift Detail,
  Volunteer My Shifts, Volunteer Profile, Admin Users & Rules). Match their layout and style.

TECH STACK (fixed)
- Backend: .NET Web API, EF Core, SQL Server (LocalDB), JWT auth with roles, BCrypt, Swagger, xUnit
- Frontend: Angular + Angular Material, theme primary color teal #0F766E
- Repo layout: backend/src/{FairShift.Domain, FairShift.Application, FairShift.Infrastructure, FairShift.Api},
  backend/tests/FairShift.Tests, frontend/, docs/
- Dependency direction: Api -> Infrastructure -> Application -> Domain

ARCHITECTURE RULES
- Layered: Controllers -> Services -> Repositories -> Domain. No business logic in controllers.
- SOLID + DI. Services depend on abstractions only.
- IShiftRule (6 rules: NoOverlap, MaxHoursPerDay, MinRestGap, RequiredSkill, ShiftCapacity, Availability)
  with a RuleEngine that returns ALL failed reasons together.
- IMatchingStrategy (LeastLoaded, SkillPriority, FairnessBalanced) resolved per event via a factory.
- INotificationService (start with in-app + log implementation only).
- Open/Closed: a new rule or strategy = a new class, no edits to existing code.
- Roles come from the DB and JWT, never from the client. Every API checks the role server-side.

SCOPE
- MUST: auth + roles, admin (users, skills, rule settings), events/shifts with BR-12 validation,
  volunteer profile/skills/availability, rule engine, manual assign/remove, auto-assign
  (LeastLoaded + SkillPriority), apply/accept/decline, coverage dashboard, My Shifts, Swagger.
- SHOULD (only if time): FairnessBalanced, in-app notifications, hours report, audit log.
- SKIP: AI skill suggestions, WhatsApp/email, cross-event report.

TASK (do NOT write application code yet)
1. List any ambiguities or assumptions you need me to confirm (max 8 questions).
2. Create PLAN.md with:
   a. Folder structure
   b. Entities and their relationships (ER summary) and enums
   c. API endpoint list per module (method, route, role, request/response summary)
   d. Angular routes, components and services (map to the screenshots)
   e. A day-by-day build order from 14 Dec to 28 Dec. Each day must be a vertical slice
      (backend + frontend + tests) with a clear "done when" checklist.
   f. Risks and what to cut first if I fall behind
   g. Seed data for the demo (Admin Anita, Coordinator Karan, ~20 volunteers incl. Rahul and Priya,
      event "Tech Fest 2027", 8-10 shifts) and a 5-minute demo script
3. Also create .cursor/rules/fairshift.mdc with the architecture rules, naming conventions,
   and "definition of done" so future prompts follow them automatically.

Keep PLAN.md concise and actionable. Wait for my confirmation before implementing anything.
```

</details>

## Who uses the app

- **Platform admin**: looks after the whole platform (users, skills, rules, and approvals).
- **Coordinator**: runs one or more events and plans their shifts.
- **Volunteer**: joins events and picks up shifts.
- **New member**: anyone who has just registered and has not joined an event yet.

A person's role is set per event. The same person can coordinate one event and volunteer at another.

## Features available today

### Account and login

- Register with name, email, and password. Passwords are stored as secure hashes (BCrypt).
- Log in and stay logged in with a token (JWT) that expires after 2 hours.
- After login, each person is sent to the right home page for their role.
- If an admin has deactivated your account, you cannot log in. You can send a **reactivation request**
  from the login screen, and an admin decides on it.

### Getting involved (new members)

- See the list of events that are open for joining and send a **join request** with a short message.
- **Propose a new event** (title, venue, dates, and matching strategy). If an admin approves it,
  the event is created and you become its coordinator.
- See the status of all your requests (pending, approved, or rejected) in **My requests**.
- Choose your skills in **My skills**.

### Coordinator

- Dashboard and list of the events you coordinate.
- Create and edit events, pick a matching strategy (Least loaded, Skill priority, or Fairness balanced),
  and close an event.
- Add, edit, and cancel shifts. Each shift has a title, start and end time, number of people needed,
  and an optional required skill.
- Cancelling a shift frees all the places that were booked on it. A shift that has already started cannot
  be cancelled.
- When you edit a shift, the app warns you about volunteers who no longer fit it.
- Approve or reject join requests for your events. Approved people become volunteers on that event.
- Event status updates by date: **Scheduled**, **In progress**, **Completed**, or **Closed**.
  Completed and closed events cannot be changed.
- **Coverage** dashboard: filled versus required places per shift, with understaffed shifts highlighted.
- **Hours per volunteer** report, so you can see whether the workload is fair.
- An understaffed alert when a shift starts within 24 hours and is not full.

### Volunteer

- Dashboard with your events.
- Update your profile name.
- Set your weekly **availability** (which days and times you are free).
- See **open shifts** in your events. A shift only appears if you are allowed to take it under all the rules
  listed below.
- **My shifts**: accept or decline pending assignments and see hours this week.
- A **shift reminder** in the notification bell when a confirmed shift starts within the reminder lead hours.

### Platform admin

- **Users**: see all users, make someone an admin or remove admin rights, and activate or deactivate
  accounts. The app always keeps at least one active admin.
- **Skills**: add, rename, and retire skills. A retired skill cannot be picked for new shifts.
- **Rule settings**: change the limits used by the shift rules.
- **Reactivation requests**: approve or reject requests from deactivated users.
- **Event proposals**: approve or reject new event ideas from members.
- **Cross-event report**: coverage and hours across every event.
- **Audit log**: read-only history of assignment actions, filterable by actor, action and date.

### Shift rules

Before a shift is shown to a volunteer, the app checks these rules:

| Rule              | What it checks                                                        |
| ----------------- | --------------------------------------------------------------------- |
| Shift capacity    | The shift still has free places                                       |
| Required skill    | The volunteer has the skill the shift needs                           |
| Availability      | The shift is inside the volunteer's free time                         |
| No overlap        | The volunteer is not already booked at the same time                  |
| Max hours per day | The volunteer does not go over the daily hour limit (default 8 hours) |
| Minimum rest gap  | There is enough rest between two shifts (default 30 minutes)          |

## How to run locally

### 1. Install the tools

| Tool                                                                    | Version used                             |
| ----------------------------------------------------------------------- | ---------------------------------------- |
| [.NET SDK](https://dotnet.microsoft.com/download)                       | 10.0                                     |
| [Node.js](https://nodejs.org/)                                          | 22 LTS (Angular 19 needs 18.19 or newer) |
| SQL Server LocalDB (installed with Visual Studio) or any SQL Server      | Any recent version                       |
| Entity Framework CLI                                                    | `dotnet tool install --global dotnet-ef` |
| Visual Studio 2026 (optional, easiest way to run the API)               | With the "ASP.NET and web" workload      |

Check that the tools work:

```powershell
dotnet --version
node --version
dotnet ef --version
```

### 2. Get the code

```powershell
git clone <repository-url>
cd "1. FairShift"
```

### 3. Create the database

The API uses this connection string by default (in `fairshift-api/FairShift.WebAPI/appsettings.json`):

```text
Server=(localdb)\mssqllocaldb;Database=FairShiftDb;Trusted_Connection=True;...
```

If you use a different SQL Server, change `ConnectionStrings:FairShiftDb` in that file.

Then create the tables by applying the migrations:

```powershell
cd fairshift-api
dotnet ef database update --project FairShift.WebAPI.Repository --startup-project FairShift.WebAPI
```

### 4. Run the API

The frontend expects the API at `https://localhost:44347/api`
(see `fairshift-frontend/src/environments/environment.ts`).

**Option A: Visual Studio (matches the frontend setting)**

1. Open `fairshift-api/fairshift-api.sln`.
2. Set `FairShift.WebAPI` as the startup project.
3. Choose the **IIS Express** profile and press **F5**.
4. Swagger opens at `https://localhost:44347/swagger`.

**Option B: Command line**

```powershell
dotnet dev-certs https --trust
cd fairshift-api
dotnet run --project FairShift.WebAPI --launch-profile https
```

The API now runs at `https://localhost:7073` and Swagger is at `https://localhost:7073/swagger`.
Before starting the frontend, change `apiBaseUrl` in `fairshift-frontend/src/environments/environment.ts`
to `https://localhost:7073/api`.

### 5. Run the frontend

Open a second terminal:

```powershell
cd fairshift-frontend
npm install
npm start
```

Open `http://localhost:4200` in your browser.

The API only accepts browser calls from `http://localhost:4200` and `http://localhost:52329`.
If you run the frontend on another port, add it to `Cors:AllowedOrigins` in `appsettings.json`.

### 6. Create the first admin

The database starts empty and there is no built-in admin account.

1. Register a new user from the app.
2. Make that user an admin with SQL (for example in SQL Server Object Explorer or SSMS):

   ```sql
   UPDATE [User] SET IsPlatformAdmin = 1 WHERE Email = 'your.email@example.com';
   ```

   Emails are saved in lowercase, so type the email in lowercase.
3. Log out and log in again. You now see the admin pages.

From there, the admin can add skills, approve event proposals (which creates coordinators), and manage users.

## Running the tests

Backend unit tests (xUnit):

```powershell
cd fairshift-api
dotnet test
```

Frontend unit tests (Karma and Jasmine, needs Chrome):

```powershell
cd fairshift-frontend
npm test
```

## Notes

- The JWT signing key in `appsettings.json` is for local development only. Use a different secret key
  in any shared or real environment.
- Swagger is only turned on in the Development environment.
