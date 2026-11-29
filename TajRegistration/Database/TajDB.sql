/* =====================================================================
   TAJ Motor Vehicle Registration System - database setup and seed script
   CIT4009 Group Project - Scenario 2

   What it does:
     1. Creates the TajDB database (if it doesn't exist)
     2. Drops and recreates the tables, so it is safe to run again
        (this also resets any renewals/links made while testing)
     3. Inserts demo users, the 5 shared test vehicles and their registrations

   How to run (Visual Studio):
     SQL Server Object Explorer > right-click (localdb)\MSSQLLocalDB
     > New Query > paste this file > Execute (Ctrl+Shift+E)

   Design (3NF):
     Users          - one row per person with an online profile
     Vehicles       - one row per vehicle (plate and chassis are unique)
     Registrations  - one per vehicle; UserId is NULL until a user links it
     Renewals       - one row per online renewal (history); the period and
                      dates belong to the renewal, not the registration
   ===================================================================== */

IF DB_ID('TajDB') IS NULL
    CREATE DATABASE TajDB;
GO

USE TajDB;
GO

IF OBJECT_ID('dbo.Renewals', 'U')      IS NOT NULL DROP TABLE dbo.Renewals;
IF OBJECT_ID('dbo.Registrations', 'U') IS NOT NULL DROP TABLE dbo.Registrations;
IF OBJECT_ID('dbo.Vehicles', 'U')      IS NOT NULL DROP TABLE dbo.Vehicles;
IF OBJECT_ID('dbo.Users', 'U')         IS NOT NULL DROP TABLE dbo.Users;
GO

CREATE TABLE dbo.Users (
    UserId        INT IDENTITY(1,1) PRIMARY KEY,
    FullName      VARCHAR(100) NOT NULL,
    Email         VARCHAR(100) NOT NULL UNIQUE,
    TRN           CHAR(9)      NOT NULL UNIQUE,   -- Taxpayer Registration Number
    PasswordHash  VARCHAR(200) NOT NULL,          -- ASP.NET Identity PBKDF2 hash, never the plain password
    CreatedOn     DATETIME2    NOT NULL DEFAULT SYSDATETIME()
);

CREATE TABLE dbo.Vehicles (
    VehicleId      INT IDENTITY(1,1) PRIMARY KEY,
    PlateNumber    VARCHAR(10) NOT NULL UNIQUE,   -- stored like '1234 AB'
    ChassisNumber  VARCHAR(17) NOT NULL UNIQUE,   -- 17-character VIN
    Make           VARCHAR(50) NOT NULL,
    Model          VARCHAR(50) NOT NULL,
    ModelYear      INT         NOT NULL,
    Colour         VARCHAR(30) NOT NULL
);

CREATE TABLE dbo.Registrations (
    RegistrationId      INT IDENTITY(1,1) PRIMARY KEY,
    RegistrationNumber  VARCHAR(12) NOT NULL UNIQUE,
    VehicleId           INT  NOT NULL UNIQUE REFERENCES dbo.Vehicles(VehicleId),
    UserId              INT  NULL REFERENCES dbo.Users(UserId),   -- NULL = not linked to a profile yet
    ExpiryDate          DATE NOT NULL
);

CREATE TABLE dbo.Renewals (
    RenewalId       INT IDENTITY(1,1) PRIMARY KEY,
    RegistrationId  INT  NOT NULL REFERENCES dbo.Registrations(RegistrationId),
    PeriodMonths    INT  NOT NULL CHECK (PeriodMonths IN (6, 12)),
    PreviousExpiry  DATE NOT NULL,
    NewExpiry       DATE NOT NULL,
    RenewedOn       DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO

/* Demo accounts - both passwords are Demo@123 */
INSERT INTO dbo.Users (FullName, Email, TRN, PasswordHash) VALUES
    ('Demo User',     'demo@taj.gov.jm',   '123456789', 'AQAAAAIAAYagAAAAELHw2ND7K22ydMGAPrmW1zdd7OOVSFcUf0e+NHWEk5owMnss9Ah9ZHuRGyyf03L9Cw=='),
    ('Second Tester', 'tester@taj.gov.jm', '987654321', 'AQAAAAIAAYagAAAAECMAkAFEgpFbyDGesuOk8GrONjm9zMWON0z/W35ocCx7c0m9SeuWEmn0RSQz2rPrFw==');

/* The 5 shared test vehicles (same plates/chassis as the Insurance and Fitness databases)
   plus vehicle 6, which belongs to the second tester (tests "linked to another profile"). */
INSERT INTO dbo.Vehicles (PlateNumber, ChassisNumber, Make, Model, ModelYear, Colour) VALUES
    ('1234 AB', 'JTDBR32E720045671', 'Toyota', 'Corolla', 2018, 'Silver'),   -- 1: insurance OK, fitness OK  -> renews
    ('5678 CD', 'JTDBR32E720045672', 'Honda',  'Fit',     2016, 'Blue'),     -- 2: insurance EXPIRED         -> blocked
    ('9012 EF', 'JTDBR32E720045673', 'Nissan', 'Note',    2019, 'White'),    -- 3: fitness EXPIRED           -> blocked
    ('3456 GH', 'JTDBR32E720045674', 'Suzuki', 'Swift',   2015, 'Red'),      -- 4: both EXPIRED              -> blocked
    ('7890 JK', 'JTDBR32E720045675', 'Mazda',  'Demio',   2017, 'Grey'),     -- 5: no insurance record       -> blocked
    ('2468 KL', 'JTDBR32E720045676', 'Kia',    'Rio',     2020, 'Black');    -- 6: linked to Second Tester

INSERT INTO dbo.Registrations (RegistrationNumber, VehicleId, UserId, ExpiryDate) VALUES
    ('REG-100001', 1, 1,    '2026-12-15'),   -- on Demo User's profile
    ('REG-100002', 2, 1,    '2026-10-31'),   -- on Demo User's profile (already expired)
    ('REG-100003', 3, NULL, '2027-02-28'),   -- not linked: use these to test "Link a Registration"
    ('REG-100004', 4, NULL, '2026-11-30'),
    ('REG-100005', 5, NULL, '2027-03-15'),
    ('REG-100006', 6, 2,    '2027-05-01');   -- on Second Tester's profile
GO

-- Quick check
SELECT r.RegistrationNumber, v.PlateNumber, v.ChassisNumber, r.ExpiryDate, u.Email AS LinkedTo
FROM dbo.Registrations r
JOIN dbo.Vehicles v ON v.VehicleId = r.VehicleId
LEFT JOIN dbo.Users u ON u.UserId = r.UserId
ORDER BY r.RegistrationId;
GO
