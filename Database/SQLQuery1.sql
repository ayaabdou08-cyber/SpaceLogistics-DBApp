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
   hana: SECURITY, ADMIN AND APP SHELL
   Tables: [SYSTEM_USER], ADMIN, PLANNER, OUTPOST_OFFICER,
           SPECIALIZATION, CELESTIAL_BODY
   ===================================================================== */
CREATE TABLE [SYSTEM_USER] (
    User_ID        INT IDENTITY(1,1) NOT NULL,
    Full_Name      NVARCHAR(100) NOT NULL,
    Email          VARCHAR(120) NOT NULL,
    Password_Hash  VARCHAR(256) NOT NULL,
    Role_Type      VARCHAR(20) NOT NULL,
    Account_Status VARCHAR(20) NOT NULL DEFAULT 'Active',
    CONSTRAINT PK_SYSTEM_USER PRIMARY KEY (User_ID),
    CONSTRAINT UQ_SYSTEM_USER_Email UNIQUE (Email),
    CONSTRAINT CK_SYSTEM_USER_Role CHECK (Role_Type IN ('ADMIN', 'PLANNER', 'OUTPOST_OFFICER')),
    CONSTRAINT CK_SYSTEM_USER_Status CHECK (Account_Status IN ('Active', 'Inactive'))
);

CREATE TABLE ADMIN (
    User_ID         INT NOT NULL,
    Admin_Clearance VARCHAR(50) NOT NULL,
    CONSTRAINT PK_ADMIN PRIMARY KEY (User_ID),
    CONSTRAINT FK_ADMIN_User FOREIGN KEY (User_ID)
        REFERENCES [SYSTEM_USER](User_ID) ON DELETE CASCADE
);

CREATE TABLE PLANNER (
    User_ID           INT NOT NULL,
    Planning_Division VARCHAR(80) NOT NULL,
    CONSTRAINT PK_PLANNER PRIMARY KEY (User_ID),
    CONSTRAINT FK_PLANNER_User FOREIGN KEY (User_ID)
        REFERENCES [SYSTEM_USER](User_ID) ON DELETE CASCADE
);

CREATE TABLE OUTPOST_OFFICER (
    User_ID        INT NOT NULL,
    Assigned_Shift VARCHAR(50) NOT NULL,
    CONSTRAINT PK_OUTPOST_OFFICER PRIMARY KEY (User_ID),
    CONSTRAINT FK_OUTPOST_OFFICER_User FOREIGN KEY (User_ID)
        REFERENCES [SYSTEM_USER](User_ID) ON DELETE CASCADE
);

CREATE TABLE SPECIALIZATION (
    Spec_ID       INT IDENTITY(1,1) NOT NULL,
    Spec_Title    VARCHAR(80) NOT NULL,
    Description   NVARCHAR(255) NULL,
    Required_Cert VARCHAR(100) NULL,
    CONSTRAINT PK_SPECIALIZATION PRIMARY KEY (Spec_ID),
    CONSTRAINT UQ_SPECIALIZATION_Title UNIQUE (Spec_Title)
);

CREATE TABLE CELESTIAL_BODY (
    Body_ID         INT IDENTITY(1,1) NOT NULL,
    Body_Name       VARCHAR(80) NOT NULL,
    Body_Type       VARCHAR(40) NOT NULL,
    Orbital_Dist_AU DECIMAL(10,4) NULL,
    Surface_Gravity DECIMAL(6,3) NULL,
    Atmosphere      VARCHAR(150) NULL,
    CONSTRAINT PK_CELESTIAL_BODY PRIMARY KEY (Body_ID),
    CONSTRAINT UQ_CELESTIAL_BODY_Name UNIQUE (Body_Name),
    CONSTRAINT CK_CELESTIAL_BODY_Type CHECK (Body_Type IN ('Planet', 'Moon', 'Dwarf Planet', 'Asteroid'))
);
GO

/* --- Member 1 Triggers: Disjoint & Consistent Role Enforcement --- */
CREATE TRIGGER trg_Disjoint_Admin
ON ADMIN
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN [SYSTEM_USER] u ON i.User_ID = u.User_ID
        WHERE u.Role_Type <> 'ADMIN'
    )
    OR EXISTS (
        SELECT 1 FROM inserted i
        WHERE EXISTS (SELECT 1 FROM PLANNER p WHERE p.User_ID = i.User_ID)
           OR EXISTS (SELECT 1 FROM OUTPOST_OFFICER o WHERE o.User_ID = i.User_ID)
    )
    BEGIN
        RAISERROR('Role mismatch or disjoint violation for ADMIN.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

CREATE TRIGGER trg_Disjoint_Planner
ON PLANNER
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN [SYSTEM_USER] u ON i.User_ID = u.User_ID
        WHERE u.Role_Type <> 'PLANNER'
    )
    OR EXISTS (
        SELECT 1 FROM inserted i
        WHERE EXISTS (SELECT 1 FROM ADMIN a WHERE a.User_ID = i.User_ID)
           OR EXISTS (SELECT 1 FROM OUTPOST_OFFICER o WHERE o.User_ID = i.User_ID)
    )
    BEGIN
        RAISERROR('Role mismatch or disjoint violation for PLANNER.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

CREATE TRIGGER trg_Disjoint_Officer
ON OUTPOST_OFFICER
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN [SYSTEM_USER] u ON i.User_ID = u.User_ID
        WHERE u.Role_Type <> 'OUTPOST_OFFICER'
    )
    OR EXISTS (
        SELECT 1 FROM inserted i
        WHERE EXISTS (SELECT 1 FROM ADMIN a WHERE a.User_ID = i.User_ID)
           OR EXISTS (SELECT 1 FROM PLANNER p WHERE p.User_ID = i.User_ID)
    )
    BEGIN
        RAISERROR('Role mismatch or disjoint violation for OUTPOST_OFFICER.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

/* Prevent changing Role_Type in [SYSTEM_USER] if subtype row already exists */
CREATE TRIGGER trg_SystemUser_RoleUpdateGuard
ON [SYSTEM_USER]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(Role_Type)
    BEGIN
        IF EXISTS (
            SELECT 1 FROM inserted i
            WHERE (i.Role_Type <> 'ADMIN' AND EXISTS (SELECT 1 FROM ADMIN a WHERE a.User_ID = i.User_ID))
               OR (i.Role_Type <> 'PLANNER' AND EXISTS (SELECT 1 FROM PLANNER p WHERE p.User_ID = i.User_ID))
               OR (i.Role_Type <> 'OUTPOST_OFFICER' AND EXISTS (SELECT 1 FROM OUTPOST_OFFICER o WHERE o.User_ID = i.User_ID))
        )
        BEGIN
            RAISERROR('Cannot change Role_Type while user exists in a different subtype table.', 16, 1);
            ROLLBACK TRANSACTION;
        END
    END
END;
GO

/* --- Member 1 Views --- */
CREATE VIEW vw_UserDirectory AS
SELECT
    u.User_ID, u.Full_Name, u.Email, u.Role_Type, u.Account_Status,
    a.Admin_Clearance, p.Planning_Division, o.Assigned_Shift
FROM [SYSTEM_USER] u
LEFT OUTER JOIN ADMIN a ON u.User_ID = a.User_ID
LEFT OUTER JOIN PLANNER p ON u.User_ID = p.User_ID
LEFT OUTER JOIN OUTPOST_OFFICER o ON u.User_ID = o.User_ID;
GO

CREATE VIEW vw_UsersPerRole AS
SELECT Role_Type, COUNT(*) AS Total_Users
FROM [SYSTEM_USER]
GROUP BY Role_Type;
GO

/* --- Member 1 Sample Data (20 Users, 20 Specializations, 8 Celestial Bodies) --- */
INSERT INTO [SYSTEM_USER] (Full_Name, Email, Password_Hash, Role_Type, Account_Status) VALUES
(N'Aya Maher Mohsen',    'aya.planner@space.org',     '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'PLANNER', 'Active'),
(N'Omar Khaled Nassar',  'omar.planner@space.org',    '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'PLANNER', 'Active'),
(N'Nourhan Tarek Adel',  'nourhan.planner@space.org', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'PLANNER', 'Active'),
(N'Youssef Sherif Hany', 'youssef.planner@space.org', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'PLANNER', 'Active'),
(N'Hana Ismail Farouk',  'hana.admin@space.org',      '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'ADMIN',   'Active'),
(N'Salma Ahmed Asil',    'salma.admin@space.org',     '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'ADMIN',   'Active'),
(N'Karim Mostafa Zaki',  'karim.admin@space.org',     '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'ADMIN',   'Active'),
(N'Mariam Walid Sami',   'mariam.admin@space.org',    '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'ADMIN',   'Active'),
(N'Tarek Mahmoud Fathy', 'tarek.admin@space.org',     '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'ADMIN',   'Active'),
(N'Larin Mohamed Samy',  'larin.officer@space.org',   '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'OUTPOST_OFFICER', 'Active'),
(N'Ziad Amr El-Masry',   'ziad.officer@space.org',    '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'OUTPOST_OFFICER', 'Active'),
(N'Malak Hossam Fouad',  'malak.officer@space.org',   '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'OUTPOST_OFFICER', 'Active'),
(N'Seif Eldin Ashraf',   'seif.officer@space.org',    '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'OUTPOST_OFFICER', 'Active'),
(N'Farida Hesham Salem', 'farida.officer@space.org',  '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'OUTPOST_OFFICER', 'Active'),
(N'Ali Essam Mansour',   'ali.officer@space.org',     '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'OUTPOST_OFFICER', 'Active'),
(N'Jana Wael Ibrahim',   'jana.officer@space.org',    '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'OUTPOST_OFFICER', 'Active'),
(N'Ramy Magdy Tawfik',   'ramy.officer@space.org',    '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'OUTPOST_OFFICER', 'Active'),
(N'Dina Sameh Lotfy',    'dina.planner@space.org',    '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'PLANNER', 'Active'),
(N'Mostafa Adel Kamel',  'mostafa.planner@space.org', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'PLANNER', 'Active'),
(N'Hagar Nabil Sobhy',   'hagar.planner@space.org',   '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'PLANNER', 'Active');

INSERT INTO PLANNER (User_ID, Planning_Division) VALUES
(1,  'Deep Space Logistics'),
(2,  'Orbital Trajectory Div'),
(3,  'Lunar & Mars Operations'),
(4,  'Outer Planets Space Exploration'),
(18, 'Cargo & Manifest Div'),
(19, 'Emergency Response Div'),
(20, 'Crew Scheduling Div');

INSERT INTO ADMIN (User_ID, Admin_Clearance) VALUES
(5, 'Level-5 Omega'),
(6, 'Level-4 Fleet Command'),
(7, 'Level-3 Security Ops'),
(8, 'Level-3 Audit & Access'),
(9, 'Level-2 System Support');

INSERT INTO OUTPOST_OFFICER (User_ID, Assigned_Shift) VALUES
(10, 'Alpha Shift (00:00-08:00)'),
(11, 'Beta Shift (08:00-16:00)'),
(12, 'Gamma Shift (16:00-00:00)'),
(13, 'Alpha Shift (00:00-08:00)'),
(14, 'Beta Shift (08:00-16:00)'),
(15, 'Gamma Shift (16:00-00:00)'),
(16, 'Alpha Shift (00:00-08:00)'),
(17, 'Beta Shift (08:00-16:00)');

UPDATE [SYSTEM_USER]
SET Account_Status = 'Inactive'
WHERE User_ID IN (9, 17);

INSERT INTO SPECIALIZATION (Spec_Title, Description, Required_Cert) VALUES
('Mission Commander',           N'Overall mission authority, crew leadership, and emergency command', 'CMD-Level-1'),
('Spacecraft Pilot',            N'Ascent, orbital rendezvous, docking, and planetary landing control', 'PLT-Orbital-A'),
('Flight Engineer',             N'Propulsion, avionics, life-support, and hull maintenance', 'ENG-Sys-2'),
('Medical Officer',             N'Crew health, zero-G surgery, and radiation exposure treatment', 'MED-Space-1'),
('Astrobiologist',              N'Extraterrestrial biosignature detection and organic lab analysis', 'SCI-Bio-3'),
('Planetary Geologist',         N'Core drilling, mineral assay, and subsurface ice mapping', 'SCI-Geo-2'),
('Robotics Specialist',         N'Autonomous rover deployment, drone maintenance, and teleoperation', 'ROB-Ops-2'),
('Communications Officer',      N'Deep-space relay arrays, telemetry, and optical comms', 'COM-Net-1'),
('Nuclear Systems Tech',        N'Fission surface power and RTG thermal management', 'PWR-Nuc-3'),
('Payload Specialist',          N'Cargo manifest verification, hazardous storage, and deployment', 'LOG-Pay-1'),
('EVA Operations Lead',         N'Extravehicular spacewalk planning and spacesuit diagnostics', 'EVA-Lead-2'),
('Life Support Specialist',     N'Closed-loop oxygen, water recovery, and hydroponic systems', 'LSS-Env-2'),
('Navigation Officer',          N'Interplanetary trajectory calculation and deep-space astrometry', 'NAV-Ast-2'),
('Chemical Engineer',           N'In-situ propellant production and atmospheric processing', 'ENG-Chm-2'),
('Atmospheric Scientist',       N'Planetary weather forecasting, dust storm and aerostat tracking', 'SCI-Atm-2'),
('Structural Engineer',         N'Outpost habitat assembly, radiation shielding, and airlock repair', 'ENG-Str-2'),
('Cybersecurity Analyst',       N'Flight computer hardening and encrypted telemetry defense', 'SEC-Flt-2'),
('Hydroponics Botanist',        N'Closed-ecology crop cultivation and nutrient cycling', 'SCI-Bot-1'),
('Propulsion Specialist',       N'Ion, nuclear-thermal, and chemical thruster diagnostics', 'ENG-Prp-3'),
('Mission Historian & Archivist', N'Scientific data curation, sample cataloging, and logging', 'DAT-Arc-1');

INSERT INTO CELESTIAL_BODY (Body_Name, Body_Type, Orbital_Dist_AU, Surface_Gravity, Atmosphere) VALUES
('Moon',     'Moon',         1.0000, 1.620, 'None (Vacuum)'),
('Mars',     'Planet',       1.5240, 3.721, 'Thin CO2 (95%), N2, Ar'),
('Europa',   'Moon',         5.2040, 1.315, 'Tenuous O2 exosphere'),
('Titan',    'Moon',         9.5820, 1.352, 'Dense N2 (95%), CH4'),
('Ceres',    'Dwarf Planet', 2.7680, 0.284, 'Transient water vapor'),
('Venus',    'Planet',       0.7230, 8.870, 'Dense CO2, Sulfuric Acid clouds'),
('Ganymede', 'Moon',         5.2040, 1.428, 'Thin O2 exosphere'),
('Mercury',  'Planet',       0.3870, 3.700, 'Exosphere (Trace O2, Na, H2)');
GO

/* =====================================================================
   MEMBER 2: CREW AND FLEET
   Tables: ASTRONAUT, ASTRONAUT_QUALIFICATION, SPACECRAFT, LAUNCHPAD
   ===================================================================== */
CREATE TABLE ASTRONAUT (
    Astronaut_ID        INT IDENTITY(1,1) NOT NULL,
    Fname               NVARCHAR(50) NOT NULL,
    Minit               CHAR(1) NULL,
    Lname               NVARCHAR(50) NOT NULL,
    DOB                 DATE NOT NULL,
    Nationality         VARCHAR(50) NOT NULL,
    Years_Experience    INT NOT NULL DEFAULT 0,
    Availability_Status VARCHAR(20) NOT NULL DEFAULT 'Available',
    Spec_ID             INT NOT NULL,
    CONSTRAINT PK_ASTRONAUT PRIMARY KEY (Astronaut_ID),
    CONSTRAINT FK_ASTRONAUT_Spec FOREIGN KEY (Spec_ID)
        REFERENCES SPECIALIZATION(Spec_ID),
    CONSTRAINT CK_ASTRONAUT_Exp CHECK (Years_Experience >= 0),
    CONSTRAINT CK_ASTRONAUT_Status CHECK (Availability_Status IN ('Available', 'Training', 'On Leave', 'Retired'))
);

CREATE TABLE ASTRONAUT_QUALIFICATION (
    Astronaut_ID  INT NOT NULL,
    Qualification VARCHAR(80) NOT NULL,
    CONSTRAINT PK_ASTRONAUT_QUALIFICATION PRIMARY KEY (Astronaut_ID, Qualification),
    CONSTRAINT FK_ASTQUAL_Astronaut FOREIGN KEY (Astronaut_ID)
        REFERENCES ASTRONAUT(Astronaut_ID) ON DELETE CASCADE
);

CREATE TABLE SPACECRAFT (
    Spacecraft_ID   INT IDENTITY(1,1) NOT NULL,
    Spacecraft_Name NVARCHAR(100) NOT NULL,
    Model_Type      VARCHAR(40) NOT NULL,
    Crew_Capacity   INT NOT NULL,
    Cargo_Cap_Kg    DECIMAL(12,2) NOT NULL,
    Op_Status       VARCHAR(20) NOT NULL DEFAULT 'Active',
    CONSTRAINT PK_SPACECRAFT PRIMARY KEY (Spacecraft_ID),
    CONSTRAINT UQ_SPACECRAFT_Name UNIQUE (Spacecraft_Name),
    CONSTRAINT CK_SPACECRAFT_Crew CHECK (Crew_Capacity >= 0),
    CONSTRAINT CK_SPACECRAFT_Cargo CHECK (Cargo_Cap_Kg >= 0),
    CONSTRAINT CK_SPACECRAFT_Status CHECK (Op_Status IN ('Active', 'Maintenance', 'Retired'))
);

CREATE TABLE LAUNCHPAD (
    Pad_ID          INT IDENTITY(1,1) NOT NULL,
    Pad_Name        NVARCHAR(100) NOT NULL,
    Spaceport_Loc   NVARCHAR(100) NOT NULL,
    Max_Payload_Cls VARCHAR(15) NOT NULL,
    Avail_Status    VARCHAR(20) NOT NULL DEFAULT 'Available',
    CONSTRAINT PK_LAUNCHPAD PRIMARY KEY (Pad_ID),
    CONSTRAINT UQ_LAUNCHPAD_Name UNIQUE (Pad_Name),
    CONSTRAINT CK_LAUNCHPAD_Payload CHECK (Max_Payload_Cls IN ('Light', 'Medium', 'Heavy', 'Super Heavy')),
    CONSTRAINT CK_LAUNCHPAD_Status CHECK (Avail_Status IN ('Available', 'Under Maintenance', 'Decommissioned'))
);
GO

/* --- Member 2 Views --- */
CREATE VIEW vw_AstronautDetails AS
SELECT
    a.Astronaut_ID, a.Fname, a.Minit, a.Lname, a.DOB,
    a.Nationality, a.Years_Experience, a.Availability_Status,
    s.Spec_ID, s.Spec_Title, aq.Qualification
FROM ASTRONAUT a
JOIN SPECIALIZATION s ON a.Spec_ID = s.Spec_ID
LEFT OUTER JOIN ASTRONAUT_QUALIFICATION aq ON a.Astronaut_ID = aq.Astronaut_ID;
GO

CREATE VIEW vw_AstronautRosterBySpec AS
SELECT
    s.Spec_ID,
    s.Spec_Title,
    COUNT(a.Astronaut_ID) AS Astronaut_Count,
    AVG(a.Years_Experience) AS Avg_Experience,
    MAX(a.Years_Experience) AS Max_Experience
FROM SPECIALIZATION s
LEFT OUTER JOIN ASTRONAUT a ON s.Spec_ID = a.Spec_ID
GROUP BY s.Spec_ID, s.Spec_Title;
GO

CREATE VIEW vw_FleetStatusSummary AS
SELECT 'Spacecraft' AS Asset_Type, Op_Status AS Status_Value, COUNT(*) AS Total_Count
FROM SPACECRAFT
GROUP BY Op_Status
UNION
SELECT 'Launchpad' AS Asset_Type, Avail_Status AS Status_Value, COUNT(*) AS Total_Count
FROM LAUNCHPAD
GROUP BY Avail_Status;
GO

/* --- Member 2 Sample Data (20 Astronauts, Qualifications, 10 Spacecraft, 10 Launchpads) --- */
INSERT INTO ASTRONAUT (Fname, Minit, Lname, DOB, Nationality, Years_Experience, Availability_Status, Spec_ID) VALUES
(N'Amira',   'S',  N'Hassan',     '1984-03-12', 'Egyptian',    14, 'Available', 1),
(N'James',   'R',  N'Whitfield',  '1982-07-21', 'American',    16, 'Available', 2),
(N'Elena',   'M',  N'Petrova',    '1985-05-30', 'Russian',     11, 'Available', 3),
(N'Yuki',    'T',  N'Tanaka',     '1987-11-02', 'Japanese',    13, 'Available', 4),
(N'Carlos',  'A',  N'Mendoza',    '1990-01-17', 'Mexican',      8, 'Available', 5),
(N'Priya',   'K',  N'Nair',       '1991-09-08', 'Indian',       7, 'Available', 6),
(N'Lars',    'E',  N'Johansson',  '1988-02-25', 'Swedish',     10, 'Available', 7),
(N'Fatima',  'Z',  N'Al-Mansoori','1992-06-14', 'Emirati',      5, 'Available', 8),
(N'Wei',     NULL, N'Zhang',      '1986-12-03', 'Chinese',     12, 'Available', 9),
(N'Olivia',  'J',  N'Bennett',    '1993-04-19', 'British',      4, 'Available', 10),
(N'Mateo',   'L',  N'Rossi',      '1989-08-27', 'Italian',      9, 'Available', 11),
(N'Sofia',   'N',  N'Dubois',     '1994-10-05', 'French',       3, 'Available', 12),
(N'Omar',    'K',  N'Farouk',     '1983-01-09', 'Egyptian',    15, 'Available', 13),
(N'Hannah',  'P',  N'Schneider',  '1995-03-22', 'German',       2, 'On Leave',  14),
(N'Daniel',  'O',  N'Okafor',     '1990-11-30', 'Nigerian',     8, 'Available', 15),
(N'Mei',     'L',  N'Chen',       '1996-07-11', 'Singaporean',  1, 'Training',  16),
(N'Lucas',   'G',  N'Silva',      '1992-02-14', 'Brazilian',    6, 'Available', 17),
(N'Ingrid',  'A',  N'Larsen',     '1997-05-06', 'Norwegian',    0, 'Training',  18),
(N'Noah',    'B',  N'Fischer',    '1988-09-18', 'Canadian',    10, 'Available', 19),
(N'Layla',   'M',  N'Haddad',     '1991-12-24', 'Jordanian',    7, 'Available', 20);

INSERT INTO ASTRONAUT_QUALIFICATION (Astronaut_ID, Qualification) VALUES
(1, 'Crisis Leadership'),
(1, 'Command Certification Level 1'),
(2, 'Planetary Landing Certified'),
(2, 'Orbital Piloting A'),
(3, 'Avionics Maintenance'),
(3, 'Propulsion Systems Level 2'),
(4, 'Radiation Medicine'),
(4, 'Zero-G Surgery'),
(5, 'Biosignature Detection'),
(6, 'Mineral Assay');

INSERT INTO SPACECRAFT (Spacecraft_Name, Model_Type, Crew_Capacity, Cargo_Cap_Kg, Op_Status) VALUES
(N'Ares Pathfinder',     'Deep Space Cruiser', 12, 25000.00, 'Active'),
(N'Artemis Hauler I',    'Cargo Freighter',     4, 15000.00, 'Active'),
(N'Europa Clipper-X',    'Orbiter',             6,  4000.00, 'Maintenance'),
(N'Lunar Builder',       'Lander',              8, 30000.00, 'Active'),
(N'Mars Freighter Beta', 'Cargo Freighter',     4, 40000.00, 'Active'),
(N'Titan Surveyor',      'Orbiter',             6,  5000.00, 'Active'),
(N'Ceres Prospector',    'Lander',              6, 12000.00, 'Active'),
(N'Selene Courier',      'Cargo Freighter',     4, 18000.00, 'Active'),
(N'Venus Skimmer',       'Orbiter',             5,  3500.00, 'Active'),
(N'Mars Settler',        'Deep Space Cruiser', 12, 28000.00, 'Active');

INSERT INTO LAUNCHPAD (Pad_Name, Spaceport_Loc, Max_Payload_Cls, Avail_Status) VALUES
(N'Cape Horizon Pad 1',     N'Cape Canaveral, USA',   'Super Heavy', 'Available'),
(N'Cape Horizon Pad 2',     N'Cape Canaveral, USA',   'Heavy',       'Available'),
(N'Kourou ELA-4',           N'Kourou, French Guiana', 'Heavy',       'Under Maintenance'),
(N'Baikonur Site 81',       N'Baikonur, Kazakhstan',  'Heavy',       'Available'),
(N'Starbase Orbital Pad A', N'Boca Chica, USA',       'Super Heavy', 'Available'),
(N'Tanegashima Y2',         N'Tanegashima, Japan',    'Medium',      'Available'),
(N'Wenchang LC-101',        N'Wenchang, China',       'Heavy',       'Available'),
(N'Sriharikota SLP',        N'Sriharikota, India',    'Medium',      'Available'),
(N'Vandenberg SLC-6',       N'Vandenberg, USA',       'Heavy',       'Available'),
(N'Starbase Orbital Pad B', N'Boca Chica, USA',       'Super Heavy', 'Available');
GO

/* =====================================================================
   MEMBER 4: OUTPOST OPERATIONS
   Tables: OUTPOST, HARVESTED_RESOURCE, LIFE_SUPPORT_LOG,
           EMERGENCY_PROTOCOL, APPLIES_TO
   ===================================================================== */
CREATE TABLE OUTPOST (
    Outpost_ID    INT IDENTITY(1,1) NOT NULL,
    Outpost_Name  NVARCHAR(100) NOT NULL,
    Facility_Type VARCHAR(30) NOT NULL,
    Coordinates   VARCHAR(60) NOT NULL,
    Max_Capacity  INT NOT NULL,
    Op_Status     VARCHAR(20) NOT NULL DEFAULT 'Under Construction',
    Body_ID       INT NOT NULL,
    CONSTRAINT PK_OUTPOST PRIMARY KEY (Outpost_ID),
    CONSTRAINT UQ_OUTPOST_Name UNIQUE (Outpost_Name),
    CONSTRAINT FK_OUTPOST_Body FOREIGN KEY (Body_ID)
        REFERENCES CELESTIAL_BODY(Body_ID),
    CONSTRAINT CK_OUTPOST_Type CHECK (Facility_Type IN ('Habitat', 'Research Station', 'Mining Base', 'Refinery', 'Relay Station', 'Depot')),
    CONSTRAINT CK_OUTPOST_Status CHECK (Op_Status IN ('Under Construction', 'Operational', 'Limited', 'Emergency', 'Evacuated', 'Decommissioned')),
    CONSTRAINT CK_OUTPOST_Capacity CHECK (Max_Capacity > 0)
);

CREATE TABLE HARVESTED_RESOURCE (
    Resource_ID     INT IDENTITY(1,1) NOT NULL,
    Resource_Type   VARCHAR(30) NOT NULL,
    Quantity        DECIMAL(12,2) NOT NULL,
    Unit_Measure    VARCHAR(5) NOT NULL,
    Collection_Site NVARCHAR(100) NOT NULL,
    Collection_Dt   DATETIME NOT NULL DEFAULT GETDATE(),
    Outpost_ID      INT NOT NULL,
    Recorded_By     INT NOT NULL,
    CONSTRAINT PK_HARVESTED_RESOURCE PRIMARY KEY (Resource_ID),
    CONSTRAINT FK_RESOURCE_Outpost FOREIGN KEY (Outpost_ID)
        REFERENCES OUTPOST(Outpost_ID),
    CONSTRAINT FK_RESOURCE_Officer FOREIGN KEY (Recorded_By)
        REFERENCES OUTPOST_OFFICER(User_ID),
    CONSTRAINT CK_RESOURCE_Type CHECK (Resource_Type IN (
        'Water Ice', 'Oxygen', 'Hydrogen', 'Methane', 'Ethane', 'Nitrogen',
        'Carbon Dioxide', 'Ammonia', 'Helium-3', 'Regolith', 'Iron Ore', 'Nickel', 'Silicon'
    )),
    CONSTRAINT CK_RESOURCE_Qty CHECK (Quantity > 0),
    CONSTRAINT CK_RESOURCE_Unit CHECK (Unit_Measure IN ('kg', 't', 'L', 'm3'))
);

CREATE TABLE LIFE_SUPPORT_LOG (
    Outpost_ID    INT NOT NULL,
    Log_Timestamp DATETIME NOT NULL,
    O2_Level_Pct  DECIMAL(5,2) NOT NULL,
    Pressure_kPa  DECIMAL(6,2) NOT NULL,
    Temperature_C DECIMAL(5,2) NOT NULL,
    Water_Liters  DECIMAL(10,2) NOT NULL,
    Alert_Flag    BIT NOT NULL DEFAULT 0,
    CONSTRAINT PK_LIFE_SUPPORT_LOG PRIMARY KEY (Outpost_ID, Log_Timestamp),
    CONSTRAINT FK_LSL_Outpost FOREIGN KEY (Outpost_ID)
        REFERENCES OUTPOST(Outpost_ID) ON DELETE CASCADE,
    CONSTRAINT CK_LSL_O2 CHECK (O2_Level_Pct BETWEEN 0 AND 100),
    CONSTRAINT CK_LSL_Pressure CHECK (Pressure_kPa BETWEEN 0 AND 200),
    CONSTRAINT CK_LSL_Temp CHECK (Temperature_C BETWEEN -100 AND 100),
    CONSTRAINT CK_LSL_Water CHECK (Water_Liters >= 0)
);

CREATE TABLE EMERGENCY_PROTOCOL (
    Protocol_ID    INT IDENTITY(1,1) NOT NULL,
    Protocol_Code  VARCHAR(20) NOT NULL,
    Hazard_Cat     VARCHAR(30) NOT NULL,
    Severity_Level VARCHAR(10) NOT NULL,
    Response_Steps NVARCHAR(1000) NOT NULL,
    CONSTRAINT PK_EMERGENCY_PROTOCOL PRIMARY KEY (Protocol_ID),
    CONSTRAINT UQ_PROTOCOL_Code UNIQUE (Protocol_Code),
    CONSTRAINT CK_PROTOCOL_Hazard CHECK (Hazard_Cat IN (
        'Oxygen System', 'Pressure Loss', 'Thermal Control', 'Water Supply',
        'Fire', 'Medical', 'Radiation', 'Dust Storm', 'Supply Shortage',
        'Equipment Malfunction', 'Communication Loss'
    )),
    CONSTRAINT CK_PROTOCOL_Severity CHECK (Severity_Level IN ('Low', 'Medium', 'High', 'Critical'))
);

CREATE TABLE APPLIES_TO (
    Outpost_ID        INT NOT NULL,
    Protocol_ID       INT NOT NULL,
    Activation_Status VARCHAR(15) NOT NULL DEFAULT 'Standby',
    CONSTRAINT PK_APPLIES_TO PRIMARY KEY (Outpost_ID, Protocol_ID),
    CONSTRAINT FK_APPLIES_Outpost FOREIGN KEY (Outpost_ID)
        REFERENCES OUTPOST(Outpost_ID) ON DELETE CASCADE,
    CONSTRAINT FK_APPLIES_Protocol FOREIGN KEY (Protocol_ID)
        REFERENCES EMERGENCY_PROTOCOL(Protocol_ID) ON DELETE CASCADE,
    CONSTRAINT CK_APPLIES_Status CHECK (Activation_Status IN ('Standby', 'Active', 'Resolved'))
);
GO

/* --- Member 4 Trigger: Automatic Life Support Alert Flag --- */
CREATE TRIGGER trg_LifeSupportLog_Alert
ON LIFE_SUPPORT_LOG
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE l
    SET Alert_Flag = CASE
        WHEN i.O2_Level_Pct < 19.5 OR i.O2_Level_Pct > 23.5
          OR i.Pressure_kPa < 95.0 OR i.Pressure_kPa > 106.0
          OR i.Temperature_C < 18.0 OR i.Temperature_C > 27.0
          OR i.Water_Liters < 500.0
        THEN 1
        ELSE 0
    END
    FROM LIFE_SUPPORT_LOG l
    JOIN inserted i
      ON l.Outpost_ID = i.Outpost_ID
     AND l.Log_Timestamp = i.Log_Timestamp;
END;
GO

/* --- Member 4 Views --- */
CREATE VIEW vw_OutpostOverview AS
SELECT
    o.Outpost_ID, o.Outpost_Name, o.Facility_Type, o.Coordinates,
    o.Max_Capacity, o.Op_Status, cb.Body_Name, cb.Body_Type
FROM OUTPOST o
JOIN CELESTIAL_BODY cb ON o.Body_ID = cb.Body_ID;
GO

CREATE VIEW vw_ResourceAvailability AS
SELECT
    o.Outpost_ID, o.Outpost_Name, hr.Resource_Type, hr.Unit_Measure,
    COUNT(*) AS Harvest_Count,
    SUM(hr.Quantity) AS Total_Quantity,
    MIN(hr.Collection_Dt) AS First_Collection,
    MAX(hr.Collection_Dt) AS Last_Collection
FROM OUTPOST o
JOIN HARVESTED_RESOURCE hr ON o.Outpost_ID = hr.Outpost_ID
GROUP BY o.Outpost_ID, o.Outpost_Name, hr.Resource_Type, hr.Unit_Measure;
GO

CREATE VIEW vw_LifeSupportSummary AS
SELECT
    o.Outpost_ID, o.Outpost_Name,
    COUNT(*) AS Reading_Count,
    AVG(l.O2_Level_Pct) AS Avg_O2_Pct,
    MIN(l.O2_Level_Pct) AS Min_O2_Pct,
    AVG(l.Pressure_kPa) AS Avg_Pressure_kPa,
    MIN(l.Temperature_C) AS Min_Temp_C,
    MAX(l.Temperature_C) AS Max_Temp_C,
    SUM(CAST(l.Alert_Flag AS INT)) AS Total_Alerts
FROM OUTPOST o
JOIN LIFE_SUPPORT_LOG l ON o.Outpost_ID = l.Outpost_ID
GROUP BY o.Outpost_ID, o.Outpost_Name;
GO

/* --- Member 4 Sample Data --- */
INSERT INTO OUTPOST (Outpost_Name, Facility_Type, Coordinates, Max_Capacity, Op_Status, Body_ID) VALUES
(N'Artemis Base Camp',    'Habitat',          '89.90S, 0.00E',   24, 'Operational',        1),
(N'Ares Prime Base',      'Habitat',          '18.40N, 77.50E',  30, 'Operational',        2),
(N'Occator Mining Base',  'Mining Base',      '19.80N, 239.30E', 12, 'Operational',        5),
(N'Ganymede Ice Station', 'Research Station', '30.00N, 140.00W',  8, 'Under Construction', 7),
(N'Korolev Polar Station','Research Station', '73.00N, 165.00E', 10, 'Operational',        2),
(N'Conamara Outpost',     'Research Station', '9.70N, 273.00E',   6, 'Under Construction', 3);

INSERT INTO HARVESTED_RESOURCE (Resource_Type, Quantity, Unit_Measure, Collection_Site, Collection_Dt, Outpost_ID, Recorded_By) VALUES
('Water Ice', 1250.00, 'kg', N'Shackleton PSR Trench A', '2026-09-14 08:30:00', 1, 10),
('Regolith',     8.50, 't',  N'Shackleton Rim Quarry',   '2026-09-20 10:00:00', 1, 11),
('Water Ice', 2100.00, 'kg', N'Jezero Delta Ice Lens',   '2026-08-11 07:20:00', 2, 12),
('Oxygen',     310.00, 'kg', N'MOXIE-II Unit',           '2026-09-09 16:40:00', 2, 13),
('Water Ice',  640.00, 'kg', N'Cerealia Facula Pit',     '2026-07-30 06:00:00', 3, 14),
('Water Ice', 3400.00, 'kg', N'Korolev Ice Mound Core',  '2026-09-01 09:00:00', 5, 15);

INSERT INTO LIFE_SUPPORT_LOG (Outpost_ID, Log_Timestamp, O2_Level_Pct, Pressure_kPa, Temperature_C, Water_Liters) VALUES
(1, '2026-12-07 06:00:00', 21.00, 101.30, 22.00, 1800.00),
(1, '2026-12-07 14:00:00', 20.90, 101.00, 22.50, 1765.00),
(2, '2026-12-07 06:00:00', 21.10, 100.80, 21.80, 2400.00),
(4, '2026-12-07 06:00:00', 20.80, 100.50, 14.50, 1200.00);

INSERT INTO EMERGENCY_PROTOCOL (Protocol_Code, Hazard_Cat, Severity_Level, Response_Steps) VALUES
('EP-001', 'Oxygen System',   'Critical', N'1. Sound cabin O2 alarm. 2. Crew dons emergency masks. 3. Switch to backup O2 tanks.'),
('EP-003', 'Pressure Loss',   'Critical', N'1. Sound depressurization alarm. 2. Crew moves to safe-haven module. 3. Seal leak.'),
('EP-005', 'Thermal Control', 'High',     N'1. Confirm heater failure. 2. Switch to backup heating loop. 3. Consolidate crew.'),
('EP-006', 'Water Supply',    'High',     N'1. Confirm reserve below 500 L. 2. Start water rationing. 3. Request resupply.');

/* Linked protocols across all outposts; Outpost 4 EP-005 set to Active due to 14.50C alert */
INSERT INTO APPLIES_TO (Outpost_ID, Protocol_ID, Activation_Status) VALUES
(1, 1, 'Standby'),
(1, 2, 'Standby'),
(2, 3, 'Standby'),
(2, 4, 'Standby'),
(3, 2, 'Standby'),
(4, 3, 'Active'),
(5, 3, 'Standby'),
(6, 2, 'Standby');
GO

/* =====================================================================
   MEMBER 3: MISSION PLANNING AND CARGO (+ Cross-Module Views/Triggers)
   Tables: MISSION, ASSIGNED_TO, SUPPLY_MANIFEST, CARGO_ITEM,
           MANIFEST_CONTAINS
   ===================================================================== */
CREATE TABLE MISSION (
    Mission_ID     INT IDENTITY(1,1) NOT NULL,
    Mission_Code   VARCHAR(20) NOT NULL,
    Mission_Name   NVARCHAR(100) NOT NULL,
    Classification VARCHAR(30) NOT NULL,
    Objective      NVARCHAR(500) NULL,
    Planned_Launch DATE NOT NULL,
    Planned_Return DATE NULL,
    Actual_Launch  DATE NULL,
    Mission_Status VARCHAR(20) NOT NULL DEFAULT 'Planned',
    Launch_Window  VARCHAR(50) NULL,
    Spacecraft_ID  INT NOT NULL,
    Pad_ID         INT NOT NULL,
    Body_ID        INT NOT NULL,
    Planner_ID     INT NOT NULL,
    Outpost_ID     INT NULL,
    CONSTRAINT PK_MISSION PRIMARY KEY (Mission_ID),
    CONSTRAINT UQ_MISSION_Code UNIQUE (Mission_Code),
    CONSTRAINT FK_MISSION_Spacecraft FOREIGN KEY (Spacecraft_ID)
        REFERENCES SPACECRAFT(Spacecraft_ID),
    CONSTRAINT FK_MISSION_Launchpad FOREIGN KEY (Pad_ID)
        REFERENCES LAUNCHPAD(Pad_ID),
    CONSTRAINT FK_MISSION_Body FOREIGN KEY (Body_ID)
        REFERENCES CELESTIAL_BODY(Body_ID),
    CONSTRAINT FK_MISSION_Planner FOREIGN KEY (Planner_ID)
        REFERENCES PLANNER(User_ID),
    CONSTRAINT FK_MISSION_Outpost FOREIGN KEY (Outpost_ID)
        REFERENCES OUTPOST(Outpost_ID),
    CONSTRAINT CK_MISSION_Status CHECK (Mission_Status IN ('Planned', 'Scheduled', 'In Progress', 'Completed', 'Cancelled')),
    CONSTRAINT CK_MISSION_Class CHECK (Classification IN ('Exploration', 'Resupply', 'Crewed Transport', 'Research', 'Orbital', 'Flyby')),
    CONSTRAINT CK_MISSION_Dates CHECK (Planned_Return IS NULL OR Planned_Return >= Planned_Launch),
    CONSTRAINT CK_MISSION_ActualLaunch CHECK (
        Mission_Status NOT IN ('In Progress', 'Completed') OR Actual_Launch IS NOT NULL
    )
);

CREATE TABLE ASSIGNED_TO (
    Astronaut_ID    INT NOT NULL,
    Mission_ID      INT NOT NULL,
    Mission_Role    VARCHAR(40) NOT NULL,
    Assignment_Date DATE NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_ASSIGNED_TO PRIMARY KEY (Astronaut_ID, Mission_ID),
    CONSTRAINT FK_ASSIGNED_Astronaut FOREIGN KEY (Astronaut_ID)
        REFERENCES ASTRONAUT(Astronaut_ID),
    CONSTRAINT FK_ASSIGNED_Mission FOREIGN KEY (Mission_ID)
        REFERENCES MISSION(Mission_ID) ON DELETE CASCADE
);

CREATE TABLE SUPPLY_MANIFEST (
    Manifest_ID     INT IDENTITY(1,1) NOT NULL,
    Manifest_Code   VARCHAR(20) NOT NULL,
    Issue_Date      DATE NOT NULL,
    Shipment_Status VARCHAR(20) NOT NULL DEFAULT 'Pending',
    Total_Mass_Kg   DECIMAL(12,2) NOT NULL DEFAULT 0,
    Mission_ID      INT NOT NULL,
    CONSTRAINT PK_SUPPLY_MANIFEST PRIMARY KEY (Manifest_ID),
    CONSTRAINT UQ_SUPPLY_MANIFEST_Code UNIQUE (Manifest_Code),
    CONSTRAINT FK_MANIFEST_Mission FOREIGN KEY (Mission_ID)
        REFERENCES MISSION(Mission_ID) ON DELETE CASCADE,
    CONSTRAINT CK_MANIFEST_Status CHECK (Shipment_Status IN ('Pending', 'Loaded', 'In Transit', 'Partially Received', 'Delivered')),
    CONSTRAINT CK_MANIFEST_Mass CHECK (Total_Mass_Kg >= 0)
);

CREATE TABLE CARGO_ITEM (
    Cargo_ID     INT IDENTITY(1,1) NOT NULL,
    Item_Name    NVARCHAR(100) NOT NULL,
    Category     VARCHAR(40) NOT NULL,
    Unit_Mass_Kg DECIMAL(10,2) NOT NULL,
    Storage_Req  VARCHAR(30) NOT NULL DEFAULT 'Ambient',
    CONSTRAINT PK_CARGO_ITEM PRIMARY KEY (Cargo_ID),
    CONSTRAINT UQ_CARGO_ITEM_Name UNIQUE (Item_Name),
    CONSTRAINT CK_CARGO_Mass CHECK (Unit_Mass_Kg > 0),
    CONSTRAINT CK_CARGO_Storage CHECK (Storage_Req IN ('Ambient', 'Pressurized', 'Refrigerated', 'Hazardous'))
);

CREATE TABLE MANIFEST_CONTAINS (
    Manifest_ID  INT NOT NULL,
    Cargo_ID     INT NOT NULL,
    Required_Qty INT NOT NULL,
    Received_Qty INT NOT NULL DEFAULT 0,
    CONSTRAINT PK_MANIFEST_CONTAINS PRIMARY KEY (Manifest_ID, Cargo_ID),
    CONSTRAINT FK_CONTAINS_Manifest FOREIGN KEY (Manifest_ID)
        REFERENCES SUPPLY_MANIFEST(Manifest_ID) ON DELETE CASCADE,
    CONSTRAINT FK_CONTAINS_Cargo FOREIGN KEY (Cargo_ID)
        REFERENCES CARGO_ITEM(Cargo_ID),
    CONSTRAINT CK_CONTAINS_Required CHECK (Required_Qty > 0),
    CONSTRAINT CK_CONTAINS_Received CHECK (Received_Qty >= 0 AND Received_Qty <= Required_Qty)
);
GO

/* --- Member 3 Trigger: Automatic Manifest Total Mass & Spacecraft Cargo Capacity Guard --- */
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
        JOIN CARGO_ITEM ci ON mc.Cargo_ID = ci.Cargo_ID
        WHERE mc.Manifest_ID = sm.Manifest_ID
    ), 0)
    FROM SUPPLY_MANIFEST sm
    WHERE sm.Manifest_ID IN (
        SELECT Manifest_ID FROM inserted
        UNION
        SELECT Manifest_ID FROM deleted
    );

    /* Ensure total cargo across all manifests for a mission does not exceed Spacecraft Cargo_Cap_Kg */
    IF EXISTS (
        SELECT 1
        FROM MISSION m
        JOIN SPACECRAFT sc ON m.Spacecraft_ID = sc.Spacecraft_ID
        JOIN (
            SELECT Mission_ID, SUM(Total_Mass_Kg) AS Mission_Cargo_Kg
            FROM SUPPLY_MANIFEST
            GROUP BY Mission_ID
        ) tot ON m.Mission_ID = tot.Mission_ID
        WHERE tot.Mission_Cargo_Kg > sc.Cargo_Cap_Kg
    )
    BEGIN
        RAISERROR('Manifest cargo mass exceeds the assigned spacecraft maximum cargo capacity.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

/* --- Member 3 Trigger: Mission Asset Readiness Guard (Spacecraft & Launchpad) --- */
CREATE TRIGGER trg_Mission_AssetReadiness
ON MISSION
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN SPACECRAFT sc ON i.Spacecraft_ID = sc.Spacecraft_ID
        WHERE i.Mission_Status IN ('Planned', 'Scheduled', 'In Progress')
          AND sc.Op_Status IN ('Maintenance', 'Retired')
    )
    BEGIN
        RAISERROR('Cannot assign a Spacecraft that is in Maintenance or Retired to an active/planned mission.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN LAUNCHPAD lp ON i.Pad_ID = lp.Pad_ID
        WHERE i.Mission_Status IN ('Planned', 'Scheduled', 'In Progress')
          AND lp.Avail_Status IN ('Under Maintenance', 'Decommissioned')
    )
    BEGIN
        RAISERROR('Cannot assign a Launchpad that is Under Maintenance or Decommissioned to an active/planned mission.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

/* --- Member 3 Trigger: Crew Availability, Conflict & Capacity Guard --- */
CREATE TRIGGER trg_AssignedTo_Validate
ON ASSIGNED_TO
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    /* 1. Astronaut must be Available */
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN ASTRONAUT a ON i.Astronaut_ID = a.Astronaut_ID
        WHERE a.Availability_Status <> 'Available'
    )
    BEGIN
        RAISERROR('Cannot assign an astronaut whose Availability_Status is not Available.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    /* 2. Prevent assigning the same astronaut to multiple Scheduled or In Progress missions */
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN MISSION m_new ON i.Mission_ID = m_new.Mission_ID
        JOIN ASSIGNED_TO at_existing ON i.Astronaut_ID = at_existing.Astronaut_ID
        JOIN MISSION m_old ON at_existing.Mission_ID = m_old.Mission_ID
        WHERE m_new.Mission_ID <> m_old.Mission_ID
          AND m_new.Mission_Status IN ('Scheduled', 'In Progress')
          AND m_old.Mission_Status IN ('Scheduled', 'In Progress')
    )
    BEGIN
        RAISERROR('Astronaut is already assigned to another Scheduled or In Progress mission.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    /* 3. Enforce Spacecraft Crew Capacity */
    IF EXISTS (
        SELECT 1
        FROM MISSION m
        JOIN SPACECRAFT sc ON m.Spacecraft_ID = sc.Spacecraft_ID
        JOIN (
            SELECT Mission_ID, COUNT(*) AS Assigned_Count
            FROM ASSIGNED_TO
            GROUP BY Mission_ID
        ) c ON m.Mission_ID = c.Mission_ID
        WHERE c.Assigned_Count > sc.Crew_Capacity
    )
    BEGIN
        RAISERROR('Assigned crew count exceeds the spacecraft Crew_Capacity.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

/* --- Member 2 Trigger: Spacecraft Status Guard --- */
CREATE TRIGGER trg_Spacecraft_StatusGuard
ON SPACECRAFT
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN MISSION m ON i.Spacecraft_ID = m.Spacecraft_ID
        WHERE i.Op_Status IN ('Maintenance', 'Retired')
          AND m.Mission_Status IN ('Planned', 'Scheduled', 'In Progress')
    )
    BEGIN
        RAISERROR('Cannot set Spacecraft to Maintenance/Retired while assigned to a Planned, Scheduled, or In Progress mission.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

/* --- Shared Views (Member 1 Dashboard, Member 3 Reports, Member 4 Supply Consumption) --- */
CREATE VIEW vw_MissionsByStatus AS
SELECT Mission_Status, COUNT(*) AS Mission_Count
FROM MISSION
GROUP BY Mission_Status;
GO

CREATE VIEW vw_MissionReport AS
SELECT
    m.Mission_ID, m.Mission_Code, m.Mission_Name, m.Classification,
    m.Planned_Launch, m.Planned_Return, m.Actual_Launch, m.Mission_Status, m.Launch_Window,
    sc.Spacecraft_Name, lp.Pad_Name, cb.Body_Name,
    u.Full_Name AS Planner_Name, o.Outpost_Name
FROM MISSION m
JOIN SPACECRAFT sc ON m.Spacecraft_ID = sc.Spacecraft_ID
JOIN LAUNCHPAD lp ON m.Pad_ID = lp.Pad_ID
JOIN CELESTIAL_BODY cb ON m.Body_ID = cb.Body_ID
JOIN [SYSTEM_USER] u ON m.Planner_ID = u.User_ID
LEFT OUTER JOIN OUTPOST o ON m.Outpost_ID = o.Outpost_ID;
GO

CREATE VIEW vw_SupplyConsumption AS
SELECT
    o.Outpost_ID, o.Outpost_Name, ci.Cargo_ID, ci.Item_Name, ci.Category,
    SUM(mc.Required_Qty) AS Total_Required_Qty,
    SUM(mc.Received_Qty) AS Total_Received_Qty,
    SUM(mc.Required_Qty - mc.Received_Qty) AS Remaining_Qty,
    SUM(mc.Received_Qty * ci.Unit_Mass_Kg) AS Received_Mass_Kg
FROM OUTPOST o
JOIN MISSION m ON o.Outpost_ID = m.Outpost_ID
JOIN SUPPLY_MANIFEST sm ON m.Mission_ID = sm.Mission_ID
JOIN MANIFEST_CONTAINS mc ON sm.Manifest_ID = mc.Manifest_ID
JOIN CARGO_ITEM ci ON mc.Cargo_ID = ci.Cargo_ID
WHERE m.Mission_Status <> 'Cancelled'
GROUP BY o.Outpost_ID, o.Outpost_Name, ci.Cargo_ID, ci.Item_Name, ci.Category
HAVING SUM(mc.Required_Qty) > 0;
GO

/* --- Member 3 Sample Data --- */
INSERT INTO MISSION (
    Mission_Code, Mission_Name, Classification, Objective,
    Planned_Launch, Planned_Return, Actual_Launch, Mission_Status, Launch_Window,
    Spacecraft_ID, Pad_ID, Body_ID, Planner_ID, Outpost_ID
) VALUES
('MSN-001', N'Lunar Resupply Alpha', 'Resupply',         N'Deliver food and oxygen to Lunar outpost',   '2026-03-10', '2026-03-25', '2026-03-10', 'Completed',   '06:00-09:00 UTC', 1, 1, 1, 1, 1),
('MSN-002', N'Mars Pathfinder Crew', 'Crewed Transport', N'Transport first crew rotation to Mars base', '2026-05-02', '2026-11-20', '2026-05-03', 'Completed',   '12:00-15:00 UTC', 2, 2, 2, 2, 2),
('MSN-003', N'Europa Flyby',         'Flyby',            N'Survey Europa surface from orbit',          '2026-06-15', '2026-12-30', '2026-06-15', 'Completed',   '03:00-06:00 UTC', 3, 3, 3, 3, NULL),
('MSN-004', N'Lunar Habitat Build',  'Exploration',      N'Install habitat modules on the Moon',       '2026-08-01', '2027-01-20', '2026-08-02', 'In Progress', '09:00-12:00 UTC', 4, 4, 1, 4, 1),
('MSN-005', N'Mars Resupply Beta',   'Resupply',         N'Deliver power equipment to Mars base',      '2026-09-12', '2027-03-01', '2026-09-12', 'In Progress', '18:00-21:00 UTC', 5, 5, 2, 1, 2),
('MSN-006', N'Titan Orbital Survey', 'Orbital',          N'Map Titan atmosphere composition',          '2026-10-05', '2027-05-15', '2026-10-06', 'In Progress', '00:00-03:00 UTC', 6, 6, 4, 2, NULL);

/* Complete, realistic crew assignments with no double-booking on active missions */
INSERT INTO ASSIGNED_TO (Astronaut_ID, Mission_ID, Mission_Role, Assignment_Date) VALUES
-- MSN-001 (Completed)
(1,  1, 'Mission Commander',   '2026-02-08'),
(2,  1, 'Pilot',               '2026-02-08'),
(3,  1, 'Flight Engineer',     '2026-02-08'),
-- MSN-002 (Completed - full crew rotation)
(1,  2, 'Mission Commander',   '2026-04-02'),
(2,  2, 'Pilot',               '2026-04-02'),
(4,  2, 'Medical Officer',     '2026-04-02'),
(5,  2, 'Astrobiologist',      '2026-04-02'),
-- MSN-004 (In Progress - complete flight & surface crew)
(13, 4, 'Mission Commander',   '2026-07-02'),
(19, 4, 'Flight Engineer',     '2026-07-02'),
(6,  4, 'Planetary Geologist', '2026-07-02'),
(11, 4, 'EVA Operations Lead', '2026-07-02');

INSERT INTO SUPPLY_MANIFEST (Manifest_Code, Issue_Date, Shipment_Status, Mission_ID) VALUES
('MF-001', '2026-02-24', 'Delivered',  1),
('MF-002', '2026-04-18', 'Delivered',  2),
('MF-003', '2026-06-01', 'Delivered',  3),
('MF-004', '2026-07-18', 'In Transit', 4),
('MF-005', '2026-08-29', 'In Transit', 5),
('MF-006', '2026-09-21', 'In Transit', 6);

INSERT INTO CARGO_ITEM (Item_Name, Category, Unit_Mass_Kg, Storage_Req) VALUES
(N'Oxygen Canister',         'Life Support', 12.50, 'Pressurized'),
(N'Water Purification Unit', 'Life Support', 45.00, 'Ambient'),
(N'Freeze-Dried Food Pack',  'Food',          8.00, 'Ambient'),
(N'Solar Panel Array',       'Power',        60.00, 'Ambient'),
(N'Lithium Battery Pack',    'Power',        25.00, 'Hazardous'),
(N'Medical Kit',             'Medical',       6.50, 'Refrigerated');

INSERT INTO MANIFEST_CONTAINS (Manifest_ID, Cargo_ID, Required_Qty, Received_Qty) VALUES
(1, 1, 10, 10),
(1, 3, 20, 20),
(2, 2,  4,  4),
(2, 6,  8,  8),
(4, 4,  6,  0),
(5, 5, 12,  0);
GO

/* =====================================================================
   SAMPLE VERIFICATION & REPORT QUERIES
   ===================================================================== */
-- 1. Subquery with IN + LIKE (Member 3 Mission Search - now returns both MSN-001 & MSN-004)
SELECT Mission_Code, Mission_Name, Mission_Status
FROM MISSION
WHERE Mission_Name LIKE N'%Lunar%'
  AND Planner_ID IN (SELECT User_ID FROM PLANNER WHERE Planning_Division LIKE '%Space%');

-- 2. Correlated subquery with NOT EXISTS (Member 2 / Member 3 Availability Check)
SELECT a.Astronaut_ID, a.Fname, a.Lname
FROM ASTRONAUT a
WHERE a.Availability_Status = 'Available'
  AND NOT EXISTS (
      SELECT *
      FROM ASSIGNED_TO at
      JOIN MISSION m ON at.Mission_ID = m.Mission_ID
      WHERE at.Astronaut_ID = a.Astronaut_ID
        AND m.Mission_Status IN ('Scheduled', 'In Progress')
  );

-- 3. Ordering, grouping, and HAVING (Member 4 Supply Consumption Report)
SELECT Outpost_ID, Outpost_Name, Item_Name, Total_Required_Qty, Total_Received_Qty
FROM vw_SupplyConsumption
ORDER BY Outpost_Name ASC, Item_Name DESC;
GO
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
USE SpaceLogisticsDB;
GO

/* =====================================================================
   SAMPLE DATA TOP-UP: every major table reaches at least 20 rows.
   Plain INSERT statements only (no procedures, no loops).
   Run this ONCE, after SQLQuery1.sql and larin.sql.
   Tables brought to 20 or more rows:
     Hana  : CELESTIAL_BODY
     Aya   : MISSION, ASSIGNED_TO, SUPPLY_MANIFEST, CARGO_ITEM,
             MANIFEST_CONTAINS
   Larin's tables (outposts, resources, logs, protocols) are filled by larin.sql.
   RUN ORDER: SQLQuery1.sql, then larin.sql, then this file.
   ===================================================================== */

/* ---------- Member 1 (Hana): Celestial bodies 8 -> 20 (Body_ID 9-20) ---------- */
INSERT INTO CELESTIAL_BODY (Body_Name, Body_Type, Orbital_Dist_AU, Surface_Gravity, Atmosphere) VALUES
('Callisto',  'Moon',         5.2040, 1.235, 'Very thin CO2'),
('Io',        'Moon',         5.2040, 1.796, 'Thin SO2'),
('Enceladus', 'Moon',         9.5820, 0.113, 'Water vapor plumes'),
('Triton',    'Moon',        30.0700, 0.779, 'Thin N2'),
('Pluto',     'Dwarf Planet',39.4820, 0.620, 'Thin N2, CH4, CO'),
('Phobos',    'Moon',         1.5240, 0.006, 'None (Vacuum)'),
('Deimos',    'Moon',         1.5240, 0.003, 'None (Vacuum)'),
('Vesta',     'Asteroid',     2.3620, 0.250, 'None (Vacuum)'),
('Eris',      'Dwarf Planet',67.6700, 0.820, 'Thin N2, CH4 (frozen)'),
('Pallas',    'Asteroid',     2.7720, 0.200, 'None (Vacuum)'),
('Rhea',      'Moon',         9.5820, 0.264, 'Tenuous O2 and CO2 exosphere'),
('Oberon',    'Moon',        19.2000, 0.346, 'None (Vacuum)');
GO

/* ---------- Member 3 (Aya): Missions 6 -> 20 (Mission_ID 7-20) ----------
   7-12 Completed, 13-14 Cancelled, 15-16 Scheduled, 17-20 Planned.
   Spacecraft and pads used by the In Progress missions (4, 5, 6) are not reused.
   No spacecraft in Maintenance/Retired and no pad Under Maintenance is used. */
INSERT INTO MISSION (
    Mission_Code, Mission_Name, Classification, Objective,
    Planned_Launch, Planned_Return, Actual_Launch, Mission_Status, Launch_Window,
    Spacecraft_ID, Pad_ID, Body_ID, Planner_ID, Outpost_ID
) VALUES
('MSN-007', N'Phobos Gateway Delivery',    'Resupply',         N'Deliver spares and food to the Phobos depot',        '2026-01-12', '2026-02-20', '2026-01-12', 'Completed', '05:00-08:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Ceres Prospector'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Wenchang LC-101'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Phobos'), 18, NULL),
('MSN-008', N'Callisto Valhalla Survey',   'Research',         N'Survey ice thickness around Valhalla basin',         '2026-02-05', '2026-08-30', '2026-02-06', 'Completed', '10:00-13:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Ganymede Voyager'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Guiana Pad ELA-3'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Callisto'), 3, NULL),
('MSN-009', N'Venus Cloud Probe',          'Orbital',          N'Sample the upper cloud layer',                       '2026-02-20', '2026-06-10', '2026-02-20', 'Completed', '14:00-17:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Venus Skimmer'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Vandenberg SLC-6'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Venus'), 4, NULL),
('MSN-010', N'Ceres Ore Hauler',           'Resupply',         N'Bring mining spares to the Occator base',            '2026-03-25', '2026-09-05', '2026-03-26', 'Completed', '02:00-05:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Dwarf Planet Hauler'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Jiuquan Site 43'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Ceres'), 19, (SELECT Outpost_ID FROM OUTPOST WHERE Outpost_Name = N'Ahuna Mons Mining Base')),
('MSN-011', N'Mercury Ice Prospect',       'Exploration',      N'Map polar ice deposits on Mercury',                  '2026-04-14', '2026-07-30', '2026-04-14', 'Completed', '08:00-11:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Mercury Scout'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Mahia LC-1'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Mercury'), 20, (SELECT Outpost_ID FROM OUTPOST WHERE Outpost_Name = N'Caloris Solar Farm')),
('MSN-012', N'Enceladus Plume Flyby',      'Flyby',            N'Fly through the southern plume and collect samples', '2026-05-20', '2026-12-01', '2026-05-21', 'Completed', '16:00-19:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Deep Relay Tender'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Vostochny Pad 1S'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Enceladus'), 2, NULL),
('MSN-013', N'Triton Depot Seeding',       'Resupply',         N'Deliver the first supplies to the Triton depot',     '2026-11-01', '2027-03-01', NULL,         'Cancelled', '11:00-14:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Aquarius Tanker'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Wallops Pad 0A'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Triton'), 18, NULL),
('MSN-014', N'Pluto Relay Install',        'Exploration',      N'Install the relay antenna at Sputnik Planitia',      '2026-10-15', '2027-06-01', NULL,         'Cancelled', '07:00-10:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Helios Carrier'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Andoya Range Pad'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Pluto'), 1, NULL),
('MSN-015', N'Mars Valles Crew Rotation',  'Crewed Transport', N'Rotate the crew at Valles Marineris Habitat',        '2027-02-10', '2027-08-15', NULL,         'Scheduled', '12:00-15:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Mars Settler'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Cape Horizon Pad 2'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Mars'), 1, (SELECT Outpost_ID FROM OUTPOST WHERE Outpost_Name = N'Valles Marineris Habitat')),
('MSN-016', N'Lunar Depot Resupply Gamma', 'Resupply',         N'Restock the Mare Tranquillitatis depot',             '2027-03-01', '2027-03-20', NULL,         'Scheduled', '06:00-09:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Selene Courier'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Cape Horizon Pad 1'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Moon'), 2, (SELECT Outpost_ID FROM OUTPOST WHERE Outpost_Name = N'Mare Tranquillitatis Depot')),
('MSN-017', N'Vesta Quarry Supply',        'Resupply',         N'Deliver drilling gear to the Vesta quarry',          '2027-04-05', '2027-10-01', NULL,         'Planned',   '09:00-12:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Helios Carrier'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Alcantara Pad VLM'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Vesta'), 3, NULL),
('MSN-018', N'Deimos Watch Relief',        'Crewed Transport', N'Relieve the crew at the Deimos watch post',          '2027-05-20', '2027-07-05', NULL,         'Planned',   '13:00-16:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Icebreaker Lander'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Plesetsk Site 133'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Deimos'), 4, NULL),
('MSN-019', N'Europa Ice Orbiter Delta',   'Orbital',          N'Long orbital survey of Europa ice shell',            '2027-06-15', '2027-12-20', NULL,         'Planned',   '01:00-04:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Mars Rescue Ark'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Red Sea Spaceport Pad 1'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Europa'), 18, NULL),
('MSN-020', N'Kraken Mare Depot Relief',    'Crewed Transport', N'Bring relief crew to the Kraken Mare depot',     '2027-07-01', '2027-09-15', NULL,         'Planned',   '17:00-20:00 UTC', (SELECT Spacecraft_ID FROM SPACECRAFT WHERE Spacecraft_Name = N'Red Horizon'), (SELECT Pad_ID FROM LAUNCHPAD WHERE Pad_Name = N'Starbase Orbital Pad B'), (SELECT Body_ID FROM CELESTIAL_BODY WHERE Body_Name = 'Titan'), 19, (SELECT Outpost_ID FROM OUTPOST WHERE Outpost_Name = N'Kraken Mare Depot'));
GO

/* ---------- Member 3 (Aya): Crew assignments 11 -> 55 ----------
   Only Available astronauts. No astronaut is on two Scheduled/In Progress
   missions. Crew size never exceeds the spacecraft Crew_Capacity. */
INSERT INTO ASSIGNED_TO (Astronaut_ID, Mission_ID, Mission_Role, Assignment_Date) VALUES
-- MSN-005 (In Progress)
( 8,  5, 'Mission Commander',     '2026-08-10'),
( 9,  5, 'Pilot',                 '2026-08-10'),
(10,  5, 'Payload Specialist',    '2026-08-10'),
-- MSN-006 (In Progress)
( 7,  6, 'Mission Commander',     '2026-09-02'),
(12,  6, 'Pilot',                 '2026-09-02'),
(15,  6, 'Atmospheric Scientist', '2026-09-02'),
(17,  6, 'Flight Engineer',       '2026-09-02'),
-- MSN-007 (Completed)
( 5,  7, 'Mission Commander',     '2025-12-05'),
(10,  7, 'Pilot',                 '2025-12-05'),
(20,  7, 'Payload Specialist',    '2025-12-05'),
-- MSN-008 (Completed)
(13,  8, 'Mission Commander',     '2026-01-10'),
(11,  8, 'EVA Operations Lead',   '2026-01-10'),
( 6,  8, 'Planetary Geologist',   '2026-01-10'),
( 4,  8, 'Medical Officer',       '2026-01-10'),
-- MSN-009 (Completed)
( 2,  9, 'Pilot',                 '2026-01-25'),
( 3,  9, 'Flight Engineer',       '2026-01-25'),
-- MSN-010 (Completed)
( 9, 10, 'Mission Commander',     '2026-02-20'),
( 8, 10, 'Pilot',                 '2026-02-20'),
(15, 10, 'Payload Specialist',    '2026-02-20'),
-- MSN-011 (Completed)
( 1, 11, 'Mission Commander',     '2026-03-12'),
( 6, 11, 'Planetary Geologist',   '2026-03-12'),
(12, 11, 'Science Officer',       '2026-03-12'),
-- MSN-012 (Completed)
( 3, 12, 'Mission Commander',     '2026-04-15'),
(17, 12, 'Navigation Officer',    '2026-04-15'),
(19, 12, 'Flight Engineer',       '2026-04-15'),
-- MSN-015 (Scheduled)
( 1, 15, 'Mission Commander',     '2026-12-01'),
( 2, 15, 'Pilot',                 '2026-12-01'),
( 3, 15, 'Flight Engineer',       '2026-12-01'),
-- MSN-016 (Scheduled)
( 4, 16, 'Mission Commander',     '2026-12-05'),
( 5, 16, 'Pilot',                 '2026-12-05'),
(20, 16, 'Payload Specialist',    '2026-12-05'),
-- MSN-017 (Planned)
(13, 17, 'Mission Commander',     '2026-12-08'),
(19, 17, 'Flight Engineer',       '2026-12-08'),
( 6, 17, 'Planetary Geologist',   '2026-12-08'),
-- MSN-018 (Planned)
( 7, 18, 'Mission Commander',     '2026-12-08'),
(12, 18, 'Pilot',                 '2026-12-08'),
(15, 18, 'Atmospheric Scientist', '2026-12-08'),
-- MSN-019 (Planned)
( 8, 19, 'Mission Commander',     '2026-12-09'),
( 9, 19, 'Pilot',                 '2026-12-09'),
(10, 19, 'Payload Specialist',    '2026-12-09'),
(17, 19, 'Navigation Officer',    '2026-12-09'),
-- MSN-020 (Planned)
(11, 20, 'Mission Commander',     '2026-12-09'),
( 5, 20, 'Medical Officer',       '2026-12-09'),
(20, 20, 'Flight Engineer',       '2026-12-09');
GO

/* ---------- Member 3 (Aya): Cargo items 6 -> 20 (Cargo_ID 7-20) ---------- */
INSERT INTO CARGO_ITEM (Item_Name, Category, Unit_Mass_Kg, Storage_Req) VALUES
(N'Spare Space Suit',           'EVA',          35.00, 'Ambient'),
(N'Hydroponic Seed Tray',       'Food',          4.50, 'Refrigerated'),
(N'Rover Wheel Assembly',       'Equipment',    80.00, 'Ambient'),
(N'Nitrogen Tank',              'Life Support', 30.00, 'Pressurized'),
(N'Hydrazine Canister',         'Propellant',   40.00, 'Hazardous'),
(N'Radiation Shield Panel',     'Structural',   55.00, 'Ambient'),
(N'Vaccine and Insulin Case',   'Medical',       3.00, 'Refrigerated'),
(N'3D Printer Filament Spool',  'Equipment',     5.00, 'Ambient'),
(N'Communications Relay Unit',  'Electronics', 120.00, 'Ambient'),
(N'Drill Bit Set',              'Mining',       18.00, 'Ambient'),
(N'Fuel Cell Stack',            'Power',       150.00, 'Hazardous'),
(N'Water Ice Sample Container', 'Science',      10.00, 'Refrigerated'),
(N'Habitat Airlock Seal Kit',   'Structural',   22.00, 'Pressurized'),
(N'Emergency Ration Crate',     'Food',         15.00, 'Ambient');
GO

/* ---------- Member 3 (Aya): Supply manifests 6 -> 20 (Manifest_ID 7-20, one per new mission) ---------- */
INSERT INTO SUPPLY_MANIFEST (Manifest_Code, Issue_Date, Shipment_Status, Mission_ID) VALUES
('MF-007', '2025-12-20', 'Delivered',  7),
('MF-008', '2026-01-22', 'Delivered',  8),
('MF-009', '2026-02-05', 'Delivered',  9),
('MF-010', '2026-03-10', 'Delivered', 10),
('MF-011', '2026-03-30', 'Delivered', 11),
('MF-012', '2026-05-04', 'Delivered', 12),
('MF-013', '2026-10-12', 'Pending',   13),
('MF-014', '2026-09-30', 'Pending',   14),
('MF-015', '2026-12-06', 'Loaded',    15),
('MF-016', '2026-12-07', 'Loaded',    16),
('MF-017', '2026-12-09', 'Pending',   17),
('MF-018', '2026-12-09', 'Pending',   18),
('MF-019', '2026-12-10', 'Pending',   19),
('MF-020', '2026-12-10', 'Pending',   20);
GO

/* ---------- Member 3 (Aya): Manifest contents 6 -> 34 (the trigger fills Total_Mass_Kg) ---------- */
INSERT INTO MANIFEST_CONTAINS (Manifest_ID, Cargo_ID, Required_Qty, Received_Qty) VALUES
( 7, 10, 10, 10),
( 7,  3, 40, 40),
( 8,  8, 25, 25),
( 8,  2,  2,  2),
( 9, 15,  2,  2),
( 9, 10,  6,  6),
(10, 16, 10, 10),
(10, 12,  8,  8),
(11, 18, 12, 12),
(11,  5,  4,  4),
(12, 15,  3,  3),
(12, 13, 10, 10),
(13, 17,  3,  0),
(13, 10,  5,  0),
(14, 15,  2,  0),
(14, 14, 20,  0),
(15,  7, 12,  0),
(15, 20, 60,  0),
(16,  1, 15,  0),
(16,  3, 40,  0),
(17,  9, 10,  0),
(17, 16, 15,  0),
(18, 13,  6,  0),
(18, 20, 20,  0),
(19, 12, 20,  0),
(19, 18, 25,  0),
(20, 11, 10,  0),
(20,  6, 12,  0);
GO

/* ---------- Row-count check: every line should show 20 or more ---------- */
SELECT 'CELESTIAL_BODY' AS Tbl, COUNT(*) AS Total FROM CELESTIAL_BODY UNION ALL
SELECT 'ASTRONAUT',               COUNT(*) FROM ASTRONAUT UNION ALL
SELECT 'ASTRONAUT_QUALIFICATION', COUNT(*) FROM ASTRONAUT_QUALIFICATION UNION ALL
SELECT 'SPACECRAFT',              COUNT(*) FROM SPACECRAFT UNION ALL
SELECT 'LAUNCHPAD',               COUNT(*) FROM LAUNCHPAD UNION ALL
SELECT 'OUTPOST',                 COUNT(*) FROM OUTPOST UNION ALL
SELECT 'HARVESTED_RESOURCE',      COUNT(*) FROM HARVESTED_RESOURCE UNION ALL
SELECT 'LIFE_SUPPORT_LOG',        COUNT(*) FROM LIFE_SUPPORT_LOG UNION ALL
SELECT 'EMERGENCY_PROTOCOL',      COUNT(*) FROM EMERGENCY_PROTOCOL UNION ALL
SELECT 'APPLIES_TO',              COUNT(*) FROM APPLIES_TO UNION ALL
SELECT 'MISSION',                 COUNT(*) FROM MISSION UNION ALL
SELECT 'ASSIGNED_TO',             COUNT(*) FROM ASSIGNED_TO UNION ALL
SELECT 'SUPPLY_MANIFEST',         COUNT(*) FROM SUPPLY_MANIFEST UNION ALL
SELECT 'CARGO_ITEM',              COUNT(*) FROM CARGO_ITEM UNION ALL
SELECT 'MANIFEST_CONTAINS',       COUNT(*) FROM MANIFEST_CONTAINS;
GO