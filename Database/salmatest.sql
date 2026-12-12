/* =====================================================================
   MEMBER 2 - SMOKE TESTS. Run after SQLQuery1.sql + Member2_CrewFleet.sql.
   Every block rolls back, so the data is left unchanged.
   ===================================================================== */
USE SpaceLogisticsDB;
GO

/* 1) Row counts - expect 20 or more for astronauts, spacecraft, launchpads, qualifications */
SELECT 'ASTRONAUT' AS Tbl, COUNT(*) AS Total FROM ASTRONAUT UNION ALL
SELECT 'ASTRONAUT_QUALIFICATION', COUNT(*) FROM ASTRONAUT_QUALIFICATION UNION ALL
SELECT 'SPACECRAFT', COUNT(*) FROM SPACECRAFT UNION ALL
SELECT 'LAUNCHPAD', COUNT(*) FROM LAUNCHPAD;

/* 2) Foreign keys in the whole database */
SELECT COUNT(*) AS Foreign_Keys FROM sys.foreign_keys;

/* 3) Views and reports respond */
SELECT TOP (5) * FROM vw_AstronautList ORDER BY Full_Name;
SELECT * FROM vw_AstronautExperienceBands ORDER BY Spec_Title;
SELECT * FROM vw_FleetStatus ORDER BY Spacecraft_Name;
SELECT * FROM vw_LaunchpadUtilization ORDER BY Pad_Name;
SELECT * FROM vw_FleetStatusSummary;

/* 7) Trigger tests - each should print OK */
BEGIN TRY
    BEGIN TRAN;
    UPDATE SPACECRAFT SET Op_Status = 'Maintenance'
    WHERE Spacecraft_ID = (SELECT TOP (1) Spacecraft_ID FROM MISSION WHERE Mission_Status = 'In Progress');
    PRINT 'FAIL: spacecraft with a running mission went to Maintenance';
    ROLLBACK TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    PRINT 'OK - spacecraft guard: ' + ERROR_MESSAGE();
END CATCH;
GO

BEGIN TRY
    BEGIN TRAN;
    UPDATE LAUNCHPAD SET Avail_Status = 'Under Maintenance'
    WHERE Pad_ID = (SELECT TOP (1) Pad_ID FROM MISSION WHERE Mission_Status = 'In Progress');
    PRINT 'FAIL: launchpad with a running mission went to Maintenance';
    ROLLBACK TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    PRINT 'OK - launchpad guard: ' + ERROR_MESSAGE();
END CATCH;
GO