/* =====================================================================
larin test
============ */
USE SpaceLogisticsDB;
GO

/* 1) Row counts - expect 20 or more in each table */
SELECT 'OUTPOST' AS Tbl, COUNT(*) AS Total FROM OUTPOST UNION ALL
SELECT 'HARVESTED_RESOURCE', COUNT(*) FROM HARVESTED_RESOURCE UNION ALL
SELECT 'LIFE_SUPPORT_LOG', COUNT(*) FROM LIFE_SUPPORT_LOG UNION ALL
SELECT 'EMERGENCY_PROTOCOL', COUNT(*) FROM EMERGENCY_PROTOCOL UNION ALL
SELECT 'APPLIES_TO', COUNT(*) FROM APPLIES_TO;
GO

/* 2) Views and reports respond */
SELECT TOP (5) * FROM vw_OutpostList ORDER BY Outpost_Name;
SELECT TOP (5) * FROM vw_ResourceLog ORDER BY Collection_Dt DESC;
SELECT * FROM vw_ResourceByType ORDER BY Resource_Type;
SELECT * FROM vw_LifeSupportLatest ORDER BY Outpost_Name;
SELECT * FROM vw_LifeSupportAlerts ORDER BY Log_Timestamp DESC;
SELECT * FROM vw_IncomingCargo ORDER BY Outpost_Name, Manifest_Code;
GO

/* 3) Alert trigger: a reading with low oxygen must get Alert_Flag = 1, a normal one 0 */
BEGIN TRAN;
    DECLARE @o INT = (SELECT Outpost_ID FROM OUTPOST WHERE Outpost_Name = N'Hellas Depot');
    INSERT INTO LIFE_SUPPORT_LOG (Outpost_ID, Log_Timestamp, O2_Level_Pct, Pressure_kPa, Temperature_C, Water_Liters)
    VALUES (@o, '2030-01-01T00:00:00', 15.00, 101.00, 22.00, 1000.00),
           (@o, '2030-01-01T01:00:00', 21.00, 101.00, 22.00, 1000.00);
    SELECT CASE WHEN (SELECT Alert_Flag FROM LIFE_SUPPORT_LOG WHERE Outpost_ID = @o AND Log_Timestamp = '2030-01-01T00:00:00') = 1
                 AND (SELECT Alert_Flag FROM LIFE_SUPPORT_LOG WHERE Outpost_ID = @o AND Log_Timestamp = '2030-01-01T01:00:00') = 0
                THEN 'OK - alert flag set by trigger' ELSE 'FAIL - alert flag wrong' END AS Result;
ROLLBACK TRAN;
GO

/* 4) Protocol trigger: Active -> outpost Emergency, then Resolved -> back to Operational */
BEGIN TRAN;
    DECLARE @out INT = (SELECT Outpost_ID FROM OUTPOST WHERE Outpost_Name = N'Ares Prime Base');
    DECLARE @pr  INT = (SELECT Protocol_ID FROM EMERGENCY_PROTOCOL WHERE Protocol_Code = 'EP-005');
    DECLARE @before VARCHAR(20) = (SELECT Op_Status FROM OUTPOST WHERE Outpost_ID = @out);

    UPDATE APPLIES_TO SET Activation_Status = 'Active' WHERE Outpost_ID = @out AND Protocol_ID = @pr;
    DECLARE @during VARCHAR(20) = (SELECT Op_Status FROM OUTPOST WHERE Outpost_ID = @out);

    UPDATE APPLIES_TO SET Activation_Status = 'Resolved' WHERE Outpost_ID = @out AND Protocol_ID = @pr;
    DECLARE @after VARCHAR(20) = (SELECT Op_Status FROM OUTPOST WHERE Outpost_ID = @out);

    SELECT @before AS Before_Status, @during AS While_Active, @after AS After_Resolved,
           CASE WHEN @before = 'Operational' AND @during = 'Emergency' AND @after = 'Operational'
                THEN 'OK - protocol trigger works' ELSE 'FAIL - check trg_Applies_StatusSync' END AS Result;
ROLLBACK TRAN;
GO

/* 5) A bad reading is refused by the CHECK constraint (oxygen above 100) - expect OK */
BEGIN TRY
    BEGIN TRAN;
    INSERT INTO LIFE_SUPPORT_LOG (Outpost_ID, Log_Timestamp, O2_Level_Pct, Pressure_kPa, Temperature_C, Water_Liters)
    SELECT TOP (1) Outpost_ID, '2030-02-01T00:00:00', 150.00, 101.00, 22.00, 1000.00 FROM OUTPOST;
    PRINT 'FAIL: oxygen 150 % was accepted';
    ROLLBACK TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    PRINT 'OK - rejected: ' + ERROR_MESSAGE();
END CATCH;
GO