-- Day 7 manual-test fixture. Safe to re-run: rebuilds only "Day 7 Test Fest".
-- Tech Fest 2027 is left Closed so MT-11 can use it.

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

UPDATE RuleSetting SET Value = N'30' WHERE [Key] = N'MinRestGapMinutes';
UPDATE RuleSetting SET Value = N'8' WHERE [Key] = N'MaxHoursPerDay';
UPDATE RuleSetting SET Value = N'24' WHERE [Key] = N'AcceptWithinHours';

DECLARE @Now DATETIME2 = SYSUTCDATETIME();
DECLARE @EventId INT = (SELECT Id FROM Event WHERE Title = N'Day 7 Test Fest');

IF @EventId IS NOT NULL
BEGIN
    DELETE FROM Assignment WHERE ShiftId IN (SELECT Id FROM Shift WHERE EventId = @EventId);
    DELETE FROM Shift WHERE EventId = @EventId;
    DELETE FROM EventMember WHERE EventId = @EventId;
    DELETE FROM Event WHERE Id = @EventId;
END

INSERT INTO Event (Title, Venue, StartDate, EndDate, MatchingStrategy, Status, CreatedByUserId, CreatedAt)
VALUES (N'Day 7 Test Fest', N'Test Hall', '2026-12-26', '2026-12-28', N'LeastLoaded', N'InProgress', 2, @Now);

SET @EventId = SCOPE_IDENTITY();

INSERT INTO EventMember (EventId, UserId, Role, CreatedAt)
VALUES
    (@EventId, 2, N'Coordinator', @Now), -- Karan
    (@EventId, 3, N'Volunteer', @Now),   -- Rahul
    (@EventId, 4, N'Volunteer', @Now),   -- Priya
    (@EventId, 6, N'Volunteer', @Now),   -- Volunteer 01
    (@EventId, 7, N'Volunteer', @Now),   -- Volunteer 02
    (@EventId, 8, N'Volunteer', @Now);   -- Volunteer 03

-- Sat/Sun/Mon 08:00-20:00 so every seeded shift sits inside availability.
INSERT INTO AvailabilityWindow (UserId, DayOfWeek, StartTime, EndTime)
SELECT v.UserId, d.DayOfWeek, CAST('08:00' AS time), CAST('20:00' AS time)
FROM (VALUES (3), (4), (6), (7), (8)) AS v(UserId)
CROSS JOIN (VALUES (6), (0), (1)) AS d(DayOfWeek) -- Sat, Sun, Mon
WHERE NOT EXISTS (
    SELECT 1
    FROM AvailabilityWindow w
    WHERE w.UserId = v.UserId
      AND w.DayOfWeek = d.DayOfWeek
      AND w.StartTime <= CAST('08:00' AS time)
      AND w.EndTime >= CAST('20:00' AS time)
);

DECLARE @CampusSetupId INT, @RegistrationAmId INT, @FirstAidId INT, @MorningSetupId INT;
DECLARE @CrowdGateId INT, @RegistrationPmId INT, @HospitalityId INT, @LongFirstAidId INT;

INSERT INTO Shift (EventId, Title, StartTime, EndTime, RequiredSkillId, Headcount, IsCancelled, CreatedAt)
VALUES (@EventId, N'Campus Setup', '2026-12-26 09:00', '2026-12-26 13:00', NULL, 2, 0, @Now);
SET @CampusSetupId = SCOPE_IDENTITY();

INSERT INTO Shift (EventId, Title, StartTime, EndTime, RequiredSkillId, Headcount, IsCancelled, CreatedAt)
VALUES (@EventId, N'Registration Desk AM', '2026-12-27 09:00', '2026-12-27 13:00', 2, 3, 0, @Now);
SET @RegistrationAmId = SCOPE_IDENTITY();

INSERT INTO Shift (EventId, Title, StartTime, EndTime, RequiredSkillId, Headcount, IsCancelled, CreatedAt)
VALUES (@EventId, N'First-aid Desk', '2026-12-27 09:00', '2026-12-27 13:00', 1, 1, 0, @Now);
SET @FirstAidId = SCOPE_IDENTITY();

INSERT INTO Shift (EventId, Title, StartTime, EndTime, RequiredSkillId, Headcount, IsCancelled, CreatedAt)
VALUES (@EventId, N'Morning Setup', '2026-12-27 08:00', '2026-12-27 12:00', NULL, 1, 0, @Now);
SET @MorningSetupId = SCOPE_IDENTITY();

INSERT INTO Shift (EventId, Title, StartTime, EndTime, RequiredSkillId, Headcount, IsCancelled, CreatedAt)
VALUES (@EventId, N'Crowd Gate', '2026-12-27 14:00', '2026-12-27 18:00', 3, 1, 0, @Now);
SET @CrowdGateId = SCOPE_IDENTITY();

INSERT INTO Shift (EventId, Title, StartTime, EndTime, RequiredSkillId, Headcount, IsCancelled, CreatedAt)
VALUES (@EventId, N'Registration Desk PM', '2026-12-27 14:00', '2026-12-27 17:00', 2, 2, 0, @Now);
SET @RegistrationPmId = SCOPE_IDENTITY();

INSERT INTO Shift (EventId, Title, StartTime, EndTime, RequiredSkillId, Headcount, IsCancelled, CreatedAt)
VALUES (@EventId, N'Hospitality Desk', '2026-12-27 14:00', '2026-12-27 17:00', 5, 2, 0, @Now);
SET @HospitalityId = SCOPE_IDENTITY();

INSERT INTO Shift (EventId, Title, StartTime, EndTime, RequiredSkillId, Headcount, IsCancelled, CreatedAt)
VALUES (@EventId, N'Long First-aid', '2026-12-28 09:00', '2026-12-28 18:00', 1, 1, 0, @Now);
SET @LongFirstAidId = SCOPE_IDENTITY();

-- MT-01 / S46: Rahul already worked 4 confirmed hours this week. Shift has ended, so My Shifts stays empty of upcoming rows.
INSERT INTO Assignment (ShiftId, VolunteerId, Status, AssignedByUserId, CreatedAt, RespondedAt)
VALUES (@CampusSetupId, 3, N'Confirmed', 2, @Now, @Now);

-- MT-04 / S40: Priya can decline this pending place.
INSERT INTO Assignment (ShiftId, VolunteerId, Status, AssignedByUserId, CreatedAt, ResponseDeadline)
VALUES (@FirstAidId, 4, N'Pending', 2, @Now, DATEADD(HOUR, 24, @Now));

-- MT-08 / S26: Volunteer 01 already has 4 hours; Crowd Gate should go to Volunteer 03.
INSERT INTO Assignment (ShiftId, VolunteerId, Status, AssignedByUserId, CreatedAt, RespondedAt)
VALUES (@MorningSetupId, 6, N'Confirmed', 2, @Now, @Now);

-- MT-06 / MT-07 / S54: overdue pending. Opening My Shifts or Shift Detail expires it.
INSERT INTO Assignment (ShiftId, VolunteerId, Status, AssignedByUserId, CreatedAt, ResponseDeadline)
VALUES (@HospitalityId, 8, N'Pending', 2, DATEADD(HOUR, -26, @Now), DATEADD(HOUR, -2, @Now));

COMMIT TRANSACTION;

SELECT @EventId AS Day7EventId;
SELECT Id, Title, StartTime, EndTime, Headcount FROM Shift WHERE EventId = @EventId ORDER BY StartTime, Title;
SELECT a.Id, s.Title, a.VolunteerId, a.Status, a.ResponseDeadline
FROM Assignment a
JOIN Shift s ON s.Id = a.ShiftId
WHERE s.EventId = @EventId
ORDER BY a.Id;
