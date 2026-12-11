/* #####################################################################
   SPACE LOGISTICS DATABASE - COMPLETE BUILD SCRIPT  (SQL Server / T-SQL)
   Combines all four members' scripts into ONE file.
   Requires SQL Server 2017 or newer (STRING_AGG, CONCAT_WS, CREATE OR ALTER).

   WARNING: this DROPS and RE-CREATES the database SpaceLogisticsDB,
            so it can be re-run any time for a clean rebuild.

   ORDER:
     PART 1  Tables + triggers + procedures that live with the tables
             (M1 -> M2 -> M3 -> M4)
     PART 2  Foreign keys, indexes, views, procedures, triggers
             (M1 -> M2 -> M4 -> M3)
     PART 3  Sample data   (M1 -> M2 -> M4 -> M3, as the members agreed)
     PART 4  Row-count check
   ##################################################################### */
USE master;
GO
IF DB_ID('SpaceLogisticsDB') IS NOT NULL
BEGIN
    ALTER DATABASE SpaceLogisticsDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SpaceLogisticsDB;
END
GO
CREATE DATABASE SpaceLogisticsDB;
GO
USE SpaceLogisticsDB;
GO


/* =====================================================================
   PART 1 - TABLES
   ===================================================================== */


/* =====================================================================
   PART 1.1  MEMBER 1 - TABLES
   ===================================================================== */

/* =====================================================================
   MEMBER 1 (Hana Ismail) - Security, Admin & Master Reference Tables
   Tables : [SYSTEM_USER], ADMIN, PLANNER, OUTPOST_OFFICER,
            SPECIALIZATION, CELESTIAL_BODY
   Foreign keys and views are NOT created here
   ===================================================================== */

CREATE TABLE [SYSTEM_USER] (
    User_ID        INT IDENTITY(1,1) NOT NULL,
    Full_Name      NVARCHAR(100)     NOT NULL,
    Email          VARCHAR(120)      NOT NULL,
    Password_Hash  VARCHAR(256)      NOT NULL,
    Role_Type      VARCHAR(20)       NOT NULL,
    Account_Status VARCHAR(20)       NOT NULL CONSTRAINT DF_User_Status DEFAULT 'Active',
    CONSTRAINT PK_SYSTEM_USER PRIMARY KEY (User_ID),
    CONSTRAINT UQ_User_Email UNIQUE (Email),
    CONSTRAINT CK_User_Role CHECK (Role_Type IN ('ADMIN', 'PLANNER', 'OUTPOST_OFFICER')),
    CONSTRAINT CK_User_Status CHECK (Account_Status IN ('Active', 'Inactive'))
);
GO


CREATE TABLE ADMIN (
    User_ID         INT         NOT NULL,
    Admin_Clearance VARCHAR(50) NOT NULL,
    CONSTRAINT PK_ADMIN PRIMARY KEY (User_ID)
);
GO

CREATE TABLE PLANNER (
    User_ID           INT         NOT NULL,
    Planning_Division VARCHAR(80) NOT NULL,
    CONSTRAINT PK_PLANNER PRIMARY KEY (User_ID)
);
GO


CREATE TABLE OUTPOST_OFFICER (
    User_ID        INT         NOT NULL,
    Assigned_Shift VARCHAR(50) NOT NULL,
    CONSTRAINT PK_OUTPOST_OFFICER PRIMARY KEY (User_ID)
);
GO

CREATE TABLE SPECIALIZATION (
    Spec_ID       INT IDENTITY(1,1) NOT NULL,
    Spec_Title    VARCHAR(80)       NOT NULL,
    Description   NVARCHAR(255)     NULL,
    Required_Cert VARCHAR(100)      NULL,
    CONSTRAINT PK_SPECIALIZATION PRIMARY KEY (Spec_ID),
    CONSTRAINT UQ_Spec_Title UNIQUE (Spec_Title)
);
GO


CREATE TABLE CELESTIAL_BODY (
    Body_ID         INT IDENTITY(1,1) NOT NULL,
    Body_Name       VARCHAR(80)       NOT NULL,
    Body_Type       VARCHAR(40)       NOT NULL,
    Orbital_Dist_AU DECIMAL(10,4)     NULL,
    Surface_Gravity DECIMAL(6,3)      NULL,
    Atmosphere      VARCHAR(150)      NULL,
    CONSTRAINT PK_CELESTIAL_BODY PRIMARY KEY (Body_ID),
    CONSTRAINT UQ_Body_Name UNIQUE (Body_Name),
    CONSTRAINT CK_Body_Type CHECK (Body_Type IN ('Planet', 'Moon', 'Dwarf Planet', 'Asteroid'))
);
GO


/* 1) Triggers enforcing Disjoint & Role-Matched Specialization */
CREATE TRIGGER trg_Disjoint_Admin ON ADMIN AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN [SYSTEM_USER] u ON i.User_ID = u.User_ID WHERE u.Role_Type <> 'ADMIN')
       OR EXISTS (SELECT 1 FROM inserted i WHERE EXISTS (SELECT 1 FROM PLANNER p WHERE p.User_ID = i.User_ID)
                                              OR EXISTS (SELECT 1 FROM OUTPOST_OFFICER o WHERE o.User_ID = i.User_ID))
    BEGIN
        THROW 50101, 'Disjoint role violation: User must have Role_Type = ADMIN and no other role.', 1;
    END
END;
GO

CREATE TRIGGER trg_Disjoint_Planner ON PLANNER AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN [SYSTEM_USER] u ON i.User_ID = u.User_ID WHERE u.Role_Type <> 'PLANNER')
       OR EXISTS (SELECT 1 FROM inserted i WHERE EXISTS (SELECT 1 FROM ADMIN a WHERE a.User_ID = i.User_ID)
                                              OR EXISTS (SELECT 1 FROM OUTPOST_OFFICER o WHERE o.User_ID = i.User_ID))
    BEGIN
        THROW 50102, 'Disjoint role violation: User must have Role_Type = PLANNER and no other role.', 1;
    END
END;
GO

CREATE TRIGGER trg_Disjoint_Officer ON OUTPOST_OFFICER AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN [SYSTEM_USER] u ON i.User_ID = u.User_ID WHERE u.Role_Type <> 'OUTPOST_OFFICER')
       OR EXISTS (SELECT 1 FROM inserted i WHERE EXISTS (SELECT 1 FROM ADMIN a WHERE a.User_ID = i.User_ID)
                                              OR EXISTS (SELECT 1 FROM PLANNER p WHERE p.User_ID = i.User_ID))
    BEGIN
        THROW 50103, 'Disjoint role violation: User must have Role_Type = OUTPOST_OFFICER and no other role.', 1;
    END
END;
GO

/* 2) Atomic Stored Procedure + Transaction for Account Creation */
CREATE PROCEDURE sp_RegisterUser
    @Full_Name     NVARCHAR(100),
    @Email         VARCHAR(120),
    @Password_Hash VARCHAR(256),
    @Role_Type     VARCHAR(20),
    @Extra_Attr    VARCHAR(80)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;

        INSERT INTO [SYSTEM_USER] (Full_Name, Email, Password_Hash, Role_Type, Account_Status)
        VALUES (@Full_Name, @Email, @Password_Hash, @Role_Type, 'Active');

        DECLARE @NewUserID INT = SCOPE_IDENTITY();

        IF @Role_Type = 'ADMIN'
            INSERT INTO ADMIN (User_ID, Admin_Clearance) VALUES (@NewUserID, @Extra_Attr);
        ELSE IF @Role_Type = 'PLANNER'
            INSERT INTO PLANNER (User_ID, Planning_Division) VALUES (@NewUserID, @Extra_Attr);
        ELSE IF @Role_Type = 'OUTPOST_OFFICER'
            INSERT INTO OUTPOST_OFFICER (User_ID, Assigned_Shift) VALUES (@NewUserID, @Extra_Attr);
        ELSE
            THROW 50104, 'Invalid Role_Type specified.', 1;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO

/* =====================================================================
   PART 1.2  MEMBER 2 - TABLES  (RECONSTRUCTED - see note)
   ===================================================================== */

/* ---------------------------------------------------------------------
   NOTE: Member 2's own "Tables.sql" and "Sample Data.sql" were NOT in the
   uploaded files, only the Foreign-Keys/Views script.  The tables below
   were RECONSTRUCTED from the column names Member 2's views, procedures
   and triggers use, plus the column names the other members rely on.
   If Member 2 has the original files, replace PART 1.2 and PART 3.2
   with them (keep fn_PayloadRank - sp_AvailableLaunchpads calls it).
   --------------------------------------------------------------------- */

/* ---------- ASTRONAUT (HAS_SPEC: FK Spec_ID added in Part 2) ---------- */
CREATE TABLE ASTRONAUT (
    Astronaut_ID        INT IDENTITY(1,1) NOT NULL,
    Fname               NVARCHAR(50)  NOT NULL,
    Minit               CHAR(1)       NULL,
    Lname               NVARCHAR(50)  NOT NULL,
    DOB                 DATE          NOT NULL,
    Nationality         VARCHAR(50)   NOT NULL,
    Years_Experience    INT           NOT NULL CONSTRAINT DF_Astronaut_Exp DEFAULT 0,
    Availability_Status VARCHAR(20)   NOT NULL CONSTRAINT DF_Astronaut_Status DEFAULT 'Available',
    Spec_ID             INT           NOT NULL,
    CONSTRAINT PK_ASTRONAUT PRIMARY KEY (Astronaut_ID),
    CONSTRAINT CK_Astronaut_Exp    CHECK (Years_Experience >= 0),
    CONSTRAINT CK_Astronaut_Status CHECK (Availability_Status IN ('Available','Training','On Leave','Retired'))
);
GO

/* ---------- ASTRONAUT_QUALIFICATION (multivalued attribute) ---------- */
CREATE TABLE ASTRONAUT_QUALIFICATION (
    Astronaut_ID  INT          NOT NULL,
    Qualification VARCHAR(80)  NOT NULL,
    CONSTRAINT PK_ASTRONAUT_QUALIFICATION PRIMARY KEY (Astronaut_ID, Qualification)
);
GO

/* ---------- SPACECRAFT ---------- */
CREATE TABLE SPACECRAFT (
    Spacecraft_ID   INT IDENTITY(1,1) NOT NULL,
    Spacecraft_Name NVARCHAR(100)  NOT NULL,
    Model_Type      VARCHAR(40)    NOT NULL,
    Crew_Capacity   INT            NOT NULL,
    Cargo_Cap_Kg    DECIMAL(12,2)  NOT NULL,
    Op_Status       VARCHAR(20)    NOT NULL CONSTRAINT DF_Spacecraft_Status DEFAULT 'Active',
    CONSTRAINT PK_SPACECRAFT PRIMARY KEY (Spacecraft_ID),
    CONSTRAINT UQ_Spacecraft_Name UNIQUE (Spacecraft_Name),
    CONSTRAINT CK_Spacecraft_Crew   CHECK (Crew_Capacity >= 0),
    CONSTRAINT CK_Spacecraft_Cargo  CHECK (Cargo_Cap_Kg >= 0),
    CONSTRAINT CK_Spacecraft_Status CHECK (Op_Status IN ('Active','Maintenance','Retired'))
);
GO

/* ---------- LAUNCHPAD ---------- */
CREATE TABLE LAUNCHPAD (
    Pad_ID          INT IDENTITY(1,1) NOT NULL,
    Pad_Name        NVARCHAR(100) NOT NULL,
    Spaceport_Loc   NVARCHAR(100) NOT NULL,
    Max_Payload_Cls VARCHAR(15)   NOT NULL,
    Avail_Status    VARCHAR(20)   NOT NULL CONSTRAINT DF_Pad_Status DEFAULT 'Available',
    CONSTRAINT PK_LAUNCHPAD PRIMARY KEY (Pad_ID),
    CONSTRAINT UQ_Pad_Name UNIQUE (Pad_Name),
    CONSTRAINT CK_Pad_Payload CHECK (Max_Payload_Cls IN ('Light','Medium','Heavy','Super Heavy')),
    CONSTRAINT CK_Pad_Status  CHECK (Avail_Status IN ('Available','Under Maintenance','Decommissioned'))
);
GO

/* ---------- Helper: rank of a payload class (used by sp_AvailableLaunchpads) ---------- */
CREATE OR ALTER FUNCTION dbo.fn_PayloadRank (@Cls VARCHAR(15))
RETURNS INT
AS
BEGIN
    RETURN CASE @Cls WHEN 'Light'       THEN 1
                     WHEN 'Medium'      THEN 2
                     WHEN 'Heavy'       THEN 3
                     WHEN 'Super Heavy' THEN 4
                     ELSE 0 END;
END;
GO


/* =====================================================================
   PART 1.3  MEMBER 3 - TABLES
   ===================================================================== */

/* =====================================================================
   MEMBER 3 - Mission Planning and Cargo        (SQL Server / T-SQL)
   Tables : MISSION, ASSIGNED_TO, SUPPLY_MANIFEST, CARGO_ITEM, MANIFEST_CONTAINS
   NOTE   : the ER relationship CONTAINS is named MANIFEST_CONTAINS here
            because CONTAINS is a reserved word in SQL Server.
   Foreign keys are NOT created here -> see 99_member3_foreign_keys.sql
   ===================================================================== */

/* ---------- MISSION ----------
   Merged relationships (all 1:N or N:1, so FK sits in MISSION):
   ALLOCATED_TO -> Spacecraft_ID   (total)
   LAUNCHES_FROM-> Pad_ID + Launch_Window (total)
   TARGETS      -> Body_ID         (total)
   PLANS        -> Planner_ID      (total)
   DELIVERS_TO  -> Outpost_ID      (partial: NULL for orbital/flyby)      */
CREATE TABLE MISSION (
    Mission_ID      INT IDENTITY(1,1) NOT NULL,
    Mission_Code    VARCHAR(20)   NOT NULL,
    Mission_Name    NVARCHAR(100) NOT NULL,
    Classification  VARCHAR(30)   NOT NULL,
    Objective       NVARCHAR(500) NULL,
    Planned_Launch  DATE          NOT NULL,
    Planned_Return  DATE          NULL,
    Actual_Launch   DATE          NULL,
    Mission_Status  VARCHAR(20)   NOT NULL CONSTRAINT DF_Mission_Status DEFAULT 'Planned',
    Launch_Window   VARCHAR(50)   NULL,
    Spacecraft_ID   INT           NOT NULL,
    Pad_ID          INT           NOT NULL,
    Body_ID         INT           NOT NULL,
    Planner_ID      INT           NOT NULL,   -- PLANNER.User_ID (Member 1)
    Outpost_ID      INT           NULL,
    CONSTRAINT PK_MISSION PRIMARY KEY (Mission_ID),
    CONSTRAINT UQ_MISSION_Code UNIQUE (Mission_Code),
    CONSTRAINT CK_Mission_Status CHECK (Mission_Status IN
        ('Planned','Scheduled','In Progress','Completed','Cancelled')),
    CONSTRAINT CK_Mission_Class CHECK (Classification IN
        ('Exploration','Resupply','Crewed Transport','Research','Orbital','Flyby')),
    CONSTRAINT CK_Mission_Dates CHECK (Planned_Return IS NULL OR Planned_Return >= Planned_Launch)
);
GO

/* ---------- ASSIGNED_TO (ASTRONAUT M : N MISSION) ---------- */
CREATE TABLE ASSIGNED_TO (
    Astronaut_ID    INT          NOT NULL,
    Mission_ID      INT          NOT NULL,
    Mission_Role    VARCHAR(40)  NOT NULL,
    Assignment_Date DATE         NOT NULL CONSTRAINT DF_Assign_Date DEFAULT (CAST(GETDATE() AS DATE)),
    CONSTRAINT PK_ASSIGNED_TO PRIMARY KEY (Astronaut_ID, Mission_ID)
);
GO

/* ---------- SUPPLY_MANIFEST (HAS_MANIFEST: total participation) ---------- */
CREATE TABLE SUPPLY_MANIFEST (
    Manifest_ID     INT IDENTITY(1,1) NOT NULL,
    Manifest_Code   VARCHAR(20)   NOT NULL,
    Issue_Date      DATE          NOT NULL,
    Shipment_Status VARCHAR(20)   NOT NULL CONSTRAINT DF_Manifest_Status DEFAULT 'Pending',
    Total_Mass_Kg   DECIMAL(12,2) NOT NULL CONSTRAINT DF_Manifest_Mass DEFAULT 0,
    Mission_ID      INT           NOT NULL,
    CONSTRAINT PK_SUPPLY_MANIFEST PRIMARY KEY (Manifest_ID),
    CONSTRAINT UQ_Manifest_Code UNIQUE (Manifest_Code),
    CONSTRAINT CK_Manifest_Status CHECK (Shipment_Status IN
        ('Pending','Loaded','In Transit','Partially Received','Delivered')),
    CONSTRAINT CK_Manifest_Mass CHECK (Total_Mass_Kg >= 0)
);
GO

/* ---------- CARGO_ITEM ---------- */
CREATE TABLE CARGO_ITEM (
    Cargo_ID      INT IDENTITY(1,1) NOT NULL,
    Item_Name     NVARCHAR(100) NOT NULL,
    Category      VARCHAR(40)   NOT NULL,
    Unit_Mass_Kg  DECIMAL(10,2) NOT NULL,
    Storage_Req   VARCHAR(30)   NOT NULL CONSTRAINT DF_Cargo_Storage DEFAULT 'Ambient',
    CONSTRAINT PK_CARGO_ITEM PRIMARY KEY (Cargo_ID),
    CONSTRAINT UQ_Cargo_Name UNIQUE (Item_Name),
    CONSTRAINT CK_Cargo_Mass CHECK (Unit_Mass_Kg > 0),
    CONSTRAINT CK_Cargo_Storage CHECK (Storage_Req IN ('Ambient','Pressurized','Refrigerated','Hazardous'))
);
GO

/* ---------- MANIFEST_CONTAINS (SUPPLY_MANIFEST M : N CARGO_ITEM) ---------- */
CREATE TABLE MANIFEST_CONTAINS (
    Manifest_ID   INT NOT NULL,
    Cargo_ID      INT NOT NULL,
    Required_Qty  INT NOT NULL,
    Received_Qty  INT NOT NULL CONSTRAINT DF_Contains_Received DEFAULT 0,
    CONSTRAINT PK_MANIFEST_CONTAINS PRIMARY KEY (Manifest_ID, Cargo_ID),
    CONSTRAINT CK_Contains_Required CHECK (Required_Qty > 0),
    CONSTRAINT CK_Contains_Received CHECK (Received_Qty >= 0 AND Received_Qty <= Required_Qty)
);
GO

/* =====================================================================
   NON-TRIVIAL DB FEATURES
   ===================================================================== */

/* 1) Trigger: keep SUPPLY_MANIFEST.Total_Mass_Kg correct automatically */
CREATE TRIGGER trg_ManifestContains_Mass
ON MANIFEST_CONTAINS
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE sm
    SET Total_Mass_Kg = ISNULL((
            SELECT SUM(mc.Required_Qty * ci.Unit_Mass_Kg)
            FROM MANIFEST_CONTAINS mc
            JOIN CARGO_ITEM ci ON ci.Cargo_ID = mc.Cargo_ID
            WHERE mc.Manifest_ID = sm.Manifest_ID), 0)
    FROM SUPPLY_MANIFEST sm
    WHERE sm.Manifest_ID IN (SELECT Manifest_ID FROM inserted
                             UNION
                             SELECT Manifest_ID FROM deleted);
END;
GO

/* 2) Procedure: used by the scheduling form to detect spacecraft / pad conflicts */
CREATE PROCEDURE sp_CheckMissionConflicts
    @Spacecraft_ID  INT,
    @Pad_ID         INT,
    @Start          DATE,
    @End            DATE,
    @ExcludeMission INT = NULL      -- pass the current mission when editing
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.Mission_ID, m.Mission_Code, m.Mission_Name, m.Planned_Launch, m.Planned_Return,
           CASE WHEN m.Spacecraft_ID = @Spacecraft_ID AND m.Pad_ID = @Pad_ID THEN 'Spacecraft and launchpad busy'
                WHEN m.Spacecraft_ID = @Spacecraft_ID THEN 'Spacecraft busy'
                ELSE 'Launchpad busy' END AS Conflict
    FROM MISSION m
    WHERE m.Mission_Status NOT IN ('Completed','Cancelled')
      AND (m.Spacecraft_ID = @Spacecraft_ID OR m.Pad_ID = @Pad_ID)
      AND m.Planned_Launch <= @End
      AND ISNULL(m.Planned_Return, m.Planned_Launch) >= @Start
      AND (@ExcludeMission IS NULL OR m.Mission_ID <> @ExcludeMission);
END;
GO

/* 3) Procedure (transaction): assign an astronaut, refusing double-booking */
CREATE PROCEDURE sp_AssignAstronaut
    @Astronaut_ID INT,
    @Mission_ID   INT,
    @Mission_Role VARCHAR(40)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @Start DATE, @End DATE, @Status VARCHAR(20);
        SELECT @Start = Planned_Launch,
               @End   = ISNULL(Planned_Return, Planned_Launch),
               @Status = Mission_Status
        FROM MISSION WHERE Mission_ID = @Mission_ID;

        IF @Start IS NULL
            THROW 50001, 'Mission not found.', 1;
        IF @Status IN ('Completed','Cancelled')
            THROW 50002, 'Cannot assign crew to a completed or cancelled mission.', 1;

        IF EXISTS (SELECT 1
                   FROM ASSIGNED_TO a
                   JOIN MISSION m ON m.Mission_ID = a.Mission_ID
                   WHERE a.Astronaut_ID = @Astronaut_ID
                     AND m.Mission_ID <> @Mission_ID
                     AND m.Mission_Status NOT IN ('Completed','Cancelled')
                     AND m.Planned_Launch <= @End
                     AND ISNULL(m.Planned_Return, m.Planned_Launch) >= @Start)
            THROW 50003, 'Astronaut is already assigned to an overlapping mission.', 1;

        INSERT INTO ASSIGNED_TO (Astronaut_ID, Mission_ID, Mission_Role, Assignment_Date)
        VALUES (@Astronaut_ID, @Mission_ID, @Mission_Role, CAST(GETDATE() AS DATE));

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO

/* 4) Procedure (transaction): receive cargo at an outpost (Member 4's form calls this) */
CREATE PROCEDURE sp_ReceiveCargo
    @Manifest_ID INT,
    @Cargo_ID    INT,
    @Qty         INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;

        IF @Qty <= 0
            THROW 50010, 'Quantity must be positive.', 1;

        UPDATE MANIFEST_CONTAINS
        SET Received_Qty = Received_Qty + @Qty
        WHERE Manifest_ID = @Manifest_ID AND Cargo_ID = @Cargo_ID;

        IF @@ROWCOUNT = 0
            THROW 50011, 'Item is not part of this manifest.', 1;
        -- CK_Contains_Received rejects receiving more than required

        UPDATE SUPPLY_MANIFEST
        SET Shipment_Status =
            CASE WHEN NOT EXISTS (SELECT 1 FROM MANIFEST_CONTAINS
                                  WHERE Manifest_ID = @Manifest_ID AND Received_Qty < Required_Qty)
                 THEN 'Delivered' ELSE 'Partially Received' END
        WHERE Manifest_ID = @Manifest_ID;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO


/* =====================================================================
   PART 1.4  MEMBER 4 - TABLES
   ===================================================================== */

/* =====================================================================
   MEMBER 4 - Outpost Operations                 (SQL Server / T-SQL)
   Tables : OUTPOST, HARVESTED_RESOURCE, LIFE_SUPPORT_LOG,
            EMERGENCY_PROTOCOL, APPLIES_TO
   Mapping from the ER report:
     HOSTS      (CELESTIAL_BODY 1 : N OUTPOST, total for OUTPOST) -> OUTPOST.Body_ID NOT NULL
     COLLECTS   (OUTPOST 1 : N HARVESTED_RESOURCE, total)         -> HARVESTED_RESOURCE.Outpost_ID NOT NULL
                relationship attribute Recorded_By                -> HARVESTED_RESOURCE.Recorded_By
                                                                     (FK to OUTPOST_OFFICER.User_ID)
     RECORDS    (identifying, weak entity LIFE_SUPPORT_LOG)       -> PK (Outpost_ID, Log_Timestamp)
     APPLIES_TO (OUTPOST M : N EMERGENCY_PROTOCOL)                -> table APPLIES_TO + Activation_Status
     DELIVERS_TO is in MISSION.Outpost_ID (Member 3)
   Foreign keys and report views are NOT created here -> see Foreign Keys.sql
   ===================================================================== */

/* ---------- OUTPOST ---------- */
CREATE TABLE OUTPOST (
    Outpost_ID     INT IDENTITY(1,1) NOT NULL,
    Outpost_Name   NVARCHAR(100) NOT NULL,
    Facility_Type  VARCHAR(30)   NOT NULL,
    Coordinates    VARCHAR(60)   NOT NULL,
    Max_Capacity   INT           NOT NULL,          -- max crew on site
    Op_Status      VARCHAR(20)   NOT NULL CONSTRAINT DF_Outpost_Status DEFAULT 'Under Construction',
    Body_ID        INT           NOT NULL,          -- HOSTS -> CELESTIAL_BODY (Member 1)
    CONSTRAINT PK_OUTPOST PRIMARY KEY (Outpost_ID),
    CONSTRAINT UQ_Outpost_Name UNIQUE (Outpost_Name),
    CONSTRAINT CK_Outpost_Type CHECK (Facility_Type IN
        ('Habitat','Research Station','Mining Base','Refinery','Relay Station','Depot')),
    CONSTRAINT CK_Outpost_Status CHECK (Op_Status IN
        ('Under Construction','Operational','Limited','Emergency','Evacuated','Decommissioned')),
    CONSTRAINT CK_Outpost_Capacity CHECK (Max_Capacity > 0)
);
GO

/* ---------- HARVESTED_RESOURCE (COLLECTS: total participation) ---------- */
CREATE TABLE HARVESTED_RESOURCE (
    Resource_ID     INT IDENTITY(1,1) NOT NULL,
    Resource_Type   VARCHAR(30)   NOT NULL,
    Quantity        DECIMAL(12,2) NOT NULL,
    Unit_Measure    VARCHAR(5)    NOT NULL,
    Collection_Site NVARCHAR(100) NOT NULL,
    Collection_Dt   DATETIME2(0)  NOT NULL CONSTRAINT DF_Resource_Date DEFAULT (SYSDATETIME()),
    Outpost_ID      INT           NOT NULL,
    Recorded_By     INT           NOT NULL,         -- OUTPOST_OFFICER.User_ID (Member 1)
    CONSTRAINT PK_HARVESTED_RESOURCE PRIMARY KEY (Resource_ID),
    CONSTRAINT CK_Resource_Type CHECK (Resource_Type IN
        ('Water Ice','Oxygen','Hydrogen','Methane','Ethane','Nitrogen','Carbon Dioxide',
         'Ammonia','Helium-3','Regolith','Iron Ore','Nickel','Silicon')),
    CONSTRAINT CK_Resource_Qty  CHECK (Quantity > 0),
    CONSTRAINT CK_Resource_Unit CHECK (Unit_Measure IN ('kg','t','L','m3'))
);
GO

/* ---------- LIFE_SUPPORT_LOG (weak entity, owner OUTPOST via RECORDS) ---------- */
CREATE TABLE LIFE_SUPPORT_LOG (
    Outpost_ID     INT           NOT NULL,
    Log_Timestamp  DATETIME2(0)  NOT NULL,          -- partial key
    O2_Level_Pct   DECIMAL(5,2)  NOT NULL,
    Pressure_kPa   DECIMAL(6,2)  NOT NULL,
    Temperature_C  DECIMAL(5,2)  NOT NULL,
    Water_Liters   DECIMAL(10,2) NOT NULL,
    Alert_Flag     BIT           NOT NULL CONSTRAINT DF_LSL_Alert DEFAULT 0,  -- set by trigger
    CONSTRAINT PK_LIFE_SUPPORT_LOG PRIMARY KEY (Outpost_ID, Log_Timestamp),
    CONSTRAINT CK_LSL_O2       CHECK (O2_Level_Pct BETWEEN 0 AND 100),
    CONSTRAINT CK_LSL_Pressure CHECK (Pressure_kPa BETWEEN 0 AND 200),
    CONSTRAINT CK_LSL_Temp     CHECK (Temperature_C BETWEEN -100 AND 100),
    CONSTRAINT CK_LSL_Water    CHECK (Water_Liters >= 0)
);
GO

/* ---------- EMERGENCY_PROTOCOL ---------- */
CREATE TABLE EMERGENCY_PROTOCOL (
    Protocol_ID     INT IDENTITY(1,1) NOT NULL,
    Protocol_Code   VARCHAR(20)    NOT NULL,
    Hazard_Cat      VARCHAR(30)    NOT NULL,
    Severity_Level  VARCHAR(10)    NOT NULL,
    Response_Steps  NVARCHAR(1000) NOT NULL,
    CONSTRAINT PK_EMERGENCY_PROTOCOL PRIMARY KEY (Protocol_ID),
    CONSTRAINT UQ_Protocol_Code UNIQUE (Protocol_Code),
    CONSTRAINT CK_Protocol_Hazard CHECK (Hazard_Cat IN
        ('Oxygen System','Pressure Loss','Thermal Control','Water Supply','Fire','Medical',
         'Radiation','Dust Storm','Supply Shortage','Equipment Malfunction','Communication Loss')),
    CONSTRAINT CK_Protocol_Severity CHECK (Severity_Level IN ('Low','Medium','High','Critical'))
);
GO

/* ---------- APPLIES_TO (OUTPOST M : N EMERGENCY_PROTOCOL) ---------- */
CREATE TABLE APPLIES_TO (
    Outpost_ID         INT         NOT NULL,
    Protocol_ID        INT         NOT NULL,
    Activation_Status  VARCHAR(15) NOT NULL CONSTRAINT DF_Applies_Status DEFAULT 'Standby',
    CONSTRAINT PK_APPLIES_TO PRIMARY KEY (Outpost_ID, Protocol_ID),
    CONSTRAINT CK_Applies_Status CHECK (Activation_Status IN ('Standby','Active','Resolved'))
);
GO

/* =====================================================================
   NON-TRIVIAL DB FEATURES
   ===================================================================== */

/* 1) Function: one place for the life-support safety thresholds
      O2 19.5-23.5 %, pressure 95-106 kPa, temperature 18-27 C, water >= 500 L
      Used by the trigger, the report views and the protocol lookup.          */
CREATE OR ALTER FUNCTION dbo.fn_LifeSupportCheck
(
    @O2       DECIMAL(5,2),
    @Pressure DECIMAL(6,2),
    @Temp     DECIMAL(5,2),
    @Water    DECIMAL(10,2)
)
RETURNS TABLE
AS
RETURN
    SELECT x.O2_Alert, x.Pressure_Alert, x.Temp_Alert, x.Water_Alert,
           CAST(CASE WHEN x.O2_Alert + x.Pressure_Alert + x.Temp_Alert + x.Water_Alert > 0
                     THEN 1 ELSE 0 END AS BIT) AS Alert_Flag,
           NULLIF(CONCAT_WS(', ',
                CASE WHEN x.O2_Alert       = 1 THEN 'Oxygen out of range'      END,
                CASE WHEN x.Pressure_Alert = 1 THEN 'Pressure out of range'    END,
                CASE WHEN x.Temp_Alert     = 1 THEN 'Temperature out of range' END,
                CASE WHEN x.Water_Alert    = 1 THEN 'Water reserve low'        END), '') AS Alert_Reason
    FROM (SELECT CASE WHEN @O2 < 19.5 OR @O2 > 23.5               THEN 1 ELSE 0 END AS O2_Alert,
                 CASE WHEN @Pressure < 95.0 OR @Pressure > 106.0  THEN 1 ELSE 0 END AS Pressure_Alert,
                 CASE WHEN @Temp < 18.0 OR @Temp > 27.0           THEN 1 ELSE 0 END AS Temp_Alert,
                 CASE WHEN @Water < 500                           THEN 1 ELSE 0 END AS Water_Alert) x;
GO

/* 2) Trigger: Alert_Flag is always derived from the readings (the app never sets it) */
CREATE TRIGGER trg_LifeSupportLog_Alert
ON LIFE_SUPPORT_LOG
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;     -- ignore the trigger's own update

    UPDATE l
    SET Alert_Flag = c.Alert_Flag
    FROM LIFE_SUPPORT_LOG l
    JOIN inserted i ON i.Outpost_ID = l.Outpost_ID AND i.Log_Timestamp = l.Log_Timestamp
    CROSS APPLY dbo.fn_LifeSupportCheck(l.O2_Level_Pct, l.Pressure_kPa,
                                        l.Temperature_C, l.Water_Liters) c;
END;
GO

/* 3) Procedure (transaction): record a harvested resource
      - outpost must be working (not Under Construction / Evacuated / Decommissioned)
      - Recorded_By must be an ACTIVE outpost officer (Member 1's tables)             */
CREATE OR ALTER PROCEDURE sp_RecordHarvest
    @Outpost_ID      INT,
    @Resource_Type   VARCHAR(30),
    @Quantity        DECIMAL(12,2),
    @Unit_Measure    VARCHAR(5),
    @Collection_Site NVARCHAR(100),
    @Recorded_By     INT,
    @Collection_Dt   DATETIME2(0) = NULL     -- NULL = now
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @Op VARCHAR(20);
        SELECT @Op = Op_Status FROM OUTPOST WITH (UPDLOCK) WHERE Outpost_ID = @Outpost_ID;

        IF @Op IS NULL
            THROW 50401, 'Outpost not found.', 1;
        IF @Op IN ('Under Construction','Evacuated','Decommissioned')
            THROW 50402, 'Resources cannot be recorded at an outpost that is not operating.', 1;
        IF @Quantity IS NULL OR @Quantity <= 0
            THROW 50403, 'Quantity must be positive.', 1;
        IF @Collection_Dt > SYSDATETIME()
            THROW 50404, 'Collection date cannot be in the future.', 1;
        IF NOT EXISTS (SELECT 1
                       FROM OUTPOST_OFFICER oo
                       JOIN [SYSTEM_USER] su ON su.User_ID = oo.User_ID
                       WHERE oo.User_ID = @Recorded_By
                         AND su.Account_Status = 'Active')
            THROW 50405, 'Recorded_By must be an active outpost officer.', 1;

        INSERT INTO HARVESTED_RESOURCE
            (Resource_Type, Quantity, Unit_Measure, Collection_Site, Collection_Dt, Outpost_ID, Recorded_By)
        VALUES
            (@Resource_Type, @Quantity, @Unit_Measure, @Collection_Site,
             ISNULL(@Collection_Dt, SYSDATETIME()), @Outpost_ID, @Recorded_By);

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO

/* 4) Procedure (transaction): activate an emergency protocol at an outpost
      A Critical protocol also switches the outpost to 'Emergency'.            */
CREATE OR ALTER PROCEDURE sp_ActivateProtocol
    @Outpost_ID  INT,
    @Protocol_ID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @Status VARCHAR(15), @Severity VARCHAR(10), @Op VARCHAR(20);

        SELECT @Status = a.Activation_Status, @Severity = p.Severity_Level
        FROM APPLIES_TO a WITH (UPDLOCK)
        JOIN EMERGENCY_PROTOCOL p ON p.Protocol_ID = a.Protocol_ID
        WHERE a.Outpost_ID = @Outpost_ID AND a.Protocol_ID = @Protocol_ID;

        IF @Status IS NULL
            THROW 50411, 'This protocol does not apply to the selected outpost.', 1;
        IF @Status = 'Active'
            THROW 50412, 'Protocol is already active at this outpost.', 1;

        SELECT @Op = Op_Status FROM OUTPOST WITH (UPDLOCK) WHERE Outpost_ID = @Outpost_ID;
        IF @Op = 'Decommissioned'
            THROW 50413, 'Cannot activate a protocol at a decommissioned outpost.', 1;

        UPDATE APPLIES_TO
        SET Activation_Status = 'Active'
        WHERE Outpost_ID = @Outpost_ID AND Protocol_ID = @Protocol_ID;

        IF @Severity = 'Critical' AND @Op NOT IN ('Evacuated','Emergency')
            UPDATE OUTPOST SET Op_Status = 'Emergency' WHERE Outpost_ID = @Outpost_ID;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO

/* 5) Procedure (transaction): resolve an active protocol
      When no Critical protocol is still active, an 'Emergency' outpost
      goes back to 'Operational'.                                              */
CREATE OR ALTER PROCEDURE sp_ResolveProtocol
    @Outpost_ID  INT,
    @Protocol_ID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;

        UPDATE APPLIES_TO
        SET Activation_Status = 'Resolved'
        WHERE Outpost_ID = @Outpost_ID AND Protocol_ID = @Protocol_ID
          AND Activation_Status = 'Active';

        IF @@ROWCOUNT = 0
            THROW 50421, 'Protocol is not active at this outpost.', 1;

        IF NOT EXISTS (SELECT 1
                       FROM APPLIES_TO a
                       JOIN EMERGENCY_PROTOCOL p ON p.Protocol_ID = a.Protocol_ID
                       WHERE a.Outpost_ID = @Outpost_ID
                         AND a.Activation_Status = 'Active'
                         AND p.Severity_Level = 'Critical')
            UPDATE OUTPOST SET Op_Status = 'Operational'
            WHERE Outpost_ID = @Outpost_ID AND Op_Status = 'Emergency';

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO

/* 6) Procedure: emergency protocol lookup for one outpost
      Recommended = 1 when the outpost's latest life-support reading is out of
      range for that protocol's hazard category.                              */
CREATE OR ALTER PROCEDURE sp_ProtocolLookup
    @Outpost_ID  INT,
    @Hazard_Cat  VARCHAR(30) = NULL,
    @Only_Active BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Protocol_ID, p.Protocol_Code, p.Hazard_Cat, p.Severity_Level,
           p.Response_Steps, a.Activation_Status,
           CAST(CASE WHEN (p.Hazard_Cat = 'Oxygen System'   AND c.O2_Alert       = 1)
                       OR (p.Hazard_Cat = 'Pressure Loss'   AND c.Pressure_Alert = 1)
                       OR (p.Hazard_Cat = 'Thermal Control' AND c.Temp_Alert     = 1)
                       OR (p.Hazard_Cat = 'Water Supply'    AND c.Water_Alert    = 1)
                     THEN 1 ELSE 0 END AS BIT) AS Recommended
    FROM APPLIES_TO a
    JOIN EMERGENCY_PROTOCOL p ON p.Protocol_ID = a.Protocol_ID
    OUTER APPLY (SELECT TOP (1) l.O2_Level_Pct, l.Pressure_kPa, l.Temperature_C, l.Water_Liters
                 FROM LIFE_SUPPORT_LOG l
                 WHERE l.Outpost_ID = a.Outpost_ID
                 ORDER BY l.Log_Timestamp DESC) lt
    OUTER APPLY dbo.fn_LifeSupportCheck(lt.O2_Level_Pct, lt.Pressure_kPa,
                                        lt.Temperature_C, lt.Water_Liters) c
    WHERE a.Outpost_ID = @Outpost_ID
      AND (@Hazard_Cat IS NULL OR p.Hazard_Cat = @Hazard_Cat)
      AND (@Only_Active = 0 OR a.Activation_Status = 'Active')
    ORDER BY Recommended DESC,
             CASE p.Severity_Level WHEN 'Critical' THEN 1 WHEN 'High' THEN 2
                                   WHEN 'Medium' THEN 3 ELSE 4 END,
             p.Protocol_Code;
END;
GO

/* =====================================================================
   SIMPLE FORM PROCEDURES (one call per button in the C# forms)
   ===================================================================== */

/* 7) Save outpost: @Outpost_ID NULL = add new, otherwise update */
CREATE OR ALTER PROCEDURE sp_SaveOutpost
    @Outpost_ID    INT = NULL,
    @Outpost_Name  NVARCHAR(100),
    @Facility_Type VARCHAR(30),
    @Coordinates   VARCHAR(60),
    @Max_Capacity  INT,
    @Op_Status     VARCHAR(20),
    @Body_ID       INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM OUTPOST
               WHERE Outpost_Name = @Outpost_Name
                 AND (@Outpost_ID IS NULL OR Outpost_ID <> @Outpost_ID))
        THROW 50441, 'An outpost with this name already exists.', 1;

    IF @Outpost_ID IS NULL
        INSERT INTO OUTPOST (Outpost_Name, Facility_Type, Coordinates, Max_Capacity, Op_Status, Body_ID)
        VALUES (@Outpost_Name, @Facility_Type, @Coordinates, @Max_Capacity, @Op_Status, @Body_ID);
    ELSE
    BEGIN
        UPDATE OUTPOST
        SET Outpost_Name  = @Outpost_Name,
            Facility_Type = @Facility_Type,
            Coordinates   = @Coordinates,
            Max_Capacity  = @Max_Capacity,
            Op_Status     = @Op_Status,
            Body_ID       = @Body_ID
        WHERE Outpost_ID = @Outpost_ID;

        IF @@ROWCOUNT = 0
            THROW 50442, 'Outpost not found.', 1;
    END
END;
GO

/* 8) Delete outpost: only if it has no history; otherwise set it to Decommissioned */
CREATE OR ALTER PROCEDURE sp_DeleteOutpost
    @Outpost_ID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM HARVESTED_RESOURCE WHERE Outpost_ID = @Outpost_ID)
       OR EXISTS (SELECT 1 FROM MISSION WHERE Outpost_ID = @Outpost_ID)
        THROW 50443, 'Outpost has harvest or mission history. Set its status to Decommissioned instead.', 1;

    DELETE FROM OUTPOST WHERE Outpost_ID = @Outpost_ID;   -- logs and protocol links cascade

    IF @@ROWCOUNT = 0
        THROW 50442, 'Outpost not found.', 1;
END;
GO

/* 9) Add a life-support reading; returns the alert result so the form can show it */
CREATE OR ALTER PROCEDURE sp_AddLifeSupportReading
    @Outpost_ID    INT,
    @O2_Level_Pct  DECIMAL(5,2),
    @Pressure_kPa  DECIMAL(6,2),
    @Temperature_C DECIMAL(5,2),
    @Water_Liters  DECIMAL(10,2),
    @Log_Timestamp DATETIME2(0) = NULL      -- NULL = now
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Op VARCHAR(20), @Ts DATETIME2(0) = ISNULL(@Log_Timestamp, SYSDATETIME());

    SELECT @Op = Op_Status FROM OUTPOST WHERE Outpost_ID = @Outpost_ID;
    IF @Op IS NULL
        THROW 50451, 'Outpost not found.', 1;
    IF @Op = 'Decommissioned'
        THROW 50452, 'Cannot log readings for a decommissioned outpost.', 1;
    IF EXISTS (SELECT 1 FROM LIFE_SUPPORT_LOG WHERE Outpost_ID = @Outpost_ID AND Log_Timestamp = @Ts)
        THROW 50453, 'A reading already exists for this outpost at this time.', 1;

    INSERT INTO LIFE_SUPPORT_LOG (Outpost_ID, Log_Timestamp, O2_Level_Pct, Pressure_kPa, Temperature_C, Water_Liters)
    VALUES (@Outpost_ID, @Ts, @O2_Level_Pct, @Pressure_kPa, @Temperature_C, @Water_Liters);
    -- trg_LifeSupportLog_Alert sets Alert_Flag here

    SELECT l.Alert_Flag, c.Alert_Reason
    FROM LIFE_SUPPORT_LOG l
    CROSS APPLY dbo.fn_LifeSupportCheck(l.O2_Level_Pct, l.Pressure_kPa,
                                        l.Temperature_C, l.Water_Liters) c
    WHERE l.Outpost_ID = @Outpost_ID AND l.Log_Timestamp = @Ts;
END;
GO


/* =====================================================================
   PART 2 - FOREIGN KEYS, INDEXES, VIEWS, PROCEDURES, TRIGGERS
   ===================================================================== */


/* =====================================================================
   PART 2.1  MEMBER 1
   ===================================================================== */

/* =====================================================================
   MEMBER 1 - FOREIGN KEYS + ADMIN DASHBOARD & GUI VIEWS
   Run AFTER all members' table scripts  have been executed.
   ===================================================================== */

/* ---------- FOREIGN KEYS ---------- */
ALTER TABLE ADMIN ADD CONSTRAINT FK_Admin_User
    FOREIGN KEY (User_ID) REFERENCES [SYSTEM_USER](User_ID) ON DELETE CASCADE;

ALTER TABLE PLANNER ADD CONSTRAINT FK_Planner_User
    FOREIGN KEY (User_ID) REFERENCES [SYSTEM_USER](User_ID) ON DELETE CASCADE;

ALTER TABLE OUTPOST_OFFICER ADD CONSTRAINT FK_Officer_User
    FOREIGN KEY (User_ID) REFERENCES [SYSTEM_USER](User_ID) ON DELETE CASCADE;
GO

/* Indexes for login and role lookups */
CREATE INDEX IX_User_Role_Status ON [SYSTEM_USER](Role_Type, Account_Status);
GO

/* =====================================================================
   VIEWS FOR GUI & ADMIN DASHBOARD REPORTS
   ===================================================================== */

/* User Directory (shows role details without raw joins in C#) */
CREATE OR ALTER VIEW vw_UserDirectory AS
SELECT u.User_ID, u.Full_Name, u.Email, u.Role_Type, u.Account_Status,
       COALESCE(a.Admin_Clearance, p.Planning_Division, o.Assigned_Shift) AS Role_Detail
FROM [SYSTEM_USER] u
LEFT JOIN ADMIN a           ON a.User_ID = u.User_ID
LEFT JOIN PLANNER p         ON p.User_ID = u.User_ID
LEFT JOIN OUTPOST_OFFICER o ON o.User_ID = u.User_ID;
GO

/* REPORT 1 - Users per Role */
CREATE OR ALTER VIEW vw_UsersPerRole AS
SELECT Role_Type,
       COUNT(*) AS Total_Users,
       SUM(CASE WHEN Account_Status = 'Active' THEN 1 ELSE 0 END) AS Active_Users,
       SUM(CASE WHEN Account_Status = 'Inactive' THEN 1 ELSE 0 END) AS Inactive_Users
FROM [SYSTEM_USER]
GROUP BY Role_Type;
GO

/* REPORT 2 - Missions by Status (queries Member 3's MISSION table) */
CREATE OR ALTER VIEW vw_MissionsByStatus AS
SELECT Mission_Status,
       COUNT(*) AS Mission_Count
FROM MISSION
GROUP BY Mission_Status;
GO

/* REPORT 3 - Overall System Activity Summary (cross-module KPIs) */
CREATE OR ALTER VIEW vw_SystemActivitySummary AS
SELECT
    (SELECT COUNT(*) FROM [SYSTEM_USER] WHERE Account_Status = 'Active') AS Active_Users,
    (SELECT COUNT(*) FROM ASTRONAUT)                                    AS Total_Astronauts,
    (SELECT COUNT(*) FROM SPACECRAFT)                                   AS Total_Spacecraft,
    (SELECT COUNT(*) FROM MISSION WHERE Mission_Status = 'In Progress') AS Active_Missions,
    (SELECT COUNT(*) FROM OUTPOST WHERE Op_Status = 'Operational')      AS Operational_Outposts,
    (SELECT COUNT(*) FROM LIFE_SUPPORT_LOG WHERE Alert_Flag = 1)        AS Active_LifeSupport_Alerts;
GO

/* =====================================================================
   PART 2.2  MEMBER 2
   ===================================================================== */

/* =====================================================================
   MEMBER 2 - FOREIGN KEYS + VIEWS + AVAILABILITY CHECKER + TRIGGERS
   ===================================================================== */

/* ---------- FOREIGN KEYS ---------- */
ALTER TABLE ASTRONAUT ADD CONSTRAINT FK_Astronaut_Spec                  -- HAS_SPEC
    FOREIGN KEY (Spec_ID) REFERENCES SPECIALIZATION(Spec_ID);

ALTER TABLE ASTRONAUT_QUALIFICATION ADD CONSTRAINT FK_AstQual_Astronaut -- multivalued attribute
    FOREIGN KEY (Astronaut_ID) REFERENCES ASTRONAUT(Astronaut_ID) ON DELETE CASCADE;
GO

/* Indexes on columns used by the forms and reports */
CREATE INDEX IX_Astronaut_Spec   ON ASTRONAUT(Spec_ID);
CREATE INDEX IX_Astronaut_Status ON ASTRONAUT(Availability_Status);
GO

/* =====================================================================
   VIEWS FOR THE GUI (names instead of IDs) AND THE REPORTS
   ===================================================================== */

/* Dropdown: specializations */
CREATE OR ALTER VIEW vw_SpecializationList AS
SELECT Spec_ID, Spec_Title
FROM SPECIALIZATION;
GO

/* Astronaut grid (search / edit form) */
CREATE OR ALTER VIEW vw_AstronautList AS
SELECT a.Astronaut_ID,
       a.Fname + ISNULL(' ' + a.Minit + '.', '') + ' ' + a.Lname AS Full_Name,
       a.Fname, a.Minit, a.Lname, a.DOB,
       DATEDIFF(YEAR, a.DOB, GETDATE())
         - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, a.DOB, GETDATE()), a.DOB) > CAST(GETDATE() AS DATE)
                THEN 1 ELSE 0 END                                      AS Age,
       a.Nationality, a.Years_Experience,
       CASE WHEN a.Years_Experience >= 10 THEN 'Veteran'
            WHEN a.Years_Experience >= 3  THEN 'Intermediate'
            ELSE 'Rookie' END                                          AS Experience_Level,
       a.Availability_Status,
       a.Spec_ID, s.Spec_Title,
       (SELECT STRING_AGG(q.Qualification, '; ') WITHIN GROUP (ORDER BY q.Qualification)
        FROM ASTRONAUT_QUALIFICATION q
        WHERE q.Astronaut_ID = a.Astronaut_ID)                         AS Qualifications
FROM ASTRONAUT a
JOIN SPECIALIZATION s ON s.Spec_ID = a.Spec_ID;
GO

/* Dropdown for Member 3's "assign crew" form: only astronauts who can fly */
CREATE OR ALTER VIEW vw_AstronautPicker AS
SELECT Astronaut_ID, Full_Name + ' - ' + Spec_Title AS Display_Name, Spec_ID, Years_Experience
FROM vw_AstronautList
WHERE Availability_Status = 'Available';
GO

/* Spacecraft / launchpad grids */
CREATE OR ALTER VIEW vw_SpacecraftList AS
SELECT Spacecraft_ID, Spacecraft_Name, Model_Type, Crew_Capacity, Cargo_Cap_Kg, Op_Status
FROM SPACECRAFT;
GO

CREATE OR ALTER VIEW vw_LaunchpadList AS
SELECT Pad_ID, Pad_Name, Spaceport_Loc, Max_Payload_Cls, Avail_Status
FROM LAUNCHPAD;
GO

/* Dropdowns for Member 3's "scheduling window" form */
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

/* REPORT 1a - Astronaut roster (one row per astronaut, with mission load) */
CREATE OR ALTER VIEW vw_AstronautRoster AS
SELECT a.Astronaut_ID, a.Full_Name, a.Spec_Title, a.Years_Experience, a.Experience_Level,
       a.Nationality, a.Age, a.Availability_Status, a.Qualifications,
       ISNULL(l.Total_Missions, 0)    AS Total_Missions,
       ISNULL(l.Active_Missions, 0)   AS Active_Or_Upcoming_Missions
FROM vw_AstronautList a
OUTER APPLY (SELECT COUNT(*) AS Total_Missions,
                    SUM(CASE WHEN m.Mission_Status IN ('Planned','Scheduled','In Progress') THEN 1 ELSE 0 END) AS Active_Missions
             FROM ASSIGNED_TO at
             JOIN MISSION m ON m.Mission_ID = at.Mission_ID
             WHERE at.Astronaut_ID = a.Astronaut_ID) l;
GO

/* REPORT 1b - Roster by specialization and experience band (specializations with 0 astronauts included) */
CREATE OR ALTER VIEW vw_AstronautRosterBySpec AS
SELECT s.Spec_ID, s.Spec_Title,
       COUNT(a.Astronaut_ID)                                                   AS Astronauts,
       SUM(CASE WHEN a.Availability_Status = 'Available' THEN 1 ELSE 0 END)    AS Available_Now,
       SUM(CASE WHEN a.Years_Experience < 3 THEN 1 ELSE 0 END)                 AS Rookies,
       SUM(CASE WHEN a.Years_Experience BETWEEN 3 AND 9 THEN 1 ELSE 0 END)     AS Intermediate,
       SUM(CASE WHEN a.Years_Experience >= 10 THEN 1 ELSE 0 END)               AS Veterans,
       CAST(AVG(CAST(a.Years_Experience AS DECIMAL(5,2))) AS DECIMAL(5,2))     AS Avg_Experience,
       MAX(a.Years_Experience)                                                 AS Max_Experience
FROM SPECIALIZATION s
LEFT JOIN ASTRONAUT a ON a.Spec_ID = s.Spec_ID
GROUP BY s.Spec_ID, s.Spec_Title;
GO

/* REPORT 2a - Fleet status / utilization (one row per spacecraft) */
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
                    SUM(CASE WHEN m.Mission_Status = 'Completed'  THEN 1 ELSE 0 END) AS Completed_Missions,
                    SUM(CASE WHEN m.Mission_Status = 'In Progress' THEN 1 ELSE 0 END) AS Running_Missions,
                    SUM(CASE WHEN m.Mission_Status IN ('Planned','Scheduled') THEN 1 ELSE 0 END) AS Upcoming_Missions,
                    SUM(CASE WHEN m.Mission_Status = 'Cancelled'  THEN 1 ELSE 0 END) AS Cancelled_Missions,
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

/* REPORT 2b - Launchpad status / utilization (one row per pad) */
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
                    SUM(CASE WHEN m.Mission_Status = 'Completed'  THEN 1 ELSE 0 END) AS Completed_Missions,
                    SUM(CASE WHEN m.Mission_Status = 'In Progress' THEN 1 ELSE 0 END) AS Running_Missions,
                    SUM(CASE WHEN m.Mission_Status IN ('Planned','Scheduled') THEN 1 ELSE 0 END) AS Upcoming_Missions,
                    SUM(CASE WHEN m.Mission_Status = 'Cancelled'  THEN 1 ELSE 0 END) AS Cancelled_Missions,
                    MIN(CASE WHEN m.Mission_Status IN ('Planned','Scheduled') THEN m.Planned_Launch END) AS Next_Launch,
                    MAX(CASE WHEN m.Mission_Status IN ('Completed','In Progress') THEN m.Planned_Launch END) AS Last_Used
             FROM MISSION m
             WHERE m.Pad_ID = p.Pad_ID) x;
GO

/* REPORT 2c - Fleet and launchpad status summary (for a chart) */
CREATE OR ALTER VIEW vw_FleetStatusSummary AS
SELECT 'Spacecraft' AS Asset_Type, Op_Status AS Status, COUNT(*) AS Total
FROM SPACECRAFT GROUP BY Op_Status
UNION ALL
SELECT 'Launchpad', Avail_Status, COUNT(*)
FROM LAUNCHPAD GROUP BY Avail_Status;
GO

/* =====================================================================
   AVAILABILITY CHECKER  (agreed with Member 3)
   Uses the SAME overlap rule as Member 3's sp_CheckMissionConflicts:
     a resource is busy when it is on a mission that is not Completed/Cancelled
     and  Planned_Launch <= @End  AND  ISNULL(Planned_Return, Planned_Launch) >= @Start
   Pass @ExcludeMission when editing an existing mission.
   @OnlyAvailable = 1 returns only the free ones (for dropdowns),
   0 returns everyone with the reason (for the checker grid).
   ===================================================================== */
CREATE OR ALTER PROCEDURE sp_AvailableAstronauts
    @Start          DATE,
    @End            DATE,
    @Spec_ID        INT = NULL,
    @ExcludeMission INT = NULL,
    @OnlyAvailable  BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF @End < @Start
        THROW 50241, 'End date cannot be before the start date.', 1;

    SELECT a.Astronaut_ID, a.Full_Name, a.Spec_ID, a.Spec_Title, a.Years_Experience, a.Availability_Status,
           c.Mission_Code AS Conflicting_Mission,
           CAST(CASE WHEN a.Availability_Status = 'Available' AND c.Mission_Code IS NULL
                     THEN 1 ELSE 0 END AS BIT) AS Is_Available,
           CASE WHEN a.Availability_Status <> 'Available' THEN a.Availability_Status
                WHEN c.Mission_Code IS NOT NULL            THEN 'Busy on ' + c.Mission_Code
                ELSE 'Available' END AS Availability_Note
    FROM vw_AstronautList a
    OUTER APPLY (SELECT TOP (1) m.Mission_Code
                 FROM ASSIGNED_TO at
                 JOIN MISSION m ON m.Mission_ID = at.Mission_ID
                 WHERE at.Astronaut_ID = a.Astronaut_ID
                   AND m.Mission_Status NOT IN ('Completed','Cancelled')
                   AND m.Planned_Launch <= @End
                   AND ISNULL(m.Planned_Return, m.Planned_Launch) >= @Start
                   AND (@ExcludeMission IS NULL OR m.Mission_ID <> @ExcludeMission)
                 ORDER BY m.Planned_Launch) c
    WHERE (@Spec_ID IS NULL OR a.Spec_ID = @Spec_ID)
      AND (@OnlyAvailable = 0 OR (a.Availability_Status = 'Available' AND c.Mission_Code IS NULL))
    ORDER BY Is_Available DESC, a.Years_Experience DESC, a.Full_Name;
END;
GO

CREATE OR ALTER PROCEDURE sp_AvailableSpacecraft
    @Start          DATE,
    @End            DATE,
    @Min_Crew       INT           = NULL,
    @Min_Cargo_Kg   DECIMAL(12,2) = NULL,
    @ExcludeMission INT           = NULL,
    @OnlyAvailable  BIT           = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF @End < @Start
        THROW 50241, 'End date cannot be before the start date.', 1;

    SELECT s.Spacecraft_ID, s.Spacecraft_Name, s.Model_Type, s.Crew_Capacity, s.Cargo_Cap_Kg, s.Op_Status,
           c.Mission_Code AS Conflicting_Mission,
           CAST(CASE WHEN s.Op_Status = 'Active' AND c.Mission_Code IS NULL
                     THEN 1 ELSE 0 END AS BIT) AS Is_Available,
           CASE WHEN s.Op_Status <> 'Active'      THEN s.Op_Status
                WHEN c.Mission_Code IS NOT NULL   THEN 'Busy on ' + c.Mission_Code
                ELSE 'Available' END AS Availability_Note
    FROM SPACECRAFT s
    OUTER APPLY (SELECT TOP (1) m.Mission_Code
                 FROM MISSION m
                 WHERE m.Spacecraft_ID = s.Spacecraft_ID
                   AND m.Mission_Status NOT IN ('Completed','Cancelled')
                   AND m.Planned_Launch <= @End
                   AND ISNULL(m.Planned_Return, m.Planned_Launch) >= @Start
                   AND (@ExcludeMission IS NULL OR m.Mission_ID <> @ExcludeMission)
                 ORDER BY m.Planned_Launch) c
    WHERE (@Min_Crew     IS NULL OR s.Crew_Capacity >= @Min_Crew)
      AND (@Min_Cargo_Kg IS NULL OR s.Cargo_Cap_Kg  >= @Min_Cargo_Kg)
      AND (@OnlyAvailable = 0 OR (s.Op_Status = 'Active' AND c.Mission_Code IS NULL))
    ORDER BY Is_Available DESC, s.Spacecraft_Name;
END;
GO

CREATE OR ALTER PROCEDURE sp_AvailableLaunchpads
    @Start           DATE,
    @End             DATE,
    @Min_Payload_Cls VARCHAR(15) = NULL,     -- 'Light' | 'Medium' | 'Heavy' | 'Super Heavy' (or better)
    @ExcludeMission  INT         = NULL,
    @OnlyAvailable   BIT         = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF @End < @Start
        THROW 50241, 'End date cannot be before the start date.', 1;

    SELECT p.Pad_ID, p.Pad_Name, p.Spaceport_Loc, p.Max_Payload_Cls, p.Avail_Status,
           c.Mission_Code AS Conflicting_Mission,
           CAST(CASE WHEN p.Avail_Status = 'Available' AND c.Mission_Code IS NULL
                     THEN 1 ELSE 0 END AS BIT) AS Is_Available,
           CASE WHEN p.Avail_Status <> 'Available' THEN p.Avail_Status
                WHEN c.Mission_Code IS NOT NULL    THEN 'Busy on ' + c.Mission_Code
                ELSE 'Available' END AS Availability_Note
    FROM LAUNCHPAD p
    OUTER APPLY (SELECT TOP (1) m.Mission_Code
                 FROM MISSION m
                 WHERE m.Pad_ID = p.Pad_ID
                   AND m.Mission_Status NOT IN ('Completed','Cancelled')
                   AND m.Planned_Launch <= @End
                   AND ISNULL(m.Planned_Return, m.Planned_Launch) >= @Start
                   AND (@ExcludeMission IS NULL OR m.Mission_ID <> @ExcludeMission)
                 ORDER BY m.Planned_Launch) c
    WHERE (@Min_Payload_Cls IS NULL OR dbo.fn_PayloadRank(p.Max_Payload_Cls) >= dbo.fn_PayloadRank(@Min_Payload_Cls))
      AND (@OnlyAvailable = 0 OR (p.Avail_Status = 'Available' AND c.Mission_Code IS NULL))
    ORDER BY Is_Available DESC, p.Pad_Name;
END;
GO

/* Astronaut search form: every filter is optional */
CREATE OR ALTER PROCEDURE sp_SearchAstronauts
    @Name           NVARCHAR(100) = NULL,
    @Spec_ID        INT           = NULL,
    @Nationality    VARCHAR(50)   = NULL,
    @Min_Experience INT           = NULL,
    @Status         VARCHAR(20)   = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM vw_AstronautList
    WHERE (@Name           IS NULL OR Full_Name LIKE N'%' + @Name + N'%')
      AND (@Spec_ID        IS NULL OR Spec_ID = @Spec_ID)
      AND (@Nationality    IS NULL OR Nationality = @Nationality)
      AND (@Min_Experience IS NULL OR Years_Experience >= @Min_Experience)
      AND (@Status         IS NULL OR Availability_Status = @Status)
    ORDER BY Full_Name;
END;
GO

/* =====================================================================
   TRIGGERS - protect running schedules (cross-module with Member 3's MISSION)
   A spacecraft / launchpad cannot be put into Maintenance, Retired or
   Decommissioned while a Planned, Scheduled or In Progress mission uses it.
   ===================================================================== */
CREATE OR ALTER TRIGGER trg_Spacecraft_StatusGuard ON SPACECRAFT AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(Op_Status) RETURN;

    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN deleted d ON d.Spacecraft_ID = i.Spacecraft_ID
               WHERE i.Op_Status IN ('Maintenance','Retired')
                 AND d.Op_Status <> i.Op_Status
                 AND EXISTS (SELECT 1 FROM MISSION m
                             WHERE m.Spacecraft_ID = i.Spacecraft_ID
                               AND m.Mission_Status IN ('Planned','Scheduled','In Progress')))
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 50231, 'Spacecraft is allocated to a planned, scheduled or running mission. Re-allocate that mission first.', 1;
    END
END;
GO

CREATE OR ALTER TRIGGER trg_Launchpad_StatusGuard ON LAUNCHPAD AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(Avail_Status) RETURN;

    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN deleted d ON d.Pad_ID = i.Pad_ID
               WHERE i.Avail_Status IN ('Under Maintenance','Decommissioned')
                 AND d.Avail_Status <> i.Avail_Status
                 AND EXISTS (SELECT 1 FROM MISSION m
                             WHERE m.Pad_ID = i.Pad_ID
                               AND m.Mission_Status IN ('Planned','Scheduled','In Progress')))
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 50232, 'Launchpad is used by a planned, scheduled or running mission. Re-allocate that mission first.', 1;
    END
END;
GO


/* =====================================================================
   PART 2.3  MEMBER 4
   ===================================================================== */

/* =====================================================================
   MEMBER 4 - FOREIGN KEYS + REPORT VIEWS + CROSS-MODULE PROCEDURE
   Run AFTER all members' table scripts have been executed.
   Parent tables / key names below are ASSUMED from the ER report - match
   them to the team's shared data dictionary before running:
     CELESTIAL_BODY(Body_ID, Body_Name)
     OUTPOST_OFFICER(User_ID)
     [SYSTEM_USER](User_ID, Full_Name, Account_Status = 'Active')
     MISSION / SUPPLY_MANIFEST / MANIFEST_CONTAINS / CARGO_ITEM (Member 3)
   NOTE: SYSTEM_USER is a reserved word in SQL Server, so it is always
         written as [SYSTEM_USER] here.
   ===================================================================== */

/* ---------- FOREIGN KEYS ---------- */
ALTER TABLE OUTPOST ADD CONSTRAINT FK_Outpost_Body                 -- HOSTS
    FOREIGN KEY (Body_ID) REFERENCES CELESTIAL_BODY(Body_ID);

ALTER TABLE HARVESTED_RESOURCE ADD CONSTRAINT FK_Resource_Outpost  -- COLLECTS
    FOREIGN KEY (Outpost_ID) REFERENCES OUTPOST(Outpost_ID);
ALTER TABLE HARVESTED_RESOURCE ADD CONSTRAINT FK_Resource_Officer  -- Recorded_By
    FOREIGN KEY (Recorded_By) REFERENCES OUTPOST_OFFICER(User_ID);

ALTER TABLE LIFE_SUPPORT_LOG ADD CONSTRAINT FK_LSL_Outpost         -- RECORDS (identifying)
    FOREIGN KEY (Outpost_ID) REFERENCES OUTPOST(Outpost_ID) ON DELETE CASCADE;

ALTER TABLE APPLIES_TO ADD CONSTRAINT FK_Applies_Outpost
    FOREIGN KEY (Outpost_ID) REFERENCES OUTPOST(Outpost_ID) ON DELETE CASCADE;
ALTER TABLE APPLIES_TO ADD CONSTRAINT FK_Applies_Protocol
    FOREIGN KEY (Protocol_ID) REFERENCES EMERGENCY_PROTOCOL(Protocol_ID) ON DELETE CASCADE;
GO

/* Indexes on FK columns used by the forms and reports */
CREATE INDEX IX_Outpost_Body       ON OUTPOST(Body_ID);
CREATE INDEX IX_Resource_Outpost   ON HARVESTED_RESOURCE(Outpost_ID, Resource_Type);
CREATE INDEX IX_Resource_Officer   ON HARVESTED_RESOURCE(Recorded_By);
CREATE INDEX IX_Applies_Protocol   ON APPLIES_TO(Protocol_ID);
GO

/* =====================================================================
   VIEWS FOR THE GUI (names instead of IDs) AND THE REPORTS
   ===================================================================== */

/* Dropdown: celestial bodies */
CREATE OR ALTER VIEW vw_BodyList AS
SELECT Body_ID, Body_Name
FROM CELESTIAL_BODY;
GO

/* Dropdown: active outpost officers (for Recorded_By) */
CREATE OR ALTER VIEW vw_OfficerList AS
SELECT oo.User_ID, su.Full_Name
FROM OUTPOST_OFFICER oo
JOIN [SYSTEM_USER] su ON su.User_ID = oo.User_ID
WHERE su.Account_Status = 'Active';
GO

/* Outpost list for grids / dropdowns */
CREATE OR ALTER VIEW vw_OutpostList AS
SELECT o.Outpost_ID, o.Outpost_Name, o.Facility_Type, o.Coordinates, o.Max_Capacity,
       o.Op_Status, o.Body_ID, cb.Body_Name,
       (SELECT COUNT(*) FROM APPLIES_TO a
        WHERE a.Outpost_ID = o.Outpost_ID AND a.Activation_Status = 'Active') AS Active_Protocols
FROM OUTPOST o
JOIN CELESTIAL_BODY cb ON cb.Body_ID = o.Body_ID;
GO

/* Harvest records with outpost and officer names */
CREATE OR ALTER VIEW vw_HarvestLog AS
SELECT hr.Resource_ID, hr.Outpost_ID, o.Outpost_Name, cb.Body_Name,
       hr.Resource_Type, hr.Quantity, hr.Unit_Measure, hr.Collection_Site, hr.Collection_Dt,
       hr.Recorded_By, su.Full_Name AS Recorded_By_Name
FROM HARVESTED_RESOURCE hr
JOIN OUTPOST o         ON o.Outpost_ID = hr.Outpost_ID
JOIN CELESTIAL_BODY cb ON cb.Body_ID = o.Body_ID
JOIN [SYSTEM_USER] su  ON su.User_ID = hr.Recorded_By;
GO

/* REPORT 1 - Resource availability (per outpost and resource type) */
CREATE OR ALTER VIEW vw_ResourceAvailability AS
SELECT o.Outpost_ID, o.Outpost_Name, cb.Body_Name, o.Op_Status,
       hr.Resource_Type, hr.Unit_Measure,
       COUNT(*)              AS Harvest_Records,
       SUM(hr.Quantity)      AS Total_Quantity,
       MIN(hr.Collection_Dt) AS First_Collection,
       MAX(hr.Collection_Dt) AS Last_Collection
FROM HARVESTED_RESOURCE hr
JOIN OUTPOST o         ON o.Outpost_ID = hr.Outpost_ID
JOIN CELESTIAL_BODY cb ON cb.Body_ID = o.Body_ID
GROUP BY o.Outpost_ID, o.Outpost_Name, cb.Body_Name, o.Op_Status,
         hr.Resource_Type, hr.Unit_Measure;
GO

/* REPORT 2 - Supply consumption (cargo delivered to each outpost vs required) */
CREATE OR ALTER VIEW vw_SupplyConsumption AS
SELECT o.Outpost_ID, o.Outpost_Name, ci.Cargo_ID, ci.Item_Name, ci.Category,
       COUNT(DISTINCT sm.Manifest_ID)                 AS Manifests,
       SUM(mc.Required_Qty)                           AS Required_Qty,
       SUM(mc.Received_Qty)                           AS Received_Qty,
       SUM(mc.Required_Qty - mc.Received_Qty)         AS Outstanding_Qty,
       CAST(100.0 * SUM(mc.Received_Qty) / NULLIF(SUM(mc.Required_Qty), 0) AS DECIMAL(5,1)) AS Received_Pct,
       SUM(mc.Received_Qty * ci.Unit_Mass_Kg)         AS Received_Mass_Kg
FROM OUTPOST o
JOIN MISSION m            ON m.Outpost_ID = o.Outpost_ID AND m.Mission_Status <> 'Cancelled'
JOIN SUPPLY_MANIFEST sm   ON sm.Mission_ID = m.Mission_ID
JOIN MANIFEST_CONTAINS mc ON mc.Manifest_ID = sm.Manifest_ID
JOIN CARGO_ITEM ci        ON ci.Cargo_ID = mc.Cargo_ID
GROUP BY o.Outpost_ID, o.Outpost_Name, ci.Cargo_ID, ci.Item_Name, ci.Category;
GO

/* Incoming cargo still waiting to be received (feeds the receive-cargo form) */
CREATE OR ALTER VIEW vw_IncomingCargo AS
SELECT o.Outpost_ID, o.Outpost_Name, m.Mission_ID, m.Mission_Code, m.Mission_Name, m.Mission_Status,
       sm.Manifest_ID, sm.Manifest_Code, sm.Shipment_Status,
       ci.Cargo_ID, ci.Item_Name, mc.Required_Qty, mc.Received_Qty,
       mc.Required_Qty - mc.Received_Qty AS Remaining_Qty
FROM MANIFEST_CONTAINS mc
JOIN SUPPLY_MANIFEST sm ON sm.Manifest_ID = mc.Manifest_ID
JOIN MISSION m          ON m.Mission_ID = sm.Mission_ID
JOIN OUTPOST o          ON o.Outpost_ID = m.Outpost_ID
JOIN CARGO_ITEM ci      ON ci.Cargo_ID = mc.Cargo_ID
WHERE m.Mission_Status <> 'Cancelled'
  AND mc.Received_Qty < mc.Required_Qty;
GO

/* Life-support readings with the alert reason (monitoring grid) */
CREATE OR ALTER VIEW vw_LifeSupportLog AS
SELECT l.Outpost_ID, o.Outpost_Name, l.Log_Timestamp,
       l.O2_Level_Pct, l.Pressure_kPa, l.Temperature_C, l.Water_Liters,
       l.Alert_Flag, c.Alert_Reason
FROM LIFE_SUPPORT_LOG l
JOIN OUTPOST o ON o.Outpost_ID = l.Outpost_ID
CROSS APPLY dbo.fn_LifeSupportCheck(l.O2_Level_Pct, l.Pressure_kPa,
                                    l.Temperature_C, l.Water_Liters) c;
GO

/* REPORT 3 - Life-support conditions (summary + latest reading per outpost) */
CREATE OR ALTER VIEW vw_LifeSupportConditions AS
SELECT o.Outpost_ID, o.Outpost_Name, cb.Body_Name, o.Op_Status,
       s.Readings, s.Avg_O2_Pct, s.Min_O2_Pct, s.Avg_Pressure_kPa,
       s.Min_Temp_C, s.Max_Temp_C, s.Alert_Count,
       lt.Log_Timestamp AS Last_Reading,
       lt.O2_Level_Pct  AS Last_O2_Pct,
       lt.Pressure_kPa  AS Last_Pressure_kPa,
       lt.Temperature_C AS Last_Temp_C,
       lt.Water_Liters  AS Last_Water_Liters,
       lt.Water_Liters - fw.First_Water AS Water_Change_Liters,
       lt.Alert_Flag    AS Last_Alert_Flag,
       c.Alert_Reason   AS Last_Alert_Reason
FROM OUTPOST o
JOIN CELESTIAL_BODY cb ON cb.Body_ID = o.Body_ID
OUTER APPLY (SELECT COUNT(*)                              AS Readings,
                    CAST(AVG(l.O2_Level_Pct) AS DECIMAL(5,2)) AS Avg_O2_Pct,
                    MIN(l.O2_Level_Pct)                   AS Min_O2_Pct,
                    CAST(AVG(l.Pressure_kPa) AS DECIMAL(6,2)) AS Avg_Pressure_kPa,
                    MIN(l.Temperature_C)                  AS Min_Temp_C,
                    MAX(l.Temperature_C)                  AS Max_Temp_C,
                    SUM(CAST(l.Alert_Flag AS INT))        AS Alert_Count
             FROM LIFE_SUPPORT_LOG l
             WHERE l.Outpost_ID = o.Outpost_ID) s
OUTER APPLY (SELECT TOP (1) f.Water_Liters AS First_Water
             FROM LIFE_SUPPORT_LOG f
             WHERE f.Outpost_ID = o.Outpost_ID
             ORDER BY f.Log_Timestamp) fw
OUTER APPLY (SELECT TOP (1) l.*
             FROM LIFE_SUPPORT_LOG l
             WHERE l.Outpost_ID = o.Outpost_ID
             ORDER BY l.Log_Timestamp DESC) lt
OUTER APPLY dbo.fn_LifeSupportCheck(lt.O2_Level_Pct, lt.Pressure_kPa,
                                    lt.Temperature_C, lt.Water_Liters) c;
GO

/* Protocols per outpost with status (lookup grid) */
CREATE OR ALTER VIEW vw_OutpostProtocols AS
SELECT a.Outpost_ID, o.Outpost_Name, o.Op_Status,
       p.Protocol_ID, p.Protocol_Code, p.Hazard_Cat, p.Severity_Level, p.Response_Steps,
       a.Activation_Status
FROM APPLIES_TO a
JOIN OUTPOST o            ON o.Outpost_ID = a.Outpost_ID
JOIN EMERGENCY_PROTOCOL p ON p.Protocol_ID = a.Protocol_ID;
GO

/* =====================================================================
   CROSS-MODULE PROCEDURE (coordinated with Member 3)
   Receive cargo at an outpost: checks that the manifest is really going to
   this outpost, then calls Member 3's sp_ReceiveCargo, all in one transaction.
   ===================================================================== */
CREATE OR ALTER PROCEDURE sp_ReceiveCargoAtOutpost
    @Outpost_ID  INT,
    @Manifest_ID INT,
    @Cargo_ID    INT,
    @Qty         INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @Dest INT, @MStatus VARCHAR(20), @Op VARCHAR(20);

        SELECT @Dest = m.Outpost_ID, @MStatus = m.Mission_Status
        FROM SUPPLY_MANIFEST sm
        JOIN MISSION m ON m.Mission_ID = sm.Mission_ID
        WHERE sm.Manifest_ID = @Manifest_ID;

        IF @MStatus IS NULL
            THROW 50431, 'Manifest not found.', 1;
        IF @Dest IS NULL OR @Dest <> @Outpost_ID
            THROW 50432, 'This manifest is not destined for the selected outpost.', 1;
        IF @MStatus = 'Cancelled'
            THROW 50433, 'Cannot receive cargo from a cancelled mission.', 1;

        SELECT @Op = Op_Status FROM OUTPOST WHERE Outpost_ID = @Outpost_ID;
        IF @Op IN ('Evacuated','Decommissioned')
            THROW 50434, 'Outpost cannot receive cargo in its current status.', 1;

        EXEC sp_ReceiveCargo @Manifest_ID = @Manifest_ID, @Cargo_ID = @Cargo_ID, @Qty = @Qty;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO


/* =====================================================================
   PART 2.4  MEMBER 3
   ===================================================================== */

/* =====================================================================
   MEMBER 3 - FOREIGN KEYS
   Run AFTER all members' table scripts (01..04) have been executed.
   Parent tables / key names below are ASSUMED - match them to the
   team's shared data dictionary before running:
     PLANNER(User_ID)  SPACECRAFT(Spacecraft_ID)  LAUNCHPAD(Pad_ID)
     CELESTIAL_BODY(Body_ID)  OUTPOST(Outpost_ID)  ASTRONAUT(Astronaut_ID)
   ===================================================================== */

ALTER TABLE MISSION ADD CONSTRAINT FK_Mission_Spacecraft
    FOREIGN KEY (Spacecraft_ID) REFERENCES SPACECRAFT(Spacecraft_ID);
ALTER TABLE MISSION ADD CONSTRAINT FK_Mission_Launchpad
    FOREIGN KEY (Pad_ID) REFERENCES LAUNCHPAD(Pad_ID);
ALTER TABLE MISSION ADD CONSTRAINT FK_Mission_Body
    FOREIGN KEY (Body_ID) REFERENCES CELESTIAL_BODY(Body_ID);
ALTER TABLE MISSION ADD CONSTRAINT FK_Mission_Planner
    FOREIGN KEY (Planner_ID) REFERENCES PLANNER(User_ID);
ALTER TABLE MISSION ADD CONSTRAINT FK_Mission_Outpost
    FOREIGN KEY (Outpost_ID) REFERENCES OUTPOST(Outpost_ID);

ALTER TABLE ASSIGNED_TO ADD CONSTRAINT FK_Assigned_Astronaut
    FOREIGN KEY (Astronaut_ID) REFERENCES ASTRONAUT(Astronaut_ID);
ALTER TABLE ASSIGNED_TO ADD CONSTRAINT FK_Assigned_Mission
    FOREIGN KEY (Mission_ID) REFERENCES MISSION(Mission_ID) ON DELETE CASCADE;

ALTER TABLE SUPPLY_MANIFEST ADD CONSTRAINT FK_Manifest_Mission
    FOREIGN KEY (Mission_ID) REFERENCES MISSION(Mission_ID) ON DELETE CASCADE;

ALTER TABLE MANIFEST_CONTAINS ADD CONSTRAINT FK_Contains_Manifest
    FOREIGN KEY (Manifest_ID) REFERENCES SUPPLY_MANIFEST(Manifest_ID) ON DELETE CASCADE;
ALTER TABLE MANIFEST_CONTAINS ADD CONSTRAINT FK_Contains_Cargo
    FOREIGN KEY (Cargo_ID) REFERENCES CARGO_ITEM(Cargo_ID);
GO


/* =====================================================================
   PART 3 - SAMPLE DATA
   ===================================================================== */


/* =====================================================================
   PART 3.1  MEMBER 1
   ===================================================================== */

/* =====================================================================
   MEMBER 1 - SAMPLE DATA (run FIRST in the sample-data phase)
  
   Password_Hash below is SHA-256 of '123456':
         8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92
   ===================================================================== */

/* ---------- 1. USERS (20 rows: IDs 1-4 are PLANNERs) ---------- */
DECLARE @DefaultHash VARCHAR(256) = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92';

-- Planners (IDs 1..4)
EXEC sp_RegisterUser N'Aya Maher Mohsen',      'aya.planner@space.org',    @DefaultHash, 'PLANNER', 'Deep Space Logistics';
EXEC sp_RegisterUser N'Omar Khaled Nassar',    'omar.planner@space.org',   @DefaultHash, 'PLANNER', 'Orbital Trajectory Div';
EXEC sp_RegisterUser N'Nourhan Tarek Adel',    'nourhan.planner@space.org',@DefaultHash, 'PLANNER', 'Lunar & Mars Operations';
EXEC sp_RegisterUser N'Youssef Sherif Hany',   'youssef.planner@space.org',@DefaultHash, 'PLANNER', 'Outer Planets Exploration';

-- Admins (IDs 5..9)
EXEC sp_RegisterUser N'Hana Ismail Farouk',    'hana.admin@space.org',     @DefaultHash, 'ADMIN', 'Level-5 Omega';
EXEC sp_RegisterUser N'Salma Ahmed Asil',      'salma.admin@space.org',    @DefaultHash, 'ADMIN', 'Level-4 Fleet Command';
EXEC sp_RegisterUser N'Karim Mostafa Zaki',    'karim.admin@space.org',    @DefaultHash, 'ADMIN', 'Level-3 Security Ops';
EXEC sp_RegisterUser N'Mariam Walid Sami',     'mariam.admin@space.org',   @DefaultHash, 'ADMIN', 'Level-3 Audit & Access';
EXEC sp_RegisterUser N'Tarek Mahmoud Fathy',   'tarek.admin@space.org',    @DefaultHash, 'ADMIN', 'Level-2 System Support';

-- Outpost Officers (IDs 10..17)
EXEC sp_RegisterUser N'Larin Mohamed Samy',    'larin.officer@space.org',  @DefaultHash, 'OUTPOST_OFFICER', 'Alpha Shift (00:00-08:00)';
EXEC sp_RegisterUser N'Ziad Amr El-Masry',     'ziad.officer@space.org',   @DefaultHash, 'OUTPOST_OFFICER', 'Beta Shift (08:00-16:00)';
EXEC sp_RegisterUser N'Malak Hossam Fouad',    'malak.officer@space.org',  @DefaultHash, 'OUTPOST_OFFICER', 'Gamma Shift (16:00-00:00)';
EXEC sp_RegisterUser N'Seif Eldin Ashraf',     'seif.officer@space.org',   @DefaultHash, 'OUTPOST_OFFICER', 'Alpha Shift (00:00-08:00)';
EXEC sp_RegisterUser N'Farida Hesham Salem',   'farida.officer@space.org', @DefaultHash, 'OUTPOST_OFFICER', 'Beta Shift (08:00-16:00)';
EXEC sp_RegisterUser N'Ali Essam Mansour',     'ali.officer@space.org',    @DefaultHash, 'OUTPOST_OFFICER', 'Gamma Shift (16:00-00:00)';
EXEC sp_RegisterUser N'Jana Wael Ibrahim',     'jana.officer@space.org',   @DefaultHash, 'OUTPOST_OFFICER', 'Alpha Shift (00:00-08:00)';
EXEC sp_RegisterUser N'Ramy Magdy Tawfik',     'ramy.officer@space.org',   @DefaultHash, 'OUTPOST_OFFICER', 'Beta Shift (08:00-16:00)';

-- Extra Planners (IDs 18..20)
EXEC sp_RegisterUser N'Dina Sameh Lotfy',      'dina.planner@space.org',   @DefaultHash, 'PLANNER', 'Cargo & Manifest Div';
EXEC sp_RegisterUser N'Mostafa Adel Kamel',    'mostafa.planner@space.org',@DefaultHash, 'PLANNER', 'Emergency Response Div';
EXEC sp_RegisterUser N'Hagar Nabil Sobhy',     'hagar.planner@space.org',  @DefaultHash, 'PLANNER', 'Crew Scheduling Div';

UPDATE [SYSTEM_USER] SET Account_Status = 'Inactive' WHERE User_ID IN (9, 17);
GO

/* ---------- 2. SPECIALIZATION (20 rows) ---------- */
INSERT INTO SPECIALIZATION (Spec_Title, Description, Required_Cert) VALUES
('Mission Commander',           N'Overall mission authority, crew leadership, and emergency command', 'CMD-Level-1'),
('Spacecraft Pilot',            N'Ascent, orbital rendezvous, docking, and planetary landing control', 'PLT-Orbital-A'),
('Flight Engineer',             N'Propulsion, avionics, life-support, and hull maintenance',          'ENG-Sys-2'),
('Medical Officer',             N'Crew health, zero-G surgery, and radiation exposure treatment',     'MED-Space-1'),
('Astrobiologist',              N'Extraterrestrial biosignature detection and organic lab analysis',  'SCI-Bio-3'),
('Planetary Geologist',         N'Core drilling, mineral assay, and subsurface ice mapping',          'SCI-Geo-2'),
('Robotics Specialist',         N'Autonomous rover deployment, drone maintenance, and teleoperation', 'ROB-Ops-2'),
('Communications Officer',      N'Deep-space relay arrays, telemetry, and optical comms',             'COM-Net-1'),
('Nuclear Systems Tech',        N'Fission surface power and RTG thermal management',                  'PWR-Nuc-3'),
('Payload Specialist',          N'Cargo manifest verification, hazardous storage, and deployment',    'LOG-Pay-1'),
('EVA Operations Lead',         N'Extravehicular spacewalk planning and spacesuit diagnostics',       'EVA-Lead-2'),
('Life Support Specialist',     N'Closed-loop oxygen, water recovery, and hydroponic systems',        'LSS-Env-2'),
('Navigation Officer',          N'Interplanetary trajectory calculation and deep-space astrometry',   'NAV-Ast-2'),
('Chemical Engineer',           N'In-situ propellant production (ISRU) and atmospheric processing',   'ENG-Chm-2'),
('Atmospheric Scientist',       N'Planetary weather forecasting, dust storm and aerostat tracking',   'SCI-Atm-2'),
('Structural Engineer',         N'Outpost habitat assembly, radiation shielding, and airlock repair', 'ENG-Str-2'),
('Cybersecurity Analyst',       N'Flight computer hardening and encrypted telemetry defense',         'SEC-Flt-2'),
('Hydroponics Botanist',        N'Closed-ecology crop cultivation and nutrient cycling',              'SCI-Bot-1'),
('Propulsion Specialist',       N'Ion, nuclear-thermal, and chemical thruster diagnostics',           'ENG-Prp-3'),
('Mission Historian & Archivist',N'Scientific data curation, sample cataloging, and logging',         'DAT-Arc-1');
GO

/* ---------- 3. CELESTIAL_BODY (20 rows: IDs 1-8 match Member 3 & 4) ---------- */
INSERT INTO CELESTIAL_BODY (Body_Name, Body_Type, Orbital_Dist_AU, Surface_Gravity, Atmosphere) VALUES
('Moon',      'Moon',         1.0000, 1.620, 'None (Vacuum)'),
('Mars',      'Planet',       1.5240, 3.721, 'Thin CO2 (95%), N2, Ar'),
('Europa',    'Moon',         5.2040, 1.315, 'Tenuous O2 exosphere'),
('Titan',     'Moon',         9.5820, 1.352, 'Dense N2 (95%), CH4'),
('Ceres',     'Dwarf Planet', 2.7680, 0.284, 'Transient water vapor'),
('Venus',     'Planet',       0.7230, 8.870, 'Dense CO2, Sulfuric Acid clouds'),
('Ganymede',  'Moon',         5.2040, 1.428, 'Thin O2 exosphere'),
('Mercury',   'Planet',       0.3870, 3.700, 'Exosphere (Trace O2, Na, H2)'),
('Phobos',    'Moon',         1.5240, 0.006, 'None'),
('Deimos',    'Moon',         1.5240, 0.003, 'None'),
('Io',        'Moon',         5.2040, 1.796, 'Thin SO2 volcanic atmosphere'),
('Callisto',  'Moon',         5.2040, 1.235, 'Thin CO2 and O2'),
('Enceladus', 'Moon',         9.5820, 0.113, 'Water vapor cryovolcanic plumes'),
('Rhea',      'Moon',         9.5820, 0.264, 'Tenuous O2 and CO2'),
('Triton',    'Moon',        30.0700, 0.779, 'Thin N2 with trace CH4'),
('Pluto',     'Dwarf Planet',39.4800, 0.620, 'Thin N2, CH4, CO'),
('Vesta',     'Asteroid',     2.3620, 0.250, 'None'),
('Pallas',    'Asteroid',     2.7730, 0.210, 'None'),
('Eris',      'Dwarf Planet',67.7800, 0.820, 'Frozen N2/CH4 surface'),
('Titania',   'Moon',        19.1900, 0.379, 'Trace CO2');
GO

/* =====================================================================
   PART 3.2  MEMBER 2  (RECONSTRUCTED - see note)
   ===================================================================== */

/* ---------------------------------------------------------------------
   NOTE: RECONSTRUCTED sample data for Member 2's tables (the original
   file was not uploaded).  Member 3's seed data needs spacecraft 1-20,
   launchpads 1-20 and astronauts 1-20, so exactly 20 of each are here.
   --------------------------------------------------------------------- */

/* ---------- ASTRONAUT (20 rows) ----------
   Columns: Fname, Minit, Lname, DOB, Nationality, Years_Experience, Availability_Status, Spec_ID */
INSERT INTO ASTRONAUT (Fname, Minit, Lname, DOB, Nationality, Years_Experience, Availability_Status, Spec_ID) VALUES
(N'Amira',  'S', N'Hassan',     '1984-03-12', 'Egyptian',    14, 'Available', 1),
(N'James',  'R', N'Whitfield',  '1982-07-21', 'American',    16, 'Available', 2),
(N'Yuki',   'T', N'Tanaka',     '1987-11-02', 'Japanese',    11, 'Available', 3),
(N'Elena',  'M', N'Petrova',    '1985-05-30', 'Russian',     13, 'Available', 4),
(N'Carlos', 'A', N'Mendoza',    '1990-01-17', 'Mexican',      8, 'Available', 5),
(N'Priya',  'K', N'Nair',       '1991-09-08', 'Indian',       7, 'Available', 6),
(N'Lars',   'E', N'Johansson',  '1988-02-25', 'Swedish',     10, 'Available', 7),
(N'Fatima', 'Z', N'Al-Mansoori','1992-06-14', 'Emirati',      5, 'Available', 8),
(N'Wei',    NULL, N'Zhang',     '1986-12-03', 'Chinese',     12, 'Available', 9),
(N'Olivia', 'J', N'Bennett',    '1993-04-19', 'British',      4, 'Available', 10),
(N'Mateo',  'L', N'Rossi',      '1989-08-27', 'Italian',      9, 'Available', 11),
(N'Sofia',  'N', N'Dubois',     '1994-10-05', 'French',       3, 'Available', 12),
(N'Omar',   'K', N'Farouk',     '1983-01-09', 'Egyptian',    15, 'Available', 13),
(N'Hannah', 'P', N'Schneider',  '1995-03-22', 'German',       2, 'On Leave',  14),
(N'Daniel', 'O', N'Okafor',     '1990-11-30', 'Nigerian',     8, 'Available', 15),
(N'Mei',    'L', N'Chen',       '1996-07-11', 'Singaporean',  1, 'Training',  16),
(N'Lucas',  'G', N'Silva',      '1992-02-14', 'Brazilian',    6, 'Available', 17),
(N'Ingrid', 'A', N'Larsen',     '1997-05-06', 'Norwegian',    0, 'Training',  18),
(N'Noah',   'B', N'Fischer',    '1988-09-18', 'Canadian',    10, 'Available', 3),
(N'Layla',  'M', N'Haddad',     '1991-12-24', 'Jordanian',    7, 'Available', 2);
GO

/* ---------- ASTRONAUT_QUALIFICATION (multivalued, 40 rows) ---------- */
INSERT INTO ASTRONAUT_QUALIFICATION (Astronaut_ID, Qualification) VALUES
(1,'Command Certification Level 1'),(1,'Crisis Leadership'),
(2,'Orbital Piloting A'),(2,'Planetary Landing Certified'),
(3,'Propulsion Systems Level 2'),(3,'Avionics Maintenance'),
(4,'Zero-G Surgery'),(4,'Radiation Medicine'),
(5,'Astrobiology Lab Analyst'),(5,'Biosignature Detection'),
(6,'Core Drilling Operator'),(6,'Mineral Assay'),
(7,'Rover Teleoperation'),(7,'Drone Maintenance'),
(8,'Deep-Space Telemetry'),(8,'Optical Communications'),
(9,'Fission Surface Power'),(9,'RTG Thermal Management'),
(10,'Hazardous Cargo Handling'),(10,'Cargo Manifest Verification'),
(11,'EVA Suit Diagnostics'),(11,'Spacewalk Planning'),
(12,'Closed-Loop Life Support'),(12,'Water Recovery Systems'),
(13,'Trajectory Calculation'),(13,'Deep-Space Astrometry'),
(14,'ISRU Propellant Production'),
(15,'Planetary Weather Forecasting'),(15,'Aerostat Tracking'),
(16,'Habitat Assembly'),(16,'Airlock Repair'),
(17,'Flight Computer Hardening'),(17,'Encrypted Telemetry Defense'),
(18,'Closed-Ecology Crop Cultivation'),
(19,'Propulsion Systems Level 2'),(19,'Hull Maintenance'),
(20,'Orbital Piloting A'),(20,'Docking and Rendezvous'),(20,'Emergency First Responder'),
(2,'Emergency First Responder');
GO

/* ---------- SPACECRAFT (20 rows) ----------
   Columns: Spacecraft_Name, Model_Type, Crew_Capacity, Cargo_Cap_Kg, Op_Status
   (3 and 19 are in Maintenance: they only have Completed / Cancelled missions) */
INSERT INTO SPACECRAFT (Spacecraft_Name, Model_Type, Crew_Capacity, Cargo_Cap_Kg, Op_Status) VALUES
(N'Artemis Hauler I',      'Cargo Freighter',    4,  15000.00, 'Active'),
(N'Ares Pathfinder',       'Deep Space Cruiser', 12, 25000.00, 'Active'),
(N'Europa Clipper-X',      'Orbiter',            6,   4000.00, 'Maintenance'),
(N'Lunar Builder',         'Lander',             8,  30000.00, 'Active'),
(N'Mars Freighter Beta',   'Cargo Freighter',    4,  40000.00, 'Active'),
(N'Titan Surveyor',        'Orbiter',            6,   5000.00, 'Active'),
(N'Ceres Prospector',      'Lander',             6,  12000.00, 'Active'),
(N'Selene Courier',        'Cargo Freighter',    4,  18000.00, 'Active'),
(N'Venus Skimmer',         'Orbiter',            5,   3500.00, 'Active'),
(N'Mars Settler',          'Deep Space Cruiser', 12, 28000.00, 'Active'),
(N'Ganymede Explorer',     'Deep Space Cruiser', 10, 20000.00, 'Active'),
(N'Orion Crew Ferry',      'Crew Capsule',       6,   1500.00, 'Active'),
(N'Red Planet Tanker',     'Cargo Freighter',    4,  45000.00, 'Active'),
(N'Mercury Flyer',         'Orbiter',            5,   3000.00, 'Active'),
(N'Ceres Hauler',          'Cargo Freighter',    4,  35000.00, 'Active'),
(N'Europa Lander Delta',   'Lander',             8,  10000.00, 'Active'),
(N'Selene Solar Carrier',  'Cargo Freighter',    4,  22000.00, 'Active'),
(N'Titan Descent Vehicle', 'Lander',             6,   9000.00, 'Active'),
(N'Mars Rescue Runner',    'Crew Capsule',       6,   2500.00, 'Maintenance'),
(N'Relay Deployer',        'Orbiter',            4,   6000.00, 'Active');
GO

/* ---------- LAUNCHPAD (20 rows) ----------
   Columns: Pad_Name, Spaceport_Loc, Max_Payload_Cls, Avail_Status
   (3 and 19 are not Available: they only have Completed / Cancelled missions) */
INSERT INTO LAUNCHPAD (Pad_Name, Spaceport_Loc, Max_Payload_Cls, Avail_Status) VALUES
(N'Cape Horizon Pad 1',        N'Cape Canaveral, USA',          'Super Heavy', 'Available'),
(N'Cape Horizon Pad 2',        N'Cape Canaveral, USA',          'Heavy',       'Available'),
(N'Kourou ELA-4',              N'Kourou, French Guiana',        'Heavy',       'Under Maintenance'),
(N'Baikonur Site 81',          N'Baikonur, Kazakhstan',         'Heavy',       'Available'),
(N'Starbase Orbital Pad A',    N'Boca Chica, USA',              'Super Heavy', 'Available'),
(N'Tanegashima Y2',            N'Tanegashima, Japan',           'Medium',      'Available'),
(N'Wenchang LC-101',           N'Wenchang, China',              'Heavy',       'Available'),
(N'Sriharikota SLP',           N'Sriharikota, India',           'Medium',      'Available'),
(N'Vandenberg SLC-6',          N'Vandenberg, USA',              'Heavy',       'Available'),
(N'Starbase Orbital Pad B',    N'Boca Chica, USA',              'Super Heavy', 'Available'),
(N'Alcantara Pad 2',           N'Alcantara, Brazil',            'Light',       'Available'),
(N'Wallops Pad 0A',            N'Wallops Island, USA',          'Medium',      'Available'),
(N'Jiuquan LC-43',             N'Jiuquan, China',               'Heavy',       'Available'),
(N'Mahia LC-1',                N'Mahia Peninsula, New Zealand', 'Light',       'Available'),
(N'Vostochny Pad 1A',          N'Vostochny, Russia',            'Heavy',       'Available'),
(N'Kodiak Pad 3',              N'Kodiak Island, USA',           'Medium',      'Available'),
(N'Naro Pad 2',                N'Goheung, South Korea',         'Light',       'Available'),
(N'Andoya Pad 1',              N'Andoya, Norway',               'Light',       'Available'),
(N'Sea Launch Platform Equator',N'Equatorial Pacific',          'Heavy',       'Decommissioned'),
(N'Cape Horizon Pad 3',        N'Cape Canaveral, USA',          'Super Heavy', 'Available');
GO


/* =====================================================================
   PART 3.3  MEMBER 4
   ===================================================================== */

/* =====================================================================
   MEMBER 4 - SAMPLE DATA  (run after foreign keys, on an empty set of tables)
   Run order for sample data: Member 1 -> Member 2 -> Member 4 -> Member 3
   (Member 3's missions point to outposts 1-6, so outposts must exist first)
   ASSUMES the other members' sample data already contains:
     CELESTIAL_BODY IDs 1-8 = 1 Moon, 2 Mars, 3 Europa, 4 Titan, 5 Ceres,
                              6 Venus, 7 Ganymede, 8 Mercury
                              (same IDs Member 3's missions use)
     >= 1 OUTPOST_OFFICER row (Recorded_By is spread over all officers,
                              whatever their User_IDs are)
   Outposts 1-6 match Member 3's DELIVERS_TO data:
     1 Moon, 2 Mars, 3 Ceres, 4 Ganymede, 5 Mars (polar), 6 Europa
   ===================================================================== */

/* ---------- OUTPOST (20 rows) ----------
   Columns: Name, Facility_Type, Coordinates, Max_Capacity, Op_Status, Body_ID */
INSERT INTO OUTPOST (Outpost_Name, Facility_Type, Coordinates, Max_Capacity, Op_Status, Body_ID) VALUES
('Artemis Base Camp',        'Habitat',          '89.90S, 0.00E',     24, 'Operational',        1),
('Ares Prime Base',          'Habitat',          '18.40N, 77.50E',    30, 'Operational',        2),
('Occator Mining Base',      'Mining Base',      '19.80N, 239.30E',   12, 'Operational',        5),
('Ganymede Ice Station',     'Research Station', '30.00N, 140.00W',    8, 'Under Construction', 7),
('Korolev Polar Station',    'Research Station', '73.00N, 165.00E',   10, 'Operational',        2),
('Conamara Outpost',         'Research Station', '9.70N, 273.00E',     6, 'Under Construction', 3),
('Peary Crater Station',     'Research Station', '88.60N, 33.00E',     8, 'Operational',        1),
('Tranquility Depot',        'Depot',            '0.70N, 23.50E',      4, 'Operational',        1),
('Marius Hills Habitat',     'Habitat',          '14.10N, 303.20E',   16, 'Limited',            1),
('Olympus Relay',            'Relay Station',    '18.70N, 226.20E',    3, 'Operational',        2),
('Valles Refinery',          'Refinery',         '13.90S, 59.20W',    14, 'Operational',        2),
('Hellas Basin Camp',        'Habitat',          '42.40S, 70.50E',    12, 'Emergency',          2),
('Ahuna Mons Outpost',       'Research Station', '10.50S, 316.20E',    6, 'Operational',        5),
('Kraken Mare Station',      'Research Station', '68.00N, 310.00E',    8, 'Operational',        4),
('Shangri-La Methane Works', 'Refinery',         '10.00S, 165.00W',   10, 'Limited',            4),
('Pwyll Ice Camp',           'Mining Base',      '25.20S, 271.40E',    6, 'Decommissioned',     3),
('Ishtar Aerostat',          'Research Station', '65.00N, 0.00E, 54 km altitude', 5, 'Operational', 6),
('Chao Meng-Fu Station',     'Research Station', '87.30S, 134.00W',    6, 'Under Construction', 8),
('Uruk Sulcus Depot',        'Depot',            '0.00N, 160.00W',     4, 'Evacuated',          7),
('Daedalus Far-Side Relay',  'Relay Station',    '5.90S, 179.40E',     3, 'Operational',        1);
GO

/* ---------- EMERGENCY_PROTOCOL (20 rows) ---------- */
INSERT INTO EMERGENCY_PROTOCOL (Protocol_Code, Hazard_Cat, Severity_Level, Response_Steps) VALUES
('EP-001','Oxygen System','Critical',
 '1. Sound cabin O2 alarm. 2. Crew dons emergency masks. 3. Switch to backup O2 tanks. 4. Isolate failed generator. 5. Report to Mission Control.'),
('EP-002','Oxygen System','High',
 '1. Confirm CO2 scrubber fault. 2. Install spare LiOH canisters. 3. Reduce crew activity. 4. Monitor CO2 every 15 minutes.'),
('EP-003','Pressure Loss','Critical',
 '1. Sound depressurization alarm. 2. Crew moves to safe-haven module. 3. Close all bulkhead hatches. 4. Locate breach. 5. Apply hull patch kit.'),
('EP-004','Pressure Loss','Medium',
 '1. Confirm slow pressure decay. 2. Run module-by-module leak check. 3. Seal leak with sealant. 4. Repressurize from reserve.'),
('EP-005','Thermal Control','High',
 '1. Confirm heater failure. 2. Switch to backup heating loop. 3. Consolidate crew in warm modules. 4. Protect water lines from freezing.'),
('EP-006','Water Supply','High',
 '1. Confirm reserve below 500 L. 2. Start water rationing. 3. Increase recycling rate. 4. Request emergency resupply.'),
('EP-007','Fire','Critical',
 '1. Sound fire alarm. 2. Cut power and ventilation to affected module. 3. Use CO2 extinguishers. 4. Isolate module. 5. Check crew for smoke inhalation.'),
('EP-008','Medical','High',
 '1. Bring casualty to medical bay. 2. Start telemedicine link. 3. Stabilize using medical kit. 4. Assess need for evacuation.'),
('EP-009','Communication Loss','Medium',
 '1. Switch to backup antenna. 2. Try relay satellite link. 3. Continue on pre-approved timeline. 4. Retry contact every 30 minutes.'),
('EP-010','Radiation','Critical',
 '1. Receive solar particle event warning. 2. All crew to radiation shelter. 3. Suspend EVAs. 4. Stay sheltered until dose rate is normal.'),
('EP-011','Radiation','Medium',
 '1. Confirm elevated background dose. 2. Limit EVA time. 3. Log crew dosimeter readings. 4. Review shielding.'),
('EP-012','Dust Storm','High',
 '1. Recall all rovers and EVA crews. 2. Secure solar arrays. 3. Switch to battery and fuel-cell power. 4. Reduce non-essential loads.'),
('EP-013','Supply Shortage','High',
 '1. Confirm food reserve below 30 days. 2. Start food rationing. 3. Increase hydroponic output. 4. Request priority resupply mission.'),
('EP-014','Supply Shortage','Medium',
 '1. Review stock against delayed resupply date. 2. Reprioritize consumption. 3. Update inventory forecast.'),
('EP-015','Equipment Malfunction','High',
 '1. Confirm main power failure. 2. Switch to backup power. 3. Shed non-essential loads. 4. Diagnose and repair main bus.'),
('EP-016','Equipment Malfunction','Medium',
 '1. Confirm rover breakdown location. 2. Dispatch rescue rover. 3. Check stranded crew consumables. 4. Tow rover to base.'),
('EP-017','Equipment Malfunction','Low',
 '1. Identify faulty sensor. 2. Cross-check with redundant sensor. 3. Replace or recalibrate sensor.'),
('EP-018','Thermal Control','Medium',
 '1. Confirm radiator fault. 2. Reduce heat loads. 3. Reroute coolant loop. 4. Schedule radiator repair EVA.'),
('EP-019','Water Supply','Medium',
 '1. Stop use of contaminated tank. 2. Switch to clean reserve. 3. Sample and test water. 4. Flush and sanitize tank.'),
('EP-020','Pressure Loss','High',
 '1. Confirm airlock seal failure. 2. Lock out the airlock. 3. Use secondary airlock. 4. Replace seal.');
GO

/* ---------- APPLIES_TO ----------
   Core protocols apply to every outpost, radiation to bodies without a thick
   atmosphere, dust storm to Mars, the rest spread across outposts.            */
INSERT INTO APPLIES_TO (Outpost_ID, Protocol_ID, Activation_Status)
SELECT o.Outpost_ID, p.Protocol_ID, 'Standby'
FROM OUTPOST o
CROSS JOIN EMERGENCY_PROTOCOL p
WHERE p.Protocol_Code IN ('EP-001','EP-003','EP-005','EP-006','EP-007','EP-008','EP-015')
   OR (p.Protocol_Code IN ('EP-010','EP-011') AND o.Body_ID IN (1,2,3,5,7,8))
   OR (p.Protocol_Code = 'EP-012' AND o.Body_ID = 2)
   OR (p.Protocol_Code IN ('EP-002','EP-004','EP-009','EP-013','EP-014',
                           'EP-016','EP-017','EP-018','EP-019','EP-020')
       AND (o.Outpost_ID + p.Protocol_ID) % 3 = 0);
GO

-- Current and past activations (consistent with OUTPOST.Op_Status and the logs below)
UPDATE a
SET Activation_Status = s.NewStatus
FROM APPLIES_TO a
JOIN EMERGENCY_PROTOCOL p ON p.Protocol_ID = a.Protocol_ID
JOIN (VALUES (12,'EP-001','Active'),     -- Hellas Basin Camp: low O2 -> Emergency
             ( 9,'EP-006','Active'),     -- Marius Hills Habitat: water low -> Limited
             (15,'EP-003','Resolved'),   -- Shangri-La: pressure drop, fixed
             ( 2,'EP-012','Resolved'),   -- Ares Prime: dust storm passed
             (11,'EP-010','Resolved'),   -- Valles Refinery: solar particle event
             (19,'EP-015','Resolved'))   -- Uruk Sulcus: power failure before evacuation
     AS s(Outpost_ID, Code, NewStatus)
  ON s.Outpost_ID = a.Outpost_ID AND s.Code = p.Protocol_Code;
GO

/* ---------- LIFE_SUPPORT_LOG: 3 readings per outpost, every 8 hours (57 rows) ----------
   Decommissioned outposts have no readings. Alert_Flag is set by the trigger.
   Abnormal readings: Hellas (12) low O2, Marius Hills (9) low water,
   Shangri-La (15) pressure drop, Ganymede Ice Station (4) cold,
   Uruk Sulcus (19) low water after evacuation.                             */
INSERT INTO LIFE_SUPPORT_LOG (Outpost_ID, Log_Timestamp, O2_Level_Pct, Pressure_kPa, Temperature_C, Water_Liters)
SELECT o.Outpost_ID,
       DATEADD(HOUR, r.n * 8, CAST('2026-12-07 06:00:00' AS DATETIME2(0))),
       CASE WHEN o.Outpost_ID = 12 AND r.n = 1 THEN 18.60
            WHEN o.Outpost_ID = 12 AND r.n = 2 THEN 17.80
            ELSE 20.50 + ((o.Outpost_ID * 7 + r.n * 3) % 9) / 10.0 END,
       CASE WHEN o.Outpost_ID = 15 AND r.n = 1 THEN 88.40
            ELSE 100.00 + ((o.Outpost_ID * 5 + r.n * 2) % 25) / 10.0 END,
       CASE WHEN o.Outpost_ID = 4 THEN 14.50 - r.n
            ELSE 20.00 + ((o.Outpost_ID * 3 + r.n) % 6) END,
       CASE WHEN o.Outpost_ID = 9  THEN 480 - r.n * 45
            WHEN o.Outpost_ID = 19 THEN 150 - r.n * 5
            ELSE 800 + o.Outpost_ID * 120 - r.n * 35 END
FROM OUTPOST o
CROSS JOIN (VALUES (0), (1), (2)) AS r(n)
WHERE o.Op_Status <> 'Decommissioned';
GO

/* ---------- HARVESTED_RESOURCE (40 rows) ----------
   k = officer index; Recorded_By takes the k-th officer (wraps around),
   so this works whatever User_IDs Member 1 gives the officers.
   Seed data bypasses sp_RecordHarvest.                                      */
;WITH Officers AS (
    SELECT User_ID,
           ROW_NUMBER() OVER (ORDER BY User_ID) - 1 AS rn,
           COUNT(*) OVER ()                         AS cnt
    FROM OUTPOST_OFFICER
)
INSERT INTO HARVESTED_RESOURCE
    (Outpost_ID, Resource_Type, Quantity, Unit_Measure, Collection_Site, Collection_Dt, Recorded_By)
SELECT v.Outpost_ID, v.Resource_Type, v.Quantity, v.Unit_Measure, v.Collection_Site,
       CAST(v.Collection_Dt AS DATETIME2(0)), ofc.User_ID
FROM (VALUES
 ( 1,'Water Ice',      1250.00,'kg','Shackleton PSR Trench A',   '2026-09-14 08:30',0),
 ( 1,'Regolith',          8.50,'t', 'Shackleton Rim Quarry',     '2026-09-20 10:00',1),
 ( 1,'Oxygen',          420.00,'kg','Regolith Reduction Plant',  '2026-10-02 14:15',2),
 ( 1,'Helium-3',          0.35,'kg','Rim Ejecta Field',          '2026-10-18 09:45',3),
 ( 2,'Water Ice',      2100.00,'kg','Jezero Delta Ice Lens',     '2026-08-11 07:20',0),
 ( 2,'Carbon Dioxide',  950.00,'kg','Atmospheric Intake',        '2026-08-25 12:00',1),
 ( 2,'Oxygen',          310.00,'kg','MOXIE-II Unit',             '2026-09-09 16:40',2),
 ( 2,'Methane',         275.00,'kg','Sabatier Reactor',          '2026-10-05 11:10',3),
 ( 3,'Water Ice',       640.00,'kg','Cerealia Facula Pit',       '2026-07-30 06:00',4),
 ( 3,'Nickel',            2.20,'t', 'Occator Floor Seam 2',      '2026-08-19 13:25',0),
 ( 3,'Iron Ore',          3.80,'t', 'Occator Floor Seam 1',      '2026-09-03 15:50',1),
 ( 3,'Ammonia',         180.00,'L', 'Vinalia Faculae Brine',     '2026-10-12 08:05',2),
 ( 5,'Water Ice',      3400.00,'kg','Korolev Ice Mound Core',    '2026-09-01 09:00',3),
 ( 5,'Water Ice',      2950.00,'kg','Korolev Ice Mound Edge',    '2026-10-15 10:30',4),
 ( 5,'Hydrogen',         85.00,'kg','Electrolysis Unit',         '2026-11-02 17:00',0),
 ( 7,'Water Ice',       980.00,'kg','Peary PSR Shelf',           '2026-08-07 11:45',1),
 ( 7,'Silicon',         650.00,'kg','Highland Anorthosite Pit',  '2026-09-27 14:00',2),
 ( 8,'Regolith',          5.20,'t', 'Mare Tranquillitatis Field','2026-10-21 08:15',3),
 ( 8,'Iron Ore',          1.10,'t', 'Ilmenite Sands',            '2026-11-05 13:30',4),
 ( 9,'Regolith',          4.40,'t', 'Marius Lava Tube Entrance', '2026-08-29 10:10',0),
 ( 9,'Oxygen',          150.00,'kg','Ilmenite Reduction Cell',   '2026-10-09 15:20',1),
 (10,'Carbon Dioxide',  320.00,'kg','Relay Intake Mast',         '2026-09-16 06:45',2),
 (11,'Iron Ore',          6.70,'t', 'Coprates Chasma Wall',      '2026-08-03 09:30',3),
 (11,'Methane',         540.00,'kg','Refinery Sabatier Line 2',  '2026-09-22 18:00',4),
 (11,'Water Ice',      1500.00,'kg','Valles Slope Lineae',       '2026-11-11 07:40',0),
 (12,'Water Ice',       870.00,'kg','Hellas Glacier Apron',      '2026-09-05 12:20',1),
 (12,'Carbon Dioxide',  610.00,'kg','Atmospheric Intake',        '2026-10-28 14:50',2),
 (13,'Water Ice',       420.00,'kg','Ahuna Mons Flank',          '2026-10-01 05:30',3),
 (13,'Ammonia',          95.00,'L', 'Ahuna Summit Brine',        '2026-11-14 16:15',4),
 (14,'Methane',        2300.00,'L', 'Kraken Mare Shoreline',     '2026-08-14 11:00',0),
 (14,'Ethane',         1600.00,'L', 'Kraken Mare Shoreline',     '2026-09-12 11:30',1),
 (14,'Nitrogen',        780.00,'kg','Atmospheric Intake',        '2026-10-24 09:00',2),
 (15,'Methane',        4100.00,'L', 'Shangri-La Dune Basin',     '2026-09-30 13:00',3),
 (15,'Ethane',         1200.00,'L', 'Shangri-La Dune Basin',     '2026-11-08 13:40',4),
 (16,'Water Ice',      2600.00,'kg','Pwyll Ejecta Blanket',      '2026-05-18 10:00',0),
 (17,'Carbon Dioxide', 1400.00,'kg','Aerostat Intake 54 km',     '2026-10-06 19:00',1),
 (17,'Nitrogen',        210.00,'kg','Aerostat Intake 54 km',     '2026-11-17 19:30',2),
 (20,'Regolith',          2.90,'t', 'Daedalus Crater Rim',       '2026-11-20 08:00',3),
 ( 2,'Iron Ore',          4.10,'t', 'Jezero Crater Rim',         '2026-11-25 10:45',4),
 ( 1,'Water Ice',      1380.00,'kg','Shackleton PSR Trench B',   '2026-12-03 08:50',0)
) AS v(Outpost_ID, Resource_Type, Quantity, Unit_Measure, Collection_Site, Collection_Dt, k)
JOIN Officers ofc ON ofc.rn = v.k % ofc.cnt;
GO


/* =====================================================================
   PART 3.4  MEMBER 3
   ===================================================================== */

/* =====================================================================
   MEMBER 3 - SAMPLE DATA  (run after foreign keys, on an empty set of tables)
   ASSUMES the other members' sample data already contains:
     >= 20 spacecraft (IDs 1-20), >= 20 launchpads (IDs 1-20),
     >= 8 celestial bodies (IDs 1-8), >= 4 planners (User_ID 1-4),
     >= 6 outposts (IDs 1-6), >= 20 astronauts (IDs 1-20)
   Adjust the ID numbers below if the team agrees on different ranges.
   ===================================================================== */

/* ---------- CARGO_ITEM (20 rows) ---------- */
INSERT INTO CARGO_ITEM (Item_Name, Category, Unit_Mass_Kg, Storage_Req) VALUES
('Oxygen Canister',            'Life Support', 12.50, 'Pressurized'),
('Water Purification Unit',    'Life Support', 45.00, 'Ambient'),
('Freeze-Dried Food Pack',     'Food',          8.00, 'Ambient'),
('Solar Panel Array',          'Power',        60.00, 'Ambient'),
('Lithium Battery Pack',       'Power',        25.00, 'Hazardous'),
('Medical Kit',                'Medical',       6.50, 'Refrigerated'),
('Spacesuit Spare Parts',      'Equipment',    18.00, 'Ambient'),
('Drilling Rig',               'Equipment',   150.00, 'Ambient'),
('3D Printer',                 'Equipment',    70.00, 'Ambient'),
('Communication Antenna',      'Electronics',  22.00, 'Ambient'),
('Rover Wheel Assembly',       'Vehicle',      35.00, 'Ambient'),
('Radiation Shield Panel',     'Habitat',      80.00, 'Ambient'),
('Hydroponic Tray',            'Food',         14.00, 'Ambient'),
('Fuel Cell',                  'Power',        95.00, 'Hazardous'),
('Thermal Insulation Roll',    'Habitat',      30.00, 'Ambient'),
('Tool Kit',                   'Equipment',     9.00, 'Ambient'),
('Seed Cartridge',             'Food',          2.50, 'Refrigerated'),
('Scientific Sensor Pack',     'Electronics',  11.00, 'Ambient'),
('Habitat Module Panel',       'Habitat',     120.00, 'Pressurized'),
('Emergency Beacon',           'Electronics',   4.00, 'Ambient');
GO

/* ---------- MISSION (20 rows) ----------
   Columns: Code, Name, Class, Objective, Launch, Return, Actual, Status, Window,
            Spacecraft, Pad, Body, Planner, Outpost (NULL = orbital/flyby)      */
INSERT INTO MISSION (Mission_Code, Mission_Name, Classification, Objective, Planned_Launch, Planned_Return, Actual_Launch, Mission_Status, Launch_Window, Spacecraft_ID, Pad_ID, Body_ID, Planner_ID, Outpost_ID) VALUES
('MSN-001','Lunar Resupply Alpha','Resupply','Deliver food and oxygen to Lunar outpost','2026-03-10','2026-03-25','2026-03-10','Completed','06:00-09:00 UTC',1,1,1,1,1),
('MSN-002','Mars Pathfinder Crew','Crewed Transport','Transport first crew rotation to Mars base','2026-05-02','2026-11-20','2026-05-03','Completed','12:00-15:00 UTC',2,2,2,2,2),
('MSN-003','Europa Flyby','Flyby','Survey Europa surface from orbit','2026-06-15','2026-12-30','2026-06-15','Completed','03:00-06:00 UTC',3,3,3,3,NULL),
('MSN-004','Lunar Habitat Build','Exploration','Install habitat modules on the Moon','2026-08-01','2027-01-20','2026-08-02','In Progress','09:00-12:00 UTC',4,4,1,4,1),
('MSN-005','Mars Resupply Beta','Resupply','Deliver power equipment to Mars base','2026-09-12','2027-03-01','2026-09-12','In Progress','18:00-21:00 UTC',5,5,2,1,2),
('MSN-006','Titan Orbital Survey','Orbital','Map Titan atmosphere composition','2026-10-05','2027-05-15','2026-10-06','In Progress','00:00-03:00 UTC',6,6,4,2,NULL),
('MSN-007','Ceres Mining Probe','Research','Evaluate mineral resources on Ceres','2027-01-15','2027-09-10',NULL,'Scheduled','06:00-09:00 UTC',7,7,5,3,3),
('MSN-008','Lunar Resupply Gamma','Resupply','Deliver medical and food supplies','2027-01-25','2027-02-15',NULL,'Scheduled','09:00-12:00 UTC',8,8,1,4,1),
('MSN-009','Venus Cloud Study','Orbital','Collect atmospheric data above Venus','2027-02-10','2027-08-20',NULL,'Scheduled','12:00-15:00 UTC',9,9,6,1,NULL),
('MSN-010','Mars Habitat Expansion','Exploration','Add habitat panels to Mars base','2027-03-05','2027-09-30',NULL,'Scheduled','03:00-06:00 UTC',10,10,2,2,2),
('MSN-011','Ganymede Ice Survey','Research','Locate subsurface ice deposits','2027-03-20','2028-01-10',NULL,'Planned','15:00-18:00 UTC',11,11,7,3,4),
('MSN-012','Lunar Crew Rotation','Crewed Transport','Rotate crew at Lunar outpost','2027-04-01','2027-04-20',NULL,'Planned','06:00-09:00 UTC',12,12,1,4,1),
('MSN-013','Mars Water Extraction','Research','Test water extraction near polar cap','2027-04-18','2027-12-05',NULL,'Planned','21:00-00:00 UTC',13,13,2,1,5),
('MSN-014','Mercury Flyby','Flyby','Photograph Mercury surface','2027-05-10','2027-09-01',NULL,'Planned','00:00-03:00 UTC',14,14,8,2,NULL),
('MSN-015','Ceres Resupply','Resupply','Deliver drilling equipment to Ceres outpost','2027-06-01','2027-12-20',NULL,'Planned','09:00-12:00 UTC',15,15,5,3,3),
('MSN-016','Europa Lander','Exploration','Land probe and deploy sensors','2027-06-20','2028-02-14',NULL,'Planned','12:00-15:00 UTC',16,16,3,4,6),
('MSN-017','Lunar Solar Farm','Exploration','Deploy solar array at the Moon pole','2027-07-08','2027-08-30',NULL,'Planned','03:00-06:00 UTC',17,17,1,1,1),
('MSN-018','Titan Lander','Exploration','Deploy methane sampling lander','2027-08-15','2028-04-01',NULL,'Planned','18:00-21:00 UTC',18,18,4,2,NULL),
('MSN-019','Mars Emergency Supply','Resupply','Emergency oxygen delivery to Mars base','2026-07-20','2026-12-01','2026-07-21','Cancelled','06:00-09:00 UTC',19,19,2,3,2),
('MSN-020','Deep Space Relay','Orbital','Place communication relay beyond Mars','2027-09-01','2028-03-15',NULL,'Planned','15:00-18:00 UTC',20,20,2,4,NULL);
GO

/* ---------- SUPPLY_MANIFEST: one per mission (20 rows) ---------- */
INSERT INTO SUPPLY_MANIFEST (Manifest_Code, Issue_Date, Shipment_Status, Mission_ID)
SELECT 'MF-' + RIGHT('000' + CAST(Mission_ID AS VARCHAR(3)), 3),
       DATEADD(DAY, -14, Planned_Launch),
       CASE Mission_Status WHEN 'Completed'   THEN 'Delivered'
                           WHEN 'In Progress' THEN 'In Transit'
                           ELSE 'Pending' END,
       Mission_ID
FROM MISSION;
GO

/* ---------- MANIFEST_CONTAINS: 3 items per manifest (60 rows) ----------
   The trigger fills SUPPLY_MANIFEST.Total_Mass_Kg automatically.          */
INSERT INTO MANIFEST_CONTAINS (Manifest_ID, Cargo_ID, Required_Qty, Received_Qty)
SELECT sm.Manifest_ID,
       ((sm.Manifest_ID - 1 + s.Shift) % 20) + 1,
       5 + (sm.Manifest_ID * 3) % 20,
       CASE WHEN sm.Shipment_Status = 'Delivered' THEN 5 + (sm.Manifest_ID * 3) % 20 ELSE 0 END
FROM SUPPLY_MANIFEST sm
CROSS JOIN (VALUES (0), (6), (12)) AS s(Shift);
GO

/* ---------- ASSIGNED_TO: 3 crew per mission (60 rows) ----------
   Seed data bypasses sp_AssignAstronaut, so overlaps are not checked here. */
INSERT INTO ASSIGNED_TO (Astronaut_ID, Mission_ID, Mission_Role, Assignment_Date)
SELECT ((m.Mission_ID - 1 + r.Shift) % 20) + 1,
       m.Mission_ID,
       r.RoleName,
       DATEADD(DAY, -30, m.Planned_Launch)
FROM MISSION m
CROSS JOIN (VALUES (0, 'Mission Commander'), (7, 'Pilot'), (13, 'Engineer')) AS r(Shift, RoleName);
GO


/* =====================================================================
   PART 4 - ROW COUNTS (everything should be > 0)
   ===================================================================== */

SELECT 'SYSTEM_USER' AS TableName, COUNT(*) AS Total_Rows FROM [SYSTEM_USER]
UNION ALL SELECT 'ADMIN',                  COUNT(*) FROM ADMIN
UNION ALL SELECT 'PLANNER',                COUNT(*) FROM PLANNER
UNION ALL SELECT 'OUTPOST_OFFICER',        COUNT(*) FROM OUTPOST_OFFICER
UNION ALL SELECT 'SPECIALIZATION',         COUNT(*) FROM SPECIALIZATION
UNION ALL SELECT 'CELESTIAL_BODY',         COUNT(*) FROM CELESTIAL_BODY
UNION ALL SELECT 'ASTRONAUT',              COUNT(*) FROM ASTRONAUT
UNION ALL SELECT 'ASTRONAUT_QUALIFICATION',COUNT(*) FROM ASTRONAUT_QUALIFICATION
UNION ALL SELECT 'SPACECRAFT',             COUNT(*) FROM SPACECRAFT
UNION ALL SELECT 'LAUNCHPAD',              COUNT(*) FROM LAUNCHPAD
UNION ALL SELECT 'MISSION',                COUNT(*) FROM MISSION
UNION ALL SELECT 'ASSIGNED_TO',            COUNT(*) FROM ASSIGNED_TO
UNION ALL SELECT 'SUPPLY_MANIFEST',        COUNT(*) FROM SUPPLY_MANIFEST
UNION ALL SELECT 'CARGO_ITEM',             COUNT(*) FROM CARGO_ITEM
UNION ALL SELECT 'MANIFEST_CONTAINS',      COUNT(*) FROM MANIFEST_CONTAINS
UNION ALL SELECT 'OUTPOST',                COUNT(*) FROM OUTPOST
UNION ALL SELECT 'HARVESTED_RESOURCE',     COUNT(*) FROM HARVESTED_RESOURCE
UNION ALL SELECT 'LIFE_SUPPORT_LOG',       COUNT(*) FROM LIFE_SUPPORT_LOG
UNION ALL SELECT 'EMERGENCY_PROTOCOL',     COUNT(*) FROM EMERGENCY_PROTOCOL
UNION ALL SELECT 'APPLIES_TO',             COUNT(*) FROM APPLIES_TO;
GO
