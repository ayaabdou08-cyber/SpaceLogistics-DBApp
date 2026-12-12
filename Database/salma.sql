/* =====================================================================
   MEMBER 2 - CREW AND FLEET : additions on top of Database/SQLQuery1.sql
   Run this file AFTER SQLQuery1.sql (or paste it at the end of that file).
   It only ADDS things and can be run again safely:
     1) sample-data top-up to 20 rows per major table
     2) views for the GUI dropdowns and the reports
     3) launchpad status guard trigger (twin of the existing spacecraft one)
   No stored procedures: the forms send parameterized SQL from the C# code.
   Needs SQL Server 2017 or newer (STRING_AGG).
   ===================================================================== */
USE SpaceLogisticsDB;
GO

/* ---------------------------------------------------------------------
   1) SAMPLE DATA TOP-UP  (spacecraft 10 -> 20, launchpads 10 -> 20,
      qualifications 10 -> 24). Skips rows that already exist.
   --------------------------------------------------------------------- */
INSERT INTO SPACECRAFT (Spacecraft_Name, Model_Type, Crew_Capacity, Cargo_Cap_Kg, Op_Status)
SELECT v.n, v.m, v.c, v.k, v.s
FROM (VALUES
 (N'Ganymede Voyager',    'Deep Space Cruiser', 10, 26000.00, 'Active'),
 (N'Mercury Scout',       'Orbiter',             5,  3000.00, 'Active'),
 (N'Red Horizon',         'Deep Space Cruiser', 12, 30000.00, 'Active'),
 (N'Aquarius Tanker',     'Cargo Freighter',     3, 45000.00, 'Active'),
 (N'Dwarf Planet Hauler', 'Cargo Freighter',     4, 50000.00, 'Active'),
 (N'Icebreaker Lander',   'Lander',              6, 14000.00, 'Active'),
 (N'Helios Carrier',      'Cargo Freighter',     4, 35000.00, 'Active'),
 (N'Titan Descender',     'Lander',              6, 11000.00, 'Maintenance'),
 (N'Deep Relay Tender',   'Orbiter',             4,  6000.00, 'Active'),
 (N'Mars Rescue Ark',     'Deep Space Cruiser', 12, 22000.00, 'Active')
) AS v(n, m, c, k, s)
WHERE NOT EXISTS (SELECT 1 FROM SPACECRAFT x WHERE x.Spacecraft_Name = v.n);
GO

INSERT INTO LAUNCHPAD (Pad_Name, Spaceport_Loc, Max_Payload_Cls, Avail_Status)
SELECT v.n, v.l, v.p, v.s
FROM (VALUES
 (N'Guiana Pad ELA-3',        N'Kourou, French Guiana',        'Heavy',  'Available'),
 (N'Jiuquan Site 43',         N'Jiuquan, China',               'Heavy',  'Available'),
 (N'Vostochny Pad 1S',        N'Vostochny, Russia',            'Heavy',  'Available'),
 (N'Mahia LC-1',              N'Mahia Peninsula, New Zealand', 'Light',  'Available'),
 (N'Wallops Pad 0A',          N'Wallops Island, USA',          'Light',  'Available'),
 (N'Andoya Range Pad',        N'Andoya, Norway',               'Light',  'Available'),
 (N'Alcantara Pad VLM',       N'Alcantara, Brazil',            'Medium', 'Available'),
 (N'Naro Space Center Pad',   N'Goheung, South Korea',         'Medium', 'Under Maintenance'),
 (N'Plesetsk Site 133',       N'Plesetsk, Russia',             'Medium', 'Available'),
 (N'Red Sea Spaceport Pad 1', N'Ras Banas, Egypt',             'Heavy',  'Available')
) AS v(n, l, p, s)
WHERE NOT EXISTS (SELECT 1 FROM LAUNCHPAD x WHERE x.Pad_Name = v.n);
GO

INSERT INTO ASTRONAUT_QUALIFICATION (Astronaut_ID, Qualification)
SELECT a.Astronaut_ID, v.q
FROM (VALUES
 (N'Johansson',   'Remote Teleoperation'),
 (N'Al-Mansoori', 'Deep Space Network Operator'),
 (N'Zhang',       'Reactor Safety Certified'),
 (N'Bennett',     'Hazardous Cargo Handling'),
 (N'Rossi',       'EVA Certified'),
 (N'Dubois',      'Closed-Loop Life Support'),
 (N'Farouk',      'Flight Dynamics Certified'),
 (N'Schneider',   'Hazmat Handling'),
 (N'Okafor',      'Dust Storm Forecasting'),
 (N'Chen',        'Structural Welding'),
 (N'Silva',       'Secure Telemetry'),
 (N'Larsen',      'Cleanroom Protocol'),
 (N'Fischer',     'Cryogenics Safety'),
 (N'Haddad',      'Sample Cataloging')
) AS v(ln, q)
JOIN ASTRONAUT a ON a.Lname = v.ln
WHERE NOT EXISTS (SELECT 1 FROM ASTRONAUT_QUALIFICATION x
                  WHERE x.Astronaut_ID = a.Astronaut_ID AND x.Qualification = v.q);
GO

/* ---------------------------------------------------------------------
   2) VIEWS  (names instead of IDs for the GUI; reports)
   Already in SQLQuery1.sql and reused as they are:
     vw_AstronautDetails, vw_AstronautRosterBySpec, vw_FleetStatusSummary
   --------------------------------------------------------------------- */
CREATE OR ALTER VIEW vw_SpecializationList AS
SELECT Spec_ID, Spec_Title
FROM SPECIALIZATION;
GO

/* Astronaut grid: one row per astronaut, qualifications joined into one text */
CREATE OR ALTER VIEW vw_AstronautList AS
SELECT a.Astronaut_ID,
       a.Fname + ISNULL(' ' + a.Minit + '.', '') + ' ' + a.Lname AS Full_Name,
       a.Fname, a.Minit, a.Lname, a.DOB,
       DATEDIFF(YEAR, a.DOB, GETDATE())
         - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, a.DOB, GETDATE()), a.DOB) > CAST(GETDATE() AS DATE)
                THEN 1 ELSE 0 END                                   AS Age,
       a.Nationality, a.Years_Experience,
       CASE WHEN a.Years_Experience >= 10 THEN 'Veteran'
            WHEN a.Years_Experience >= 3  THEN 'Intermediate'
            ELSE 'Rookie' END                                       AS Experience_Level,
       a.Availability_Status,
       a.Spec_ID, s.Spec_Title,
       (SELECT STRING_AGG(q.Qualification, '; ') WITHIN GROUP (ORDER BY q.Qualification)
        FROM ASTRONAUT_QUALIFICATION q
        WHERE q.Astronaut_ID = a.Astronaut_ID)                      AS Qualifications
FROM ASTRONAUT a
JOIN SPECIALIZATION s ON s.Spec_ID = a.Spec_ID;
GO

/* Dropdown for Member 3's "assign crew" form: only astronauts who can fly */
CREATE OR ALTER VIEW vw_AstronautPicker AS
SELECT Astronaut_ID, Full_Name + ' - ' + Spec_Title AS Display_Name, Spec_ID, Years_Experience
FROM vw_AstronautList
WHERE Availability_Status = 'Available';
GO

CREATE OR ALTER VIEW vw_SpacecraftList AS
SELECT Spacecraft_ID, Spacecraft_Name, Model_Type, Crew_Capacity, Cargo_Cap_Kg, Op_Status
FROM SPACECRAFT;
GO

CREATE OR ALTER VIEW vw_LaunchpadList AS
SELECT Pad_ID, Pad_Name, Spaceport_Loc, Max_Payload_Cls, Avail_Status
FROM LAUNCHPAD;
GO

/* Dropdowns for Member 3's scheduling form */
CREATE OR ALTER VIEW vw_SpacecraftPicker AS
SELECT Spacecraft_ID,
       Spacecraft_Name + ' (' + Model_Type + ', crew ' + CAST(Crew_Capacity AS VARCHAR(5)) + ')' AS Display_Name,
       Crew_Capacity, Cargo_Cap_Kg
FROM SPACECRAFT
WHERE Op_Status = 'Active';
GO

CREATE OR ALTER VIEW vw_LaunchpadPicker AS
SELECT Pad_ID, Pad_Name + ' - ' + Spaceport_Loc AS Display_Name, Max_Payload_Cls
FROM LAUNCHPAD
WHERE Avail_Status = 'Available';
GO

/* REPORT 1a - roster, one row per astronaut, with mission load */
CREATE OR ALTER VIEW vw_AstronautRoster AS
SELECT a.Astronaut_ID, a.Full_Name, a.Spec_ID, a.Spec_Title, a.Years_Experience, a.Experience_Level,
       a.Nationality, a.Age, a.Availability_Status, a.Qualifications,
       ISNULL(l.Total_Missions, 0)  AS Total_Missions,
       ISNULL(l.Active_Missions, 0) AS Active_Or_Upcoming_Missions
FROM vw_AstronautList a
OUTER APPLY (SELECT COUNT(*) AS Total_Missions,
                    SUM(CASE WHEN m.Mission_Status IN ('Planned','Scheduled','In Progress') THEN 1 ELSE 0 END) AS Active_Missions
             FROM ASSIGNED_TO t
             JOIN MISSION m ON m.Mission_ID = t.Mission_ID
             WHERE t.Astronaut_ID = a.Astronaut_ID) l;
GO

/* REPORT 1b - roster by specialization AND experience band
   (complements the existing vw_AstronautRosterBySpec, which has totals only) */
CREATE OR ALTER VIEW vw_AstronautExperienceBands AS
SELECT s.Spec_ID, s.Spec_Title,
       COUNT(a.Astronaut_ID)                                                AS Astronauts,
       SUM(CASE WHEN a.Availability_Status = 'Available' THEN 1 ELSE 0 END) AS Available_Now,
       SUM(CASE WHEN a.Years_Experience < 3 THEN 1 ELSE 0 END)              AS Rookies,
       SUM(CASE WHEN a.Years_Experience BETWEEN 3 AND 9 THEN 1 ELSE 0 END)  AS Intermediate,
       SUM(CASE WHEN a.Years_Experience >= 10 THEN 1 ELSE 0 END)            AS Veterans,
       CAST(AVG(CAST(a.Years_Experience AS DECIMAL(5,2))) AS DECIMAL(5,2))  AS Avg_Experience,
       MAX(a.Years_Experience)                                              AS Max_Experience
FROM SPECIALIZATION s
LEFT JOIN ASTRONAUT a ON a.Spec_ID = s.Spec_ID
GROUP BY s.Spec_ID, s.Spec_Title;
GO

/* REPORT 2a - fleet status / utilization, one row per spacecraft */
CREATE OR ALTER VIEW vw_FleetStatus AS
SELECT sc.Spacecraft_ID, sc.Spacecraft_Name, sc.Model_Type, sc.Crew_Capacity, sc.Cargo_Cap_Kg, sc.Op_Status,
       x.Total_Missions,
       ISNULL(x.Completed_Missions, 0) AS Completed_Missions,
       ISNULL(x.Running_Missions, 0)   AS Running_Missions,
       ISNULL(x.Upcoming_Missions, 0)  AS Upcoming_Missions,
       ISNULL(x.Cancelled_Missions, 0) AS Cancelled_Missions,
       ISNULL(x.Mission_Days, 0)       AS Mission_Days,
       x.Next_Launch, x.Last_Return,
       cur.Mission_Code AS Current_Mission
FROM SPACECRAFT sc
OUTER APPLY (SELECT COUNT(*) AS Total_Missions,
                    SUM(CASE WHEN m.Mission_Status = 'Completed'   THEN 1 ELSE 0 END) AS Completed_Missions,
                    SUM(CASE WHEN m.Mission_Status = 'In Progress' THEN 1 ELSE 0 END) AS Running_Missions,
                    SUM(CASE WHEN m.Mission_Status IN ('Planned','Scheduled') THEN 1 ELSE 0 END) AS Upcoming_Missions,
                    SUM(CASE WHEN m.Mission_Status = 'Cancelled'   THEN 1 ELSE 0 END) AS Cancelled_Missions,
                    SUM(CASE WHEN m.Mission_Status <> 'Cancelled'
                             THEN DATEDIFF(DAY, m.Planned_Launch, ISNULL(m.Planned_Return, m.Planned_Launch)) + 1
                             ELSE 0 END) AS Mission_Days,
                    MIN(CASE WHEN m.Mission_Status IN ('Planned','Scheduled') THEN m.Planned_Launch END) AS Next_Launch,
                    MAX(CASE WHEN m.Mission_Status = 'Completed' THEN m.Planned_Return END) AS Last_Return
             FROM MISSION m
             WHERE m.Spacecraft_ID = sc.Spacecraft_ID) x
OUTER APPLY (SELECT TOP (1) m.Mission_Code
             FROM MISSION m
             WHERE m.Spacecraft_ID = sc.Spacecraft_ID AND m.Mission_Status = 'In Progress'
             ORDER BY m.Planned_Launch) cur;
GO

/* REPORT 2b - launchpad status / utilization, one row per pad */
CREATE OR ALTER VIEW vw_LaunchpadUtilization AS
SELECT p.Pad_ID, p.Pad_Name, p.Spaceport_Loc, p.Max_Payload_Cls, p.Avail_Status,
       x.Total_Missions,
       ISNULL(x.Completed_Missions, 0) AS Completed_Missions,
       ISNULL(x.Running_Missions, 0)   AS Running_Missions,
       ISNULL(x.Upcoming_Missions, 0)  AS Upcoming_Missions,
       ISNULL(x.Cancelled_Missions, 0) AS Cancelled_Missions,
       x.Next_Launch, x.Last_Used,
       CAST(100.0 * (x.Total_Missions - ISNULL(x.Cancelled_Missions, 0))
            / NULLIF((SELECT COUNT(*) FROM MISSION WHERE Mission_Status <> 'Cancelled'), 0)
            AS DECIMAL(5,1)) AS Share_Of_Launches_Pct
FROM LAUNCHPAD p
OUTER APPLY (SELECT COUNT(*) AS Total_Missions,
                    SUM(CASE WHEN m.Mission_Status = 'Completed'   THEN 1 ELSE 0 END) AS Completed_Missions,
                    SUM(CASE WHEN m.Mission_Status = 'In Progress' THEN 1 ELSE 0 END) AS Running_Missions,
                    SUM(CASE WHEN m.Mission_Status IN ('Planned','Scheduled') THEN 1 ELSE 0 END) AS Upcoming_Missions,
                    SUM(CASE WHEN m.Mission_Status = 'Cancelled'   THEN 1 ELSE 0 END) AS Cancelled_Missions,
                    MIN(CASE WHEN m.Mission_Status IN ('Planned','Scheduled') THEN m.Planned_Launch END) AS Next_Launch,
                    MAX(CASE WHEN m.Mission_Status IN ('Completed','In Progress') THEN m.Planned_Launch END) AS Last_Used
             FROM MISSION m
             WHERE m.Pad_ID = p.Pad_ID) x;
GO

/* ---------------------------------------------------------------------
   3) TRIGGER: a launchpad cannot go to Under Maintenance / Decommissioned
      while a Planned, Scheduled or In Progress mission uses it
      (twin of the existing trg_Spacecraft_StatusGuard).
   --------------------------------------------------------------------- */
CREATE OR ALTER TRIGGER trg_Launchpad_StatusGuard
ON LAUNCHPAD
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(Avail_Status) RETURN;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN deleted d ON d.Pad_ID = i.Pad_ID
        JOIN MISSION m ON m.Pad_ID = i.Pad_ID
        WHERE i.Avail_Status IN ('Under Maintenance', 'Decommissioned')
          AND d.Avail_Status <> i.Avail_Status
          AND m.Mission_Status IN ('Planned', 'Scheduled', 'In Progress')
    )
    BEGIN
        RAISERROR('Cannot set the Launchpad to Under Maintenance/Decommissioned while it is used by a Planned, Scheduled, or In Progress mission.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO