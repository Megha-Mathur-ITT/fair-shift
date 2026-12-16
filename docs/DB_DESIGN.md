# FairShift — Database Design

**Status:** Design only — awaiting confirmation before entities, DbContext, or migrations.  
**Sources:** `docs/problem-statement.docx` (F01–F28, BR-01…BR-14, S01–S55), mentor locks in `PLAN.md`.  
**Stack:** .NET + EF Core + SQL Server LocalDB.  
**Physical project note:** Current repo layout places entities under `FairShift.WebApi.Repository/Entities` (DCI-style). Your brief names `FairShift.Domain` / `FairShift.Infrastructure` — schema below is project-agnostic; confirm project names in §8.

---

## Design summary

| Choice | Decision |
|--------|----------|
| PK type | **`int` IDENTITY** everywhere (see justification below) |
| Date/time | All `datetime2` stored in **UTC** |
| Enums | Stored as **string** (`nvarchar`) for readability in demos/Swagger/SQL |
| Roles | **No global `Role` column.** Platform Admin = `User.IsPlatformAdmin`. Coordinator/Volunteer = `EventMember.Role` (F03, F26, BR-07) |
| Starting-point rename | `VolunteerSkill` → **`UserSkill`** (same person can also be Coordinator on another event) |
| Extra tables (required by doc) | **`EventMember`** (F26), **`ReactivationRequest`** (F28, BR-14) |

**Why `int` PKs:** Two-week LocalDB demo; shorter FKs/indexes; simpler seed IDs in scripts and mentor walkthroughs. Guids add no security benefit here (IDs are not secrets). Cross-DB merge is out of scope.

---

## 1. Table list

Conventions unless noted: table names singular PascalCase in EF, plural optional in SQL — this doc uses **PascalCase singular** table names matching entities. Column types are SQL Server.

### 1.1 `User`

| Column | Type | Null | Default | Notes |
|--------|------|------|---------|-------|
| Id | `int` IDENTITY | NO | — | PK |
| Name | `nvarchar(120)` | NO | — | |
| Email | `nvarchar(256)` | NO | — | unique, case-insensitive via collation or normalized store |
| PasswordHash | `nvarchar(200)` | NO | — | BCrypt |
| IsPlatformAdmin | `bit` | NO | `0` | Platform-wide Admin (F04); not an event role |
| AccountStatus | `nvarchar(20)` | NO | `'Active'` | `Active` \| `Inactive` (BR-14) |
| LastLoginAt | `datetime2` | YES | NULL | |
| CreatedAt | `datetime2` | NO | `SYSUTCDATETIME()` | |
| UpdatedAt | `datetime2` | YES | NULL | set on profile / status / admin flag changes |

**Constraints**
- PK: `PK_User (Id)`
- UQ: `UQ_User_Email (Email)`
- CK: `CK_User_AccountStatus` — `AccountStatus IN ('Active','Inactive')`

**Indexes**
| Index | Columns | Reason |
|-------|---------|--------|
| `UQ_User_Email` | Email | Login lookup (F02) |
| `IX_User_AccountStatus` | AccountStatus | Admin user list filter; exclude Inactive from matching (BR-14, S52) |
| `IX_User_IsPlatformAdmin` | IsPlatformAdmin | BR-08 “last Active Admin” check |

---

### 1.2 `ReactivationRequest` *(added — F28, S55)*

| Column | Type | Null | Default | Notes |
|--------|------|------|---------|-------|
| Id | `int` IDENTITY | NO | — | PK |
| UserId | `int` | NO | — | FK → User |
| Message | `nvarchar(500)` | YES | NULL | optional user note |
| Status | `nvarchar(20)` | NO | `'Pending'` | Pending / Approved / Rejected |
| CreatedAt | `datetime2` | NO | `SYSUTCDATETIME()` | |
| ReviewedByUserId | `int` | YES | NULL | FK → User (Admin) |
| ReviewedAt | `datetime2` | YES | NULL | |
| AdminNote | `nvarchar(500)` | YES | NULL | |

**Constraints**
- PK: `PK_ReactivationRequest (Id)`
- FK: `FK_ReactivationRequest_User` → `User(Id)` **RESTRICT**
- FK: `FK_ReactivationRequest_Reviewer` → `User(Id)` **RESTRICT**
- CK: `CK_ReactivationRequest_Status` — `Status IN ('Pending','Approved','Rejected')`

**Indexes**
| Index | Columns | Reason |
|-------|---------|--------|
| `IX_ReactivationRequest_Status_CreatedAt` | Status, CreatedAt | Admin pending queue |
| `IX_ReactivationRequest_UserId` | UserId | History per user; optional “already Pending” check |

**Service rule (not DB):** at most one `Pending` request per user (enforce in service or filtered unique index if desired).

---

### 1.3 `EventMember` *(added — F26, BR-07; replaces global Role)*

| Column | Type | Null | Default | Notes |
|--------|------|------|---------|-------|
| EventId | `int` | NO | — | PK part, FK → Event |
| UserId | `int` | NO | — | PK part, FK → User |
| Role | `nvarchar(20)` | NO | — | `Coordinator` \| `Volunteer` |
| CreatedAt | `datetime2` | NO | `SYSUTCDATETIME()` | |

**Constraints**
- PK: `PK_EventMember (EventId, UserId)` — one membership row per user per event (role is single-valued)
- FK → Event **CASCADE** (event gone ⇒ memberships gone)
- FK → User **RESTRICT** (cannot delete user with memberships; deactivate instead — BR-14)
- CK: `CK_EventMember_Role` — `Role IN ('Coordinator','Volunteer')`

**Indexes**
| Index | Columns | Reason |
|-------|---------|--------|
| `IX_EventMember_UserId` | UserId | JWT membership load; “events I coordinate / volunteer on” |
| `IX_EventMember_EventId_Role` | EventId, Role | List coordinators/volunteers for an event; auto-assign candidate pool |

---

### 1.4 `Skill`

| Column | Type | Null | Default | Notes |
|--------|------|------|---------|-------|
| Id | `int` IDENTITY | NO | — | PK |
| Name | `nvarchar(80)` | NO | — | display |
| Code | `nvarchar(40)` | NO | — | stable code e.g. `FIRST_AID` |
| IsActive | `bit` | NO | `1` | soft-retire (S11); no hard delete |
| CreatedAt | `datetime2` | NO | `SYSUTCDATETIME()` | |

**Constraints**
- PK: `PK_Skill (Id)`
- UQ: `UQ_Skill_Code (Code)`
- UQ: `UQ_Skill_Name (Name)` (optional but useful)

**Indexes:** unique on Code (and Name) covers catalog lookups.

---

### 1.5 `UserSkill` *(starting point: VolunteerSkill)*

| Column | Type | Null | Default | Notes |
|--------|------|------|---------|-------|
| UserId | `int` | NO | — | PK part, FK → User |
| SkillId | `int` | NO | — | PK part, FK → Skill |

**Constraints**
- PK: `PK_UserSkill (UserId, SkillId)`
- FK → User **CASCADE** (user skills removed with user — rare; prefer Inactive)
- FK → Skill **RESTRICT** (cannot delete skill in use; retire via `IsActive`)

**Indexes**
| Index | Columns | Reason |
|-------|---------|--------|
| `IX_UserSkill_SkillId` | SkillId | SkillPriority / open-shift match by skill |

---

### 1.6 `AvailabilityWindow`

| Column | Type | Null | Default | Notes |
|--------|------|------|---------|-------|
| Id | `int` IDENTITY | NO | — | PK |
| UserId | `int` | NO | — | FK → User |
| DayOfWeek | `tinyint` | NO | — | 0=Sunday … 6=Saturday (BCL) |
| StartTime | `time` | NO | — | local-of-day window (see §8) |
| EndTime | `time` | NO | — | must be > StartTime (same-day windows only for v1) |

**Constraints**
- PK: `PK_AvailabilityWindow (Id)`
- FK → User **CASCADE**
- CK: `CK_Availability_DayOfWeek` — `DayOfWeek BETWEEN 0 AND 6`
- CK: `CK_Availability_TimeOrder` — `EndTime > StartTime`

**Indexes**
| Index | Columns | Reason |
|-------|---------|--------|
| `IX_AvailabilityWindow_UserId_DayOfWeek` | UserId, DayOfWeek | BR-06 / open-shifts / assign validation |

**Not enforced in DB:** overlapping windows for the same user/day (service can merge or reject). Overnight windows (e.g. 22:00–02:00) out of scope for v1.

---

### 1.7 `Event`

| Column | Type | Null | Default | Notes |
|--------|------|------|---------|-------|
| Id | `int` IDENTITY | NO | — | PK |
| Title | `nvarchar(160)` | NO | — | |
| Venue | `nvarchar(160)` | NO | — | |
| StartDate | `date` | NO | — | event calendar date (inclusive) |
| EndDate | `date` | NO | — | |
| MatchingStrategy | `nvarchar(40)` | NO | `'LeastLoaded'` | F08 |
| Status | `nvarchar(20)` | NO | `'Open'` | Open \| Closed (BR-09) |
| CreatedByUserId | `int` | NO | — | FK → User (audit) |
| CreatedAt | `datetime2` | NO | `SYSUTCDATETIME()` | |
| UpdatedAt | `datetime2` | YES | NULL | |
| ClosedAt | `datetime2` | YES | NULL | set when Closed |

**Constraints**
- PK: `PK_Event (Id)`
- FK → User (CreatedBy) **RESTRICT**
- CK: `CK_Event_DateOrder` — `EndDate >= StartDate`
- CK: `CK_Event_Status` — `Status IN ('Open','Closed')`
- CK: `CK_Event_MatchingStrategy` — `MatchingStrategy IN ('LeastLoaded','SkillPriority','FairnessBalanced')`

**Indexes**
| Index | Columns | Reason |
|-------|---------|--------|
| `IX_Event_Status_StartDate` | Status, StartDate | Coordinator/Admin lists |
| `IX_Event_CreatedByUserId` | CreatedByUserId | optional ownership queries |

---

### 1.8 `Shift`

| Column | Type | Null | Default | Notes |
|--------|------|------|---------|-------|
| Id | `int` IDENTITY | NO | — | PK |
| EventId | `int` | NO | — | FK → Event |
| Title | `nvarchar(160)` | NO | — | |
| StartTime | `datetime2` | NO | — | **UTC** |
| EndTime | `datetime2` | NO | — | **UTC** |
| RequiredSkillId | `int` | YES | NULL | NULL = no skill required (A9) |
| Headcount | `int` | NO | — | ≥ 1 (BR-12) |
| IsCancelled | `bit` | NO | `0` | soft cancel (A7) |
| CreatedAt | `datetime2` | NO | `SYSUTCDATETIME()` | |
| UpdatedAt | `datetime2` | YES | NULL | |

**Constraints**
- PK: `PK_Shift (Id)`
- FK → Event **CASCADE**
- FK → Skill **RESTRICT** (NULL allowed)
- CK: `CK_Shift_TimeOrder` — `EndTime > StartTime`
- CK: `CK_Shift_Headcount` — `Headcount >= 1`

**Indexes**
| Index | Columns | Reason |
|-------|---------|--------|
| `IX_Shift_EventId_StartTime` | EventId, StartTime | Event shift list; coverage |
| `IX_Shift_RequiredSkillId` | RequiredSkillId | Open-shift skill filter (INCLUDE only active needed in query) |
| `IX_Shift_StartTime_EndTime` | StartTime, EndTime | Understaffed window (BR-11); reminders (BR-10) |

**Service (not DB):** Start/End must fall within Event.StartDate/EndDate (BR-12) — date-boundary check is awkward as a pure CK across tables without trigger.

---

### 1.9 `Assignment`

| Column | Type | Null | Default | Notes |
|--------|------|------|---------|-------|
| Id | `int` IDENTITY | NO | — | PK |
| ShiftId | `int` | NO | — | FK → Shift |
| VolunteerId | `int` | NO | — | FK → User |
| Status | `nvarchar(20)` | NO | — | see enums |
| AssignedByUserId | `int` | YES | NULL | NULL = self-apply; else coordinator |
| CreatedAt | `datetime2` | NO | `SYSUTCDATETIME()` | |
| ResponseDeadline | `datetime2` | YES | NULL | set for Pending (BR-13) |
| RespondedAt | `datetime2` | YES | NULL | Accept/Decline time |
| UpdatedAt | `datetime2` | YES | NULL | status transitions |

**Constraints**
- PK: `PK_Assignment (Id)`
- FK → Shift **CASCADE**
- FK → User (Volunteer) **RESTRICT**
- FK → User (AssignedBy) **RESTRICT**
- CK: `CK_Assignment_Status` — `Status IN ('Pending','Confirmed','Declined','Expired','Removed')`

**Duplicate prevention (required)**

Same volunteer must not hold two **slot-holding** rows on the same shift. Slot-holding statuses: `Pending`, `Confirmed`. After `Declined` / `Expired` / `Removed`, a new assignment may be created.

```sql
CREATE UNIQUE INDEX UX_Assignment_Shift_Volunteer_Active
ON Assignment (ShiftId, VolunteerId)
WHERE Status IN ('Pending', 'Confirmed');
```

**Indexes**
| Index | Columns | Reason |
|-------|---------|--------|
| `UX_Assignment_Shift_Volunteer_Active` | ShiftId, VolunteerId (filtered) | No double-book same shift (active) |
| `IX_Assignment_VolunteerId_Status` | VolunteerId, Status | My Shifts; hours; overlap scans |
| `IX_Assignment_ShiftId_Status` | ShiftId, Status | Coverage filled count; capacity |
| `IX_Assignment_Status_ResponseDeadline` | Status, ResponseDeadline | Expire Pending (S54) |

---

### 1.10 `RuleSetting`

Key-value Admin config (F06). Prefer **multiple rows** (one per key) over a wide single row so new keys do not require schema changes.

| Column | Type | Null | Default | Notes |
|--------|------|------|---------|-------|
| Id | `int` IDENTITY | NO | — | PK |
| [Key] | `nvarchar(64)` | NO | — | e.g. `MaxHoursPerDay` |
| Value | `nvarchar(64)` | NO | — | store as string; parse in service |
| UpdatedAt | `datetime2` | YES | NULL | |
| UpdatedByUserId | `int` | YES | NULL | FK → User |

**Constraints**
- PK: `PK_RuleSetting (Id)`
- UQ: `UQ_RuleSetting_Key ([Key])`
- FK UpdatedBy → User **RESTRICT**

**Seed keys**

| Key | Value | Used by |
|-----|-------|---------|
| `MaxHoursPerDay` | `8` | BR-02 |
| `MinRestGapMinutes` | `30` | BR-03 |
| `ReminderLeadHours` | `24` | BR-10 |
| `AcceptWithinHours` | `24` | BR-13 / F27 |

---

### 1.11 `Notification`

| Column | Type | Null | Default | Notes |
|--------|------|------|---------|-------|
| Id | `int` IDENTITY | NO | — | PK |
| UserId | `int` | NO | — | recipient |
| Type | `nvarchar(40)` | NO | — | NotificationType |
| Title | `nvarchar(160)` | NO | — | |
| Body | `nvarchar(1000)` | NO | — | |
| IsRead | `bit` | NO | `0` | |
| RelatedEntityType | `nvarchar(40)` | YES | NULL | e.g. `Assignment`, `Shift` |
| RelatedEntityId | `int` | YES | NULL | polymorphic soft ref (no FK) |
| CreatedAt | `datetime2` | NO | `SYSUTCDATETIME()` | |

**Constraints**
- PK: `PK_Notification (Id)`
- FK → User **CASCADE**
- CK: type set (see enums)

**Indexes**
| Index | Columns | Reason |
|-------|---------|--------|
| `IX_Notification_UserId_IsRead_CreatedAt` | UserId, IsRead, CreatedAt DESC | Inbox / unread bell |

No FK on `RelatedEntityId` — keeps notifications after soft-cancel; avoids cascade complexity.

---

### 1.12 `AuditLog`

| Column | Type | Null | Default | Notes |
|--------|------|------|---------|-------|
| Id | `bigint` IDENTITY | NO | — | PK (grows fastest) |
| ActorUserId | `int` | YES | NULL | NULL = system job |
| Action | `nvarchar(64)` | NO | — | e.g. `Assignment.Created`, `Event.Closed` |
| EntityType | `nvarchar(40)` | NO | — | |
| EntityId | `nvarchar(64)` | NO | — | string to allow composite keys later |
| Details | `nvarchar(max)` | YES | NULL | JSON or short prose |
| CreatedAt | `datetime2` | NO | `SYSUTCDATETIME()` | |

**Constraints**
- PK: `PK_AuditLog (Id)`
- FK Actor → User **SET NULL** (retain log if user row ever removed)

**Indexes**
| Index | Columns | Reason |
|-------|---------|--------|
| `IX_AuditLog_CreatedAt` | CreatedAt DESC | Admin timeline (S49) |
| `IX_AuditLog_EntityType_EntityId` | EntityType, EntityId | Entity history |
| `IX_AuditLog_ActorUserId_CreatedAt` | ActorUserId, CreatedAt | “What did Anita do?” |

---

## 2. Enums (storage)

**Recommendation: store as `nvarchar` strings** (EF `HasConversion<string>()`). Reasons: readable LocalDB rows during mentor demos, clearer Swagger examples, no ordinal drift. Values are short; index cardinality is tiny.

| Enum | Values | Stored on | Notes |
|------|--------|-----------|-------|
| ~~`Role`~~ | — | — | **Not a user column.** Use `IsPlatformAdmin` + `EventRole` |
| `EventRole` | `Coordinator`, `Volunteer` | `EventMember.Role` | F26 |
| `AccountStatus` | `Active`, `Inactive` | `User.AccountStatus` | BR-14; no `Blocked` |
| `EventStatus` | `Open`, `Closed` | `Event.Status` | BR-09 |
| `MatchingStrategy` | `LeastLoaded`, `SkillPriority`, `FairnessBalanced` | `Event.MatchingStrategy` | F08 / F13–F15 |
| `AssignmentStatus` | `Pending`, `Confirmed`, `Declined`, `Expired`, `Removed` | `Assignment.Status` | BR-13; Pending holds slot |
| `ReactivationRequestStatus` | `Pending`, `Approved`, `Rejected` | `ReactivationRequest.Status` | F28 |
| `NotificationType` | `AssignmentCreated`, `ShiftReminder`, `UnderstaffedAlert`, `DeclinedOrRemoved`, `AssignmentExpired` | `Notification.Type` | F19 |
| `DayOfWeek` | `0`–`6` | `AvailabilityWindow.DayOfWeek` as **`tinyint`** | Match BCL; not a string enum |

**Slot-holding statuses** (count toward capacity / coverage / overlap): `Pending`, `Confirmed`.  
**Non-holding:** `Declined`, `Expired`, `Removed` (history retained).

---

## 3. Relationships & delete behavior

| Relationship | Cardinality | On delete | Reasoning |
|--------------|-------------|-----------|-----------|
| User → EventMember | 1:M | **RESTRICT** on User | Prefer Inactive over delete (BR-14 data retained) |
| Event → EventMember | 1:M | **CASCADE** | Memberships meaningless without event |
| User → UserSkill | 1:M | CASCADE | Junction only |
| Skill → UserSkill | 1:M | **RESTRICT** | Retire skill (`IsActive=0`), don’t hard-delete |
| User → AvailabilityWindow | 1:M | CASCADE | Owned by volunteer |
| User → Event (CreatedBy) | 1:M | **RESTRICT** | Keep creator audit |
| Event → Shift | 1:M | **CASCADE** | Shifts belong to event |
| Skill → Shift (Required) | 1:M | **RESTRICT** | Soft-retire skill; existing shifts keep FK |
| Shift → Assignment | 1:M | **CASCADE** | Assignments belong to shift |
| User → Assignment (Volunteer) | 1:M | **RESTRICT** | Don’t wipe history via user delete |
| User → Assignment (AssignedBy) | 1:M | **RESTRICT** | Same |
| User → Notification | 1:M | CASCADE | Inbox is user-owned |
| User → AuditLog (Actor) | 1:M | **SET NULL** | Preserve audit if actor removed |
| User → ReactivationRequest | 1:M | **RESTRICT** | Keep request history |
| User ↔ User (many events) | M:N via EventMember | — | Dual role S51 |

**Many-to-many**
- User ↔ Skill via `UserSkill`
- User ↔ Event via `EventMember` (with payload `Role`)

**Soft vs hard**
| Entity | Approach |
|--------|----------|
| User | Soft: `AccountStatus = Inactive` |
| Skill | Soft: `IsActive = false` |
| Shift | Soft: `IsCancelled = true` |
| Event | Soft-close: `Status = Closed` (read-only; rows kept) |
| Assignment | Status transitions; **keep row** after Removed/Declined/Expired |

---

## 4. Mermaid ER diagram

```mermaid
erDiagram
  User ||--o{ EventMember : "has memberships"
  Event ||--o{ EventMember : "has members"
  User ||--o{ UserSkill : "has"
  Skill ||--o{ UserSkill : "held by"
  User ||--o{ AvailabilityWindow : "owns"
  User ||--o{ Event : "creates"
  Event ||--o{ Shift : "contains"
  Skill ||--o{ Shift : "required by"
  Shift ||--o{ Assignment : "filled by"
  User ||--o{ Assignment : "volunteer"
  User ||--o{ Notification : "receives"
  User ||--o{ AuditLog : "acts"
  User ||--o{ ReactivationRequest : "requests"
  User ||--o{ RuleSetting : "updates"

  User {
    int Id PK
    nvarchar Name
    nvarchar Email UK
    nvarchar PasswordHash
    bit IsPlatformAdmin
    nvarchar AccountStatus
    datetime2 LastLoginAt
    datetime2 CreatedAt
    datetime2 UpdatedAt
  }

  ReactivationRequest {
    int Id PK
    int UserId FK
    nvarchar Message
    nvarchar Status
    datetime2 CreatedAt
    int ReviewedByUserId FK
    datetime2 ReviewedAt
    nvarchar AdminNote
  }

  EventMember {
    int EventId PK_FK
    int UserId PK_FK
    nvarchar Role
    datetime2 CreatedAt
  }

  Skill {
    int Id PK
    nvarchar Name
    nvarchar Code UK
    bit IsActive
    datetime2 CreatedAt
  }

  UserSkill {
    int UserId PK_FK
    int SkillId PK_FK
  }

  AvailabilityWindow {
    int Id PK
    int UserId FK
    tinyint DayOfWeek
    time StartTime
    time EndTime
  }

  Event {
    int Id PK
    nvarchar Title
    nvarchar Venue
    date StartDate
    date EndDate
    nvarchar MatchingStrategy
    nvarchar Status
    int CreatedByUserId FK
    datetime2 CreatedAt
    datetime2 UpdatedAt
    datetime2 ClosedAt
  }

  Shift {
    int Id PK
    int EventId FK
    nvarchar Title
    datetime2 StartTime
    datetime2 EndTime
    int RequiredSkillId FK
    int Headcount
    bit IsCancelled
    datetime2 CreatedAt
    datetime2 UpdatedAt
  }

  Assignment {
    int Id PK
    int ShiftId FK
    int VolunteerId FK
    nvarchar Status
    int AssignedByUserId FK
    datetime2 CreatedAt
    datetime2 ResponseDeadline
    datetime2 RespondedAt
    datetime2 UpdatedAt
  }

  RuleSetting {
    int Id PK
    nvarchar Key UK
    nvarchar Value
    datetime2 UpdatedAt
    int UpdatedByUserId FK
  }

  Notification {
    int Id PK
    int UserId FK
    nvarchar Type
    nvarchar Title
    nvarchar Body
    bit IsRead
    nvarchar RelatedEntityType
    int RelatedEntityId
    datetime2 CreatedAt
  }

  AuditLog {
    bigint Id PK
    int ActorUserId FK
    nvarchar Action
    nvarchar EntityType
    nvarchar EntityId
    nvarchar Details
    datetime2 CreatedAt
  }
```

---

## 5. Business rule mapping (BR-xx)

| BR | Rule | Schema support | Enforced where |
|----|------|----------------|----------------|
| **BR-01** | No overlapping shifts for same volunteer | Indexes on Assignment(VolunteerId, Status) + Shift times support the query | **RuleEngine only** — cannot express interval overlap as a simple UNIQUE/CK without exclusion constraints (not in SQL Server) |
| **BR-02** | Max hours per day | `RuleSetting.MaxHoursPerDay`; hours computed from Assignment⋈Shift | **RuleEngine** (config in DB) |
| **BR-03** | Min rest gap | `RuleSetting.MinRestGapMinutes` | **RuleEngine** |
| **BR-04** | Required skill | `Shift.RequiredSkillId` + `UserSkill` | **RuleEngine** (DB can join; not auto-reject inserts without trigger) |
| **BR-05** | Capacity ≤ headcount | `Shift.Headcount`; count Pending+Confirmed | **RuleEngine / service** — no safe CK without serialized counting; optional future trigger out of scope |
| **BR-06** | Availability match | `AvailabilityWindow` | **RuleEngine** — weekly `time` vs UTC shift needs app conversion |
| **BR-07** | Sign-up Active, no event roles | Default `AccountStatus='Active'`; no EventMember rows at insert | **Service** on register; schema allows empty memberships |
| **BR-08** | Last Active Admin protected | `IsPlatformAdmin` + `AccountStatus` | **Service** (count query before demote/Inactive) |
| **BR-09** | Closed event read-only | `Event.Status='Closed'` | **Service** — DB does not block Shift/Assignment writes by itself |
| **BR-10** | Reminder lead | `RuleSetting.ReminderLeadHours` | **Service / job** (deferred in PLAN A11) |
| **BR-11** | Understaffed alert | Shift times + assignment counts | **Service / job** + coverage query (A11) |
| **BR-12** | Shift in event dates; end>start; headcount≥1 | CK time order + headcount; Event dates on parent | **CK** for time/headcount; **service** for within-event-dates |
| **BR-13** | Pending + ResponseDeadline; Expired reopens | `Status`, `ResponseDeadline`; filtered unique allows re-assign | **Service** expiry; schema stores deadline |
| **BR-14** | Active/Inactive only; reactivation | CK on AccountStatus; `ReactivationRequest` | **CK** + **service** for login/assign gates and approve flow |

### What the DB must NOT pretend to enforce

These stay in **`RuleEngine` / application services**:

1. Interval **overlap** (BR-01)  
2. **Daily hour totals** (BR-02)  
3. **Rest gap** minutes (BR-03)  
4. **Skill possession** at assign time (BR-04) — schema only stores the facts  
5. **Headcount capacity** under concurrency (BR-05) — use transaction + re-read count  
6. **Availability** vs shift (BR-06) — timezone/day-of-week logic  
7. **Closed event** immutability (BR-09)  
8. **Last Admin** invariant (BR-08)  
9. **Pending expiry** side effects (BR-13)

DB **does** enforce: unique email, enum check lists, time/headcount basics, active duplicate volunteer↔shift, FKs, soft-retire paths via flags.

---

## 6. Heavy-read query plan & supporting indexes

### 6.1 Hours assigned to a volunteer per day / per event  
*(RuleEngine BR-02, LeastLoaded / FairnessBalanced)*

```text
Assignment A
  JOIN Shift S ON S.Id = A.ShiftId
WHERE A.VolunteerId = @vol
  AND A.Status IN ('Pending','Confirmed')
  AND S.IsCancelled = 0
  AND S.EventId = @eventId          -- event-scoped hours (PLAN A10)
  -- day filter: CAST(S.StartTime AT date) = @utcDay   OR range on StartTime
```

**Indexes used:** `IX_Assignment_VolunteerId_Status`, `IX_Shift_EventId_StartTime` (lookup Shift by Id is PK).  
Optional covering later: `IX_Assignment_Volunteer_Status INCLUDE (ShiftId)`.

---

### 6.2 Overlapping assignments for a volunteer in a time range (BR-01)

```text
Assignment A
  JOIN Shift S ON S.Id = A.ShiftId
WHERE A.VolunteerId = @vol
  AND A.Status IN ('Pending','Confirmed')
  AND S.IsCancelled = 0
  AND S.StartTime < @candidateEnd
  AND S.EndTime   > @candidateStart
```

**Indexes:** `IX_Assignment_VolunteerId_Status` → fetch candidate ShiftIds; PK Shift for times.  
(At demo scale ~20 vols / ~10 shifts this is trivial; index still documents intent.)

---

### 6.3 Open shifts matching skills + availability (F11, S25)

```text
Shift S
  JOIN Event E ON E.Id = S.EventId AND E.Status = 'Open'
  JOIN EventMember EM ON EM.EventId = E.Id AND EM.UserId = @vol AND EM.Role = 'Volunteer'
WHERE S.IsCancelled = 0
  AND NOT EXISTS (active Assignment for @vol on S)  -- optional UX
  AND (S.RequiredSkillId IS NULL OR EXISTS UserSkill)
  AND EXISTS AvailabilityWindow for DOW(S.StartTime) covering local time-of-day
```

**Indexes:** `IX_Shift_EventId_StartTime`, `IX_Shift_RequiredSkillId`, `IX_UserSkill` PK, `IX_AvailabilityWindow_UserId_DayOfWeek`, `IX_EventMember_UserId`.

---

### 6.4 Coverage per event (filled vs required) (F20, S45)

```text
Shift S
LEFT JOIN Assignment A
  ON A.ShiftId = S.Id AND A.Status IN ('Pending','Confirmed')
WHERE S.EventId = @eventId AND S.IsCancelled = 0
GROUP BY S.Id, S.Headcount, ...
-- Filled = COUNT(A.Id), Required = Headcount, Understaffed = Filled < Headcount
```

**Indexes:** `IX_Shift_EventId_StartTime`, `IX_Assignment_ShiftId_Status`.

---

### 6.5 Auto-assign candidates for a shift (F12–F15)

```text
EventMember EM  -- Role = Volunteer, EventId = shift.EventId
JOIN User U ON U.Id = EM.UserId AND U.AccountStatus = 'Active'
LEFT JOIN UserSkill US ON US.UserId = U.Id AND US.SkillId = @requiredSkillId
-- exclude users with active assignment on this shift (filtered unique helps)
-- RuleEngine filters overlap/hours/rest/availability
-- Strategy orders by hours (LeastLoaded / Fairness) or skill match then hours (SkillPriority)
```

**Indexes:** `IX_EventMember_EventId_Role`, `IX_User_AccountStatus`, `IX_UserSkill_SkillId`, `IX_Assignment_VolunteerId_Status`, hours query indexes in §6.1.

---

## 7. Seed data plan

Password for all Active users: `Password123!` (BCrypt at seed time).

### Skills
| Name | Code |
|------|------|
| First Aid | FIRST_AID |
| Registration | REGISTRATION |
| Crowd Management | CROWD_MGMT |
| Sound & Stage | SOUND_STAGE |
| Hospitality | HOSPITALITY |
| Logistics | LOGISTICS |

All `IsActive = 1`.

### RuleSetting
| Key | Value |
|-----|-------|
| MaxHoursPerDay | 8 |
| MinRestGapMinutes | 30 |
| ReminderLeadHours | 24 |
| AcceptWithinHours | 24 |

### Users
| Name | Email | Flags / memberships |
|------|-------|---------------------|
| Anita Rao | anita@fairshift.demo | `IsPlatformAdmin=1` |
| Karan Mehta | karan@fairshift.demo | Coordinator @ Tech Fest 2027; optional Volunteer @ Charity Drive (S51) |
| Rahul Sharma | rahul@fairshift.demo | Volunteer @ Tech Fest; skill Registration |
| Priya Nair | priya@fairshift.demo | Volunteer @ Tech Fest; skill First Aid (+ optional Hospitality) |
| vol01…vol16 | volNN@fairshift.demo | Volunteer @ Tech Fest; mixed 1–2 skills; varied weekly windows |
| Inactive User | inactive@fairshift.demo | `AccountStatus=Inactive`; no memberships |

### Event — Tech Fest 2027
- Venue: Main Campus  
- Dates: **2027-01-12 → 2027-01-14**  
- Strategy: `LeastLoaded`  
- Status: `Open`  
- CreatedBy: Karan (or Anita)

Optional second event **Charity Drive** for dual-role demo only.

### Shifts (9 — aligns with PLAN demo script)

| Title | Start (local intent → store UTC) | End | Skill | Headcount |
|-------|----------------------------------|-----|-------|-----------|
| Registration Desk AM | 12 Jan 09:00 | 13:00 | Registration | 3 |
| Registration Desk PM | 12 Jan 13:00 | 17:00 | Registration | 3 |
| First-aid Desk | 12 Jan 09:00 | 18:00 | **First Aid** | 2 |
| Gate Crowd Control | 12 Jan 08:00 | 12:00 | Crowd Management | 4 |
| Sound Check | 12 Jan 10:00 | 14:00 | Sound & Stage | 2 |
| Hospitality Desk | 13 Jan 09:00 | 13:00 | Hospitality | 3 |
| Logistics Runner | 13 Jan 13:00 | 18:00 | Logistics | 2 |
| Evening Crowd | 13 Jan 17:00 | 21:00 | Crowd Management | 4 |
| Closing Registration | 14 Jan 09:00 | 13:00 | Registration | 2 |

Same-calendar-day shifts in seed avoid midnight overlap edge cases (PLAN risk note).

### Assignments / notifications / audit
- Start **empty** assignments (demo creates Pending via auto/manual assign).  
- Optional: 1–2 sample `AuditLog` rows after seed memberships.  
- No notifications required at seed.

---

## 8. Decisions & assumptions to confirm (max 8)

1. **PK type:** Confirm **`int` IDENTITY** (recommended) vs Guid.  
2. **Project placement:** Entities in `FairShift.WebApi.Repository/Entities` (current PLAN) vs rename to `FairShift.Domain` + `FairShift.Infrastructure` as in your brief?  
3. **Availability timezone:** Windows stored as **`time` + DayOfWeek** interpreted in a single event timezone (e.g. India Standard Time) while Shift `datetime2` is UTC — OK for v1?  
4. **Assignment history:** Keep `Declined` / `Expired` / `Removed` rows and use **filtered unique** for active pairs — confirm (vs update-in-place single row).  
5. **Closed event:** Shifts/assignments remain queryable; writes blocked in **service only** — OK (no DB trigger)?  
6. **Capacity race:** Accept service-layer check inside a transaction (no capacity trigger) for the two-week scope?  
7. **Email uniqueness:** Normalize to lower-invariant in service + unique index — confirm no separate `NormalizedEmail` column.  
8. **Reactivation:** Allow only one `Pending` `ReactivationRequest` per user (service or filtered unique) — confirm.

---

## Table count vs starting point

| Starting point | Disposition |
|----------------|-------------|
| User | Keep (extended) |
| Skill | Keep |
| VolunteerSkill | Rename → **UserSkill** |
| AvailabilityWindow | Keep |
| Event | Keep |
| Shift | Keep |
| Assignment | Keep (+ filtered unique) |
| RuleSetting | Keep (key-value) |
| Notification | Keep |
| AuditLog | Keep |
| — | **Add EventMember** (F26) |
| — | **Add ReactivationRequest** (F28) |
| Global Role table/column | **Reject** — conflicts with event-based roles |

**Total tables: 12.**

---

*No EF entities, DbContext, or migrations until you confirm §8 (or explicitly say “proceed”).*
