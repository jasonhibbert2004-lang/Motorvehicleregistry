/* =====================================================================
   CIT4009 Group 4 - Scenario 2: Motor Vehicle Registration
   Main (TAJ) database - create tables and seed test data

   Run in Visual Studio:
     SQL Server Object Explorer > right-click (localdb)\MSSQLLocalDB
     > New Query > paste this file > Execute (Ctrl+Shift+E)

   Safe to run again: it drops and recreates the tables.

   Tables (3NF):
     Users          - people with an online profile
     Vehicles       - one row per vehicle (plate and chassis are unique)
     Registrations  - one per vehicle; UserId is NULL until a user links it
     Renewals       - history of every online renewal

   Connection string:
     Server=(localdb)\MSSQLLocalDB;Database=MotorVehicleRegistrationDB;Trusted_Connection=True;TrustServerCertificate=True;
   ===================================================================== */

IF DB_ID('MotorVehicleRegistrationDB') IS NULL
    CREATE DATABASE MotorVehicleRegistrationDB;
GO

USE MotorVehicleRegistrationDB;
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
    TRN           CHAR(9)      NOT NULL UNIQUE,
    PasswordHash  VARCHAR(200) NOT NULL
);

CREATE TABLE dbo.Vehicles (
    VehicleId      INT IDENTITY(1,1) PRIMARY KEY,
    PlateNumber    VARCHAR(10) NOT NULL UNIQUE,   -- e.g. '1234 AB'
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
    UserId              INT  NULL REFERENCES dbo.Users(UserId),   -- NULL = not linked yet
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

/* Test user - password is Demo@123 (stored as an ASP.NET Identity hash,
   check it with PasswordHasher<T>.VerifyHashedPassword) */
INSERT INTO dbo.Users (FullName, Email, TRN, PasswordHash) VALUES
    ('Demo User', 'demo@taj.gov.jm', '123456789',
     'AQAAAAIAAYagAAAAELHw2ND7K22ydMGAPrmW1zdd7OOVSFcUf0e+NHWEk5owMnss9Ah9ZHuRGyyf03L9Cw==');

/* The 5 shared test vehicles - same plates and chassis numbers as the
   Insurance and Fitness databases */
INSERT INTO dbo.Vehicles (PlateNumber, ChassisNumber, Make, Model, ModelYear, Colour) VALUES
    ('1234 AB', 'JTDBR32E720045671', 'Toyota', 'Corolla', 2018, 'Silver'),
    ('5678 CD', 'JTDBR32E720045672', 'Honda',  'Fit',     2016, 'Blue'),
    ('9012 EF', 'JTDBR32E720045673', 'Nissan', 'Note',    2019, 'White'),
    ('3456 GH', 'JTDBR32E720045674', 'Suzuki', 'Swift',   2015, 'Red'),
    ('7890 JK', 'JTDBR32E720045675', 'Mazda',  'Demio',   2017, 'Grey');

/* Vehicles 1 and 2 start on the demo user's profile; 3-5 are unlinked
   so "Link a Registration" can be tested */
INSERT INTO dbo.Registrations (RegistrationNumber, VehicleId, UserId, ExpiryDate) VALUES
    ('REG-100001', 1, 1,    '2026-12-15'),
    ('REG-100002', 2, 1,    '2026-10-31'),
    ('REG-100003', 3, NULL, '2027-02-28'),
    ('REG-100004', 4, NULL, '2026-11-30'),
    ('REG-100005', 5, NULL, '2027-03-15');
GO

SELECT r.RegistrationNumber, v.PlateNumber, r.ExpiryDate, u.Email AS LinkedTo
FROM dbo.Registrations r
JOIN dbo.Vehicles v ON v.VehicleId = r.VehicleId
LEFT JOIN dbo.Users u ON u.UserId = r.UserId;
GO
