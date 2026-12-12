/* =====================================================================
  larin part
     1) insert
     2) views for the GUI dropdowns and the reports
     3) trigger trg_Applies_StatusSync (emergency protocol <-> outpost status)
   No stored procedures: the forms send parameterized SQL from the C# code.
   Needs SQL Server 2016 SP1 or newer (CREATE OR ALTER).
   ===================================================================== */
USE SpaceLogisticsDB;
GO

/* ---------------------------------------------------------------------
   1)complete insert
   --------------------------------------------------------------------- */
INSERT INTO OUTPOST (Outpost_Name, Facility_Type, Coordinates, Max_Capacity, Op_Status, Body_ID)
SELECT v.n, v.f, v.c, v.m, v.s, b.Body_ID
FROM (VALUES
 (N'Tycho Crater Relay',         'Relay Station',     '43.30S, 11.40W',   6, 'Operational',        'Moon'),
 (N'Mare Tranquillitatis Depot', 'Depot',             '0.70N, 23.40E',   10, 'Operational',        'Moon'),
 (N'Shackleton Refinery',        'Refinery',          '89.50S, 129.00E', 14, 'Limited',            'Moon'),
 (N'Olympus Mons Relay',         'Relay Station',     '18.65N, 226.20E',  5, 'Operational',        'Mars'),
 (N'Valles Marineris Habitat',   'Habitat',           '13.90S, 59.20W',  28, 'Under Construction', 'Mars'),
 (N'Hellas Depot',               'Depot',             '42.40S, 70.50E',   9, 'Operational',        'Mars'),
 (N'Arcadia Mining Base',        'Mining Base',       '47.20N, 150.30W', 16, 'Operational',        'Mars'),
 (N'Tyre Research Station',      'Research Station',  '33.50N, 146.50W',  7, 'Under Construction', 'Europa'),
 (N'Kraken Mare Depot',          'Depot',             '68.00N, 310.00E',  6, 'Under Construction', 'Titan'),
 (N'Selk Crater Lab',            'Research Station',  '7.00N, 199.00E',   8, 'Operational',        'Titan'),
 (N'Ahuna Mons Mining Base',     'Mining Base',       '10.50S, 316.20E', 10, 'Operational',        'Ceres'),
 (N'Galileo Regio Relay',        'Relay Station',     '25.00N, 145.00W',  4, 'Limited',            'Ganymede'),
 (N'Maxwell Montes Probe Base',  'Research Station',  '65.00N, 3.30E',    5, 'Evacuated',          'Venus'),
 (N'Caloris Solar Farm',         'Refinery',          '30.50N, 195.00W', 12, 'Operational',        'Mercury')
) AS v(n, f, c, m, s, bname)
JOIN CELESTIAL_BODY b ON b.Body_Name = v.bname
WHERE NOT EXISTS (SELECT 1 FROM OUTPOST x WHERE x.Outpost_Name = v.n);
GO

INSERT INTO HARVESTED_RESOURCE (Resource_Type, Quantity, Unit_Measure, Collection_Site, Collection_Dt, Outpost_ID, Recorded_By)
SELECT v.t, v.q, v.u, v.site, v.d, o.Outpost_ID, u.User_ID
FROM (VALUES
 ('Helium-3',        12.40, 'kg', N'Mare Tranquillitatis Regolith Plain', '2026-09-25T11:30:00', N'Mare Tranquillitatis Depot', 'ziad.officer@space.org'),
 ('Iron Ore',        55.00, 't',  N'Arcadia Ridge Seam B',                '2026-10-04T08:00:00', N'Arcadia Mining Base',        'malak.officer@space.org'),
 ('Nickel',          18.75, 't',  N'Ahuna Flank Vein',                    '2026-10-09T13:10:00', N'Ahuna Mons Mining Base',     'seif.officer@space.org'),
 ('Silicon',         22.00, 't',  N'Caloris Basin Sands',                 '2026-10-12T06:45:00', N'Caloris Solar Farm',         'farida.officer@space.org'),
 ('Hydrogen',       940.00, 'kg', N'Shackleton Electrolysis Plant',       '2026-10-15T15:20:00', N'Shackleton Refinery',        'ali.officer@space.org'),
 ('Methane',       1200.00, 'kg', N'Selk Crater Seep',                    '2026-10-18T10:05:00', N'Selk Crater Lab',            'jana.officer@space.org'),
 ('Nitrogen',      5400.00, 'L',  N'Titan Atmosphere Intake',             '2026-10-21T09:40:00', N'Selk Crater Lab',            'larin.officer@space.org'),
 ('Carbon Dioxide',3200.00, 'kg', N'Hellas Basin Collector',              '2026-10-24T12:00:00', N'Hellas Depot',               'larin.officer@space.org'),
 ('Oxygen',         420.00, 'kg', N'MOXIE-III Unit',                      '2026-10-27T17:30:00', N'Ares Prime Base',            'ziad.officer@space.org'),
 ('Ammonia',        150.00, 'kg', N'Occator Brine Pool',                  '2026-11-02T05:50:00', N'Occator Mining Base',        'malak.officer@space.org'),
 ('Water Ice',     2750.00, 'kg', N'Korolev Ice Mound Edge',              '2026-11-06T08:25:00', N'Korolev Polar Station',      'seif.officer@space.org'),
 ('Regolith',        14.20, 't',  N'Artemis South Quarry',                '2026-11-10T14:15:00', N'Artemis Base Camp',          'farida.officer@space.org'),
 ('Ethane',         380.00, 'kg', N'Selk Cryo Trap',                      '2026-11-14T11:45:00', N'Selk Crater Lab',            'ali.officer@space.org'),
 ('Water Ice',     1580.00, 'kg', N'Tycho Permafrost Core',               '2026-11-18T07:00:00', N'Tycho Crater Relay',         'jana.officer@space.org')
) AS v(t, q, u, site, d, oname, email)
JOIN OUTPOST o ON o.Outpost_Name = v.oname
JOIN [SYSTEM_USER] u ON u.Email = v.email
WHERE NOT EXISTS (SELECT 1 FROM HARVESTED_RESOURCE x
                  WHERE x.Outpost_ID = o.Outpost_ID AND x.Collection_Site = v.site
                    AND x.Collection_Dt = CAST(v.d AS DATETIME));
GO

/* The existing trigger trg_LifeSupportLog_Alert sets Alert_Flag automatically.
   Some readings below are outside the safe range on purpose (low O2, low water,
   cold, high pressure, hot) so the alert reports have something to show. */
INSERT INTO LIFE_SUPPORT_LOG (Outpost_ID, Log_Timestamp, O2_Level_Pct, Pressure_kPa, Temperature_C, Water_Liters)
SELECT o.Outpost_ID, CAST(v.ts AS DATETIME), v.o2, v.pr, v.tc, v.w
FROM (VALUES
 (N'Artemis Base Camp',      '2026-12-08T06:00:00', 21.00, 101.20, 22.10, 1740.00),
 (N'Artemis Base Camp',      '2026-12-08T14:00:00', 20.95, 101.10, 22.30, 1715.00),
 (N'Artemis Base Camp',      '2026-12-09T06:00:00', 20.90, 100.90, 22.00, 1690.00),
 (N'Ares Prime Base',        '2026-12-08T06:00:00', 21.20, 100.70, 21.50, 2380.00),
 (N'Ares Prime Base',        '2026-12-08T14:00:00', 21.10, 100.60, 21.70, 2355.00),
 (N'Ares Prime Base',        '2026-12-09T06:00:00', 18.90,  99.80, 21.60, 2330.00),
 (N'Occator Mining Base',    '2026-12-08T06:00:00', 20.70, 101.00, 23.00,  920.00),
 (N'Occator Mining Base',    '2026-12-08T14:00:00', 20.60, 100.80, 23.40,  880.00),
 (N'Occator Mining Base',    '2026-12-09T06:00:00', 20.60, 100.70, 23.60,  430.00),
 (N'Korolev Polar Station',  '2026-12-08T06:00:00', 21.00, 101.30, 20.50, 1500.00),
 (N'Korolev Polar Station',  '2026-12-08T14:00:00', 20.90, 101.20, 17.20, 1480.00),
 (N'Korolev Polar Station',  '2026-12-09T06:00:00', 21.00, 101.30, 20.80, 1470.00),
 (N'Selk Crater Lab',        '2026-12-08T06:00:00', 21.30, 101.50, 22.90, 1100.00),
 (N'Selk Crater Lab',        '2026-12-09T06:00:00', 21.20, 101.40, 23.10, 1085.00),
 (N'Arcadia Mining Base',    '2026-12-08T06:00:00', 20.80, 100.90, 24.00, 1300.00),
 (N'Arcadia Mining Base',    '2026-12-09T06:00:00', 20.80, 107.50, 24.20, 1290.00),
 (N'Shackleton Refinery',    '2026-12-08T06:00:00', 21.00, 101.00, 26.50,  990.00),
 (N'Shackleton Refinery',    '2026-12-09T06:00:00', 20.90, 101.10, 27.80,  975.00),
 (N'Hellas Depot',           '2026-12-08T06:00:00', 20.90, 100.80, 21.90,  800.00),
 (N'Caloris Solar Farm',     '2026-12-08T06:00:00', 21.10, 101.20, 25.00, 1200.00)
) AS v(oname, ts, o2, pr, tc, w)
JOIN OUTPOST o ON o.Outpost_Name = v.oname
WHERE NOT EXISTS (SELECT 1 FROM LIFE_SUPPORT_LOG x
                  WHERE x.Outpost_ID = o.Outpost_ID AND x.Log_Timestamp = CAST(v.ts AS DATETIME));
GO

INSERT INTO EMERGENCY_PROTOCOL (Protocol_Code, Hazard_Cat, Severity_Level, Response_Steps)
SELECT v.code, v.h, v.s, v.steps
FROM (VALUES
 ('EP-002', 'Fire',                  'Critical', N'1. Sound fire alarm. 2. Seal the affected module and cut its power. 3. Release fire suppression. 4. Crew moves to the safe-haven module and checks air quality.'),
 ('EP-004', 'Medical',               'High',     N'1. Call the Medical Officer. 2. Move the patient to the medical bay. 3. Stabilize vitals. 4. Report to mission control.'),
 ('EP-007', 'Radiation',             'Critical', N'1. Sound radiation alarm. 2. All crew move to the shielded storm shelter. 3. Log dose readings every 10 minutes. 4. Stay until mission control clears the alert.'),
 ('EP-008', 'Dust Storm',            'Medium',   N'1. Confirm storm forecast. 2. Retract solar arrays and suspend all outdoor work. 3. Switch to battery power. 4. Inspect seals after the storm.'),
 ('EP-009', 'Supply Shortage',       'High',     N'1. Audit remaining food, water and oxygen. 2. Start rationing. 3. Request an emergency resupply mission. 4. Pause non-essential activity.'),
 ('EP-010', 'Equipment Malfunction', 'Medium',   N'1. Isolate the failed equipment. 2. Switch to the backup unit. 3. Open a repair ticket. 4. Test before returning to service.'),
 ('EP-011', 'Communication Loss',    'High',     N'1. Switch to the backup antenna. 2. Try the relay station. 3. Use the low-rate emergency beacon. 4. Log the outage time.'),
 ('EP-012', 'Oxygen System',         'High',     N'1. Check the oxygen sensors. 2. Reduce crew activity. 3. Open reserve oxygen tanks. 4. Repair the generator and recheck levels.'),
 ('EP-013', 'Pressure Loss',         'High',     N'1. Find the leak using the pressure map. 2. Close the bulkhead doors. 3. Patch or seal the leak. 4. Re-pressurize slowly.'),
 ('EP-014', 'Thermal Control',       'Medium',   N'1. Check heater and radiator loops. 2. Move crew to the warmest module. 3. Switch to the backup loop. 4. Monitor temperature hourly.'),
 ('EP-015', 'Water Supply',          'Medium',   N'1. Check recycler output. 2. Reduce water use. 3. Run the backup water purifier. 4. Request resupply if reserve is below 500 L.'),
 ('EP-016', 'Fire',                  'Medium',   N'1. Locate the smoke source. 2. Switch off the affected equipment. 3. Use the portable extinguisher. 4. Ventilate and test air quality.'),
 ('EP-017', 'Medical',               'Critical', N'1. Declare a medical emergency to all crew. 2. Triage the injured. 3. Medical Officer leads treatment. 4. Prepare emergency evacuation.'),
 ('EP-018', 'Radiation',             'High',     N'1. Receive the solar particle alert. 2. Postpone outdoor work. 3. Gather in the shielded area. 4. Review dose badges when the alert ends.'),
 ('EP-019', 'Dust Storm',            'High',     N'1. Seal all airlocks. 2. Park rovers inside the garage. 3. Shut down non-essential power. 4. Check filters for dust.'),
 ('EP-020', 'Equipment Malfunction', 'Low',      N'1. Note the fault code. 2. Restart the equipment. 3. Schedule maintenance during the next shift.')
) AS v(code, h, s, steps)
WHERE NOT EXISTS (SELECT 1 FROM EMERGENCY_PROTOCOL x WHERE x.Protocol_Code = v.code);
GO

/* New assignments are Standby or Resolved, so the outposts keep their current status.
   Activating a protocol later (in the app) is what triggers the status change. */
INSERT INTO APPLIES_TO (Outpost_ID, Protocol_ID, Activation_Status)
SELECT o.Outpost_ID, p.Protocol_ID, v.st
FROM (VALUES
 (N'Artemis Base Camp',     'EP-002', 'Standby'),
 (N'Artemis Base Camp',     'EP-004', 'Standby'),
 (N'Ares Prime Base',       'EP-002', 'Standby'),
 (N'Ares Prime Base',       'EP-008', 'Standby'),
 (N'Occator Mining Base',   'EP-015', 'Standby'),
 (N'Occator Mining Base',   'EP-009', 'Resolved'),
 (N'Korolev Polar Station', 'EP-014', 'Standby'),
 (N'Korolev Polar Station', 'EP-007', 'Standby'),
 (N'Selk Crater Lab',       'EP-001', 'Standby'),
 (N'Selk Crater Lab',       'EP-010', 'Standby'),
 (N'Arcadia Mining Base',   'EP-013', 'Standby'),
 (N'Arcadia Mining Base',   'EP-011', 'Resolved'),
 (N'Shackleton Refinery',   'EP-016', 'Standby'),
 (N'Shackleton Refinery',   'EP-017', 'Standby'),
 (N'Hellas Depot',          'EP-019', 'Standby'),
 (N'Caloris Solar Farm',    'EP-018', 'Standby')
) AS v(oname, code, st)
JOIN OUTPOST o ON o.Outpost_Name = v.oname
JOIN EMERGENCY_PROTOCOL p ON p.Protocol_Code = v.code
WHERE NOT EXISTS (SELECT 1 FROM APPLIES_TO x WHERE x.Outpost_ID = o.Outpost_ID AND x.Protocol_ID = p.Protocol_ID);
GO

/* ---------------------------------------------------------------------
   2) VIEWS  (names instead of IDs for the GUI; reports)
   Already in SQLQuery1.sql and reused as they are:
     vw_OutpostOverview, vw_ResourceAvailability, vw_LifeSupportSummary, vw_SupplyConsumption
   --------------------------------------------------------------------- */
CREATE OR ALTER VIEW vw_OutpostList AS
SELECT o.Outpost_ID, o.Outpost_Name, o.Facility_Type, o.Coordinates, o.Max_Capacity,
       o.Op_Status, o.Body_ID, cb.Body_Name
FROM OUTPOST o
JOIN CELESTIAL_BODY cb ON cb.Body_ID = o.Body_ID;
GO

CREATE OR ALTER VIEW vw_OutpostPicker AS
SELECT o.Outpost_ID, o.Outpost_Name + N' (' + cb.Body_Name + N')' AS Display_Name
FROM OUTPOST o
JOIN CELESTIAL_BODY cb ON cb.Body_ID = o.Body_ID;
GO

CREATE OR ALTER VIEW vw_OutpostBodyPicker AS
SELECT Body_ID, Body_Name
FROM CELESTIAL_BODY;
GO

CREATE OR ALTER VIEW vw_OfficerPicker AS
SELECT u.User_ID,
       u.Full_Name + CASE WHEN u.Account_Status = 'Active' THEN N'' ELSE N' (inactive)' END AS Full_Name,
       u.Account_Status
FROM OUTPOST_OFFICER f
JOIN [SYSTEM_USER] u ON u.User_ID = f.User_ID;
GO

CREATE OR ALTER VIEW vw_ResourceLog AS
SELECT r.Resource_ID, r.Resource_Type, r.Quantity, r.Unit_Measure, r.Collection_Site, r.Collection_Dt,
       r.Outpost_ID, o.Outpost_Name, r.Recorded_By, u.Full_Name AS Recorded_By_Name
FROM HARVESTED_RESOURCE r
JOIN OUTPOST o ON o.Outpost_ID = r.Outpost_ID
JOIN [SYSTEM_USER] u ON u.User_ID = r.Recorded_By;
GO

/* REPORT - resources by type over all outposts */
CREATE OR ALTER VIEW vw_ResourceByType AS
SELECT Resource_Type, Unit_Measure,
       COUNT(DISTINCT Outpost_ID) AS Outposts,
       COUNT(*)                   AS Harvests,
       SUM(Quantity)              AS Total_Quantity,
       MAX(Collection_Dt)         AS Last_Collection
FROM HARVESTED_RESOURCE
GROUP BY Resource_Type, Unit_Measure;
GO

CREATE OR ALTER VIEW vw_LifeSupportLogList AS
SELECT l.Outpost_ID, o.Outpost_Name, l.Log_Timestamp,
       l.O2_Level_Pct, l.Pressure_kPa, l.Temperature_C, l.Water_Liters,
       l.Alert_Flag,
       CASE WHEN l.Alert_Flag = 1 THEN N'ALERT' ELSE N'Normal' END AS Alert_Status,
       CASE WHEN l.Alert_Flag = 0 THEN N''
            ELSE ISNULL(STUFF(
                   CASE WHEN l.O2_Level_Pct < 19.5 OR l.O2_Level_Pct > 23.5 THEN N', Oxygen' ELSE N'' END
                 + CASE WHEN l.Pressure_kPa < 95.0 OR l.Pressure_kPa > 106.0 THEN N', Pressure' ELSE N'' END
                 + CASE WHEN l.Temperature_C < 18.0 OR l.Temperature_C > 27.0 THEN N', Temperature' ELSE N'' END
                 + CASE WHEN l.Water_Liters < 500.0 THEN N', Water' ELSE N'' END, 1, 2, N''), N'')
       END AS Alert_Reason
FROM LIFE_SUPPORT_LOG l
JOIN OUTPOST o ON o.Outpost_ID = l.Outpost_ID;
GO

CREATE OR ALTER VIEW vw_LifeSupportAlerts AS
SELECT * FROM vw_LifeSupportLogList WHERE Alert_Flag = 1;
GO

/* REPORT - latest life-support condition of every outpost */
CREATE OR ALTER VIEW vw_LifeSupportLatest AS
SELECT o.Outpost_ID, o.Outpost_Name, o.Op_Status,
       x.Log_Timestamp AS Last_Reading,
       x.O2_Level_Pct, x.Pressure_kPa, x.Temperature_C, x.Water_Liters,
       CASE WHEN x.Log_Timestamp IS NULL THEN N'No data'
            WHEN x.Alert_Flag = 1        THEN N'ALERT'
            ELSE N'Normal' END AS Condition_Status,
       ISNULL(s.Reading_Count, 0) AS Reading_Count,
       ISNULL(s.Total_Alerts, 0)  AS Total_Alerts
FROM OUTPOST o
OUTER APPLY (SELECT TOP (1) l.Log_Timestamp, l.O2_Level_Pct, l.Pressure_kPa, l.Temperature_C, l.Water_Liters, l.Alert_Flag
             FROM LIFE_SUPPORT_LOG l
             WHERE l.Outpost_ID = o.Outpost_ID
             ORDER BY l.Log_Timestamp DESC) x
OUTER APPLY (SELECT COUNT(*) AS Reading_Count, SUM(CAST(l2.Alert_Flag AS INT)) AS Total_Alerts
             FROM LIFE_SUPPORT_LOG l2
             WHERE l2.Outpost_ID = o.Outpost_ID) s;
GO

CREATE OR ALTER VIEW vw_ProtocolList AS
SELECT Protocol_ID, Protocol_Code, Hazard_Cat, Severity_Level, Response_Steps
FROM EMERGENCY_PROTOCOL;
GO

CREATE OR ALTER VIEW vw_OutpostProtocols AS
SELECT o.Outpost_ID, o.Outpost_Name, o.Op_Status,
       p.Protocol_ID, p.Protocol_Code, p.Hazard_Cat, p.Severity_Level, p.Response_Steps,
       a.Activation_Status
FROM APPLIES_TO a
JOIN OUTPOST o ON o.Outpost_ID = a.Outpost_ID
JOIN EMERGENCY_PROTOCOL p ON p.Protocol_ID = a.Protocol_ID;
GO

/* Cargo expected at each outpost: outpost -> mission -> manifest -> items
   (CONTAINS is shared with Member 3: Required_Qty is theirs, Received_Qty is ours) */
CREATE OR ALTER VIEW vw_IncomingCargo AS
SELECT o.Outpost_ID, o.Outpost_Name, m.Mission_Code,
       sm.Manifest_ID, sm.Manifest_Code, sm.Shipment_Status,
       ci.Cargo_ID, ci.Item_Name, ci.Category, ci.Storage_Req,
       mc.Required_Qty, mc.Received_Qty, mc.Required_Qty - mc.Received_Qty AS Remaining_Qty
FROM OUTPOST o
JOIN MISSION m ON m.Outpost_ID = o.Outpost_ID AND m.Mission_Status <> 'Cancelled'
JOIN SUPPLY_MANIFEST sm ON sm.Mission_ID = m.Mission_ID
JOIN MANIFEST_CONTAINS mc ON mc.Manifest_ID = sm.Manifest_ID
JOIN CARGO_ITEM ci ON ci.Cargo_ID = mc.Cargo_ID;
GO

/* ---------------------------------------------------------------------
   3) TRIGGER: protocol status drives the outpost status
      - a protocol becomes Active  -> an Operational / Limited outpost goes to Emergency
      - the last Active protocol is resolved or put back on Standby
                                   -> an Emergency outpost goes back to Operational
   --------------------------------------------------------------------- */
CREATE OR ALTER TRIGGER trg_Applies_StatusSync
ON APPLIES_TO
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE o
    SET Op_Status = 'Emergency'
    FROM OUTPOST o
    WHERE o.Op_Status IN ('Operational', 'Limited')
      AND o.Outpost_ID IN (SELECT Outpost_ID FROM inserted WHERE Activation_Status = 'Active');

    UPDATE o
    SET Op_Status = 'Operational'
    FROM OUTPOST o
    WHERE o.Op_Status = 'Emergency'
      AND o.Outpost_ID IN (SELECT i.Outpost_ID
                           FROM inserted i
                           JOIN deleted d ON d.Outpost_ID = i.Outpost_ID AND d.Protocol_ID = i.Protocol_ID
                           WHERE d.Activation_Status = 'Active' AND i.Activation_Status <> 'Active')
      AND NOT EXISTS (SELECT 1 FROM APPLIES_TO a
                      WHERE a.Outpost_ID = o.Outpost_ID AND a.Activation_Status = 'Active');
END;
GO