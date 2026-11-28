/* =====================================================================
   Motor Vehicle Insurance System - database setup and seed script
   CIT4009 Group Project - Scenario 2 (Member 3)

   What it does:
     1. Creates the InsuranceDB database (if it doesn't exist)
     2. Drops and recreates the tables, so it is safe to run again
     3. Inserts the insurers, the 5 shared test vehicles and their policies

   How to run (Visual Studio):
     SQL Server Object Explorer > right-click (localdb)\MSSQLLocalDB
     > New Query > paste this file > Execute (Ctrl+Shift+E)

   Design (3NF):
     Insurers  - one row per insurance company
     Vehicles  - one row per vehicle (plate and chassis are unique)
     Policies  - one row per policy; links a vehicle to an insurer.
                 A vehicle can have many policies over time (history),
                 so policy details are kept out of the Vehicles table.
   ===================================================================== */

IF DB_ID('InsuranceDB') IS NULL
    CREATE DATABASE InsuranceDB;
GO

USE InsuranceDB;
GO

-- Drop in child-to-parent order so the foreign keys don't block it
IF OBJECT_ID('dbo.Policies', 'U') IS NOT NULL DROP TABLE dbo.Policies;
IF OBJECT_ID('dbo.Vehicles', 'U') IS NOT NULL DROP TABLE dbo.Vehicles;
IF OBJECT_ID('dbo.Insurers', 'U') IS NOT NULL DROP TABLE dbo.Insurers;
GO

CREATE TABLE dbo.Insurers (
    InsurerId    INT IDENTITY(1,1) PRIMARY KEY,
    InsurerName  VARCHAR(100) NOT NULL UNIQUE,
    Phone        VARCHAR(20)  NULL
);

CREATE TABLE dbo.Vehicles (
    VehicleId      INT IDENTITY(1,1) PRIMARY KEY,
    PlateNumber    VARCHAR(10) NOT NULL UNIQUE,   -- stored like '1234 AB'
    ChassisNumber  VARCHAR(17) NOT NULL UNIQUE,   -- 17-character VIN
    Make           VARCHAR(50) NOT NULL,
    Model          VARCHAR(50) NOT NULL,
    ModelYear      INT         NOT NULL
);

CREATE TABLE dbo.Policies (
    PolicyId      INT IDENTITY(1,1) PRIMARY KEY,
    PolicyNumber  VARCHAR(20) NOT NULL UNIQUE,
    VehicleId     INT  NOT NULL REFERENCES dbo.Vehicles(VehicleId),
    InsurerId     INT  NOT NULL REFERENCES dbo.Insurers(InsurerId),
    StartDate     DATE NOT NULL,
    ExpiryDate    DATE NOT NULL,
    CONSTRAINT CK_Policies_Dates CHECK (ExpiryDate > StartDate)
);
GO

INSERT INTO dbo.Insurers (InsurerName, Phone) VALUES
    ('Island General Insurance',  '876-555-0101'),
    ('Caribbean Motor Insurance', '876-555-0102'),
    ('Blue Mountain Assurance',   '876-555-0103');

/* The 5 shared test vehicles. The TAJ and Fitness databases use the
   SAME plates and chassis numbers, so renewal can be tested end to end.
   Vehicle 5 (7890 JK) is deliberately NOT in this database:
   it tests the "no insurance record" case. */
INSERT INTO dbo.Vehicles (PlateNumber, ChassisNumber, Make, Model, ModelYear) VALUES
    ('1234 AB', 'JTDBR32E720045671', 'Toyota', 'Corolla', 2018),   -- 1: insurance valid
    ('5678 CD', 'JTDBR32E720045672', 'Honda',  'Fit',     2016),   -- 2: insurance expired
    ('9012 EF', 'JTDBR32E720045673', 'Nissan', 'Note',    2019),   -- 3: insurance valid
    ('3456 GH', 'JTDBR32E720045674', 'Suzuki', 'Swift',   2015);   -- 4: insurance expired

INSERT INTO dbo.Policies (PolicyNumber, VehicleId, InsurerId, StartDate, ExpiryDate) VALUES
    -- Vehicle 1 has an old policy AND a current one: the service must pick the latest
    ('IGI-2024-00117', 1, 1, '2024-06-30', '2025-06-30'),
    ('IGI-2025-00482', 1, 1, '2026-06-30', '2027-06-30'),
    ('CMI-2024-00931', 2, 2, '2024-08-01', '2025-08-01'),
    ('BMA-2026-00215', 3, 3, '2026-06-30', '2027-06-30'),
    ('CMI-2024-01077', 4, 2, '2024-08-01', '2025-08-01');
GO

-- Quick check: one row per vehicle with its latest policy
SELECT v.PlateNumber, v.ChassisNumber, p.PolicyNumber, i.InsurerName, p.ExpiryDate
FROM dbo.Vehicles v
JOIN dbo.Policies p ON p.VehicleId = v.VehicleId
JOIN dbo.Insurers i ON i.InsurerId = p.InsurerId
WHERE p.ExpiryDate = (SELECT MAX(p2.ExpiryDate) FROM dbo.Policies p2 WHERE p2.VehicleId = v.VehicleId)
ORDER BY v.VehicleId;
GO
