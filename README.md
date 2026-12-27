# FairShift

FairShift is a web app for planning volunteer shifts at events. Coordinators create events and shifts,
volunteers say when they are free and what skills they have, and the app shows each volunteer only the
shifts they can actually take, without breaking fairness and safety rules.

The project has two parts:

| Folder               | What it is                                                         |
| -------------------- | ------------------------------------------------------------------ |
| `fairshift-api`      | Backend REST API built with ASP.NET Core (.NET 10) and SQL Server   |
| `fairshift-frontend` | Frontend web app built with Angular 19 and Angular Material         |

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
