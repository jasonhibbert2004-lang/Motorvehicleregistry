/* =====================================================================
   Motor Vehicle Fitness System - database setup and seed script
   CIT4009 Group Project - Scenario 2

   What it does:
     1. Creates the FitnessDB database (if it doesn't exist)
     2. Drops and recreates the tables, so it is safe to run again
     3. Inserts the inspection stations, the 5 shared test vehicles
        and their certificates of fitness

   How to run (Visual Studio):
     SQL Server Object Explorer > right-click (localdb)\MSSQLLocalDB
     > New Query > paste this file > Execute (Ctrl+Shift+E)

   Design (3NF):
     InspectionStations - one row per station that issues certificates
     Vehicles           - one row per vehicle (chassis is unique)
     Certificates       - one row per certificate of fitness; a vehicle
                          gets a new certificate each year, so they are
                          kept in their own table.
   ===================================================================== */

IF DB_ID('FitnessDB') IS NULL
    CREATE DATABASE FitnessDB;
GO

USE FitnessDB;
GO

IF OBJECT_ID('dbo.Certificates', 'U')       IS NOT NULL DROP TABLE dbo.Certificates;
IF OBJECT_ID('dbo.Vehicles', 'U')           IS NOT NULL DROP TABLE dbo.Vehicles;
IF OBJECT_ID('dbo.InspectionStations', 'U') IS NOT NULL DROP TABLE dbo.InspectionStations;
GO

CREATE TABLE dbo.InspectionStations (
    StationId    INT IDENTITY(1,1) PRIMARY KEY,
    StationName  VARCHAR(100) NOT NULL UNIQUE,
    Parish       VARCHAR(30)  NOT NULL
);

CREATE TABLE dbo.Vehicles (
    VehicleId      INT IDENTITY(1,1) PRIMARY KEY,
    ChassisNumber  VARCHAR(17) NOT NULL UNIQUE,   -- 17-character VIN
    Make           VARCHAR(50) NOT NULL,
    Model          VARCHAR(50) NOT NULL,
    ModelYear      INT         NOT NULL
);

CREATE TABLE dbo.Certificates (
    CertificateId      INT IDENTITY(1,1) PRIMARY KEY,
    CertificateNumber  VARCHAR(20) NOT NULL UNIQUE,
    VehicleId          INT  NOT NULL REFERENCES dbo.Vehicles(VehicleId),
    StationId          INT  NOT NULL REFERENCES dbo.InspectionStations(StationId),
    IssueDate          DATE NOT NULL,
    ExpiryDate         DATE NOT NULL,
    CONSTRAINT CK_Certificates_Dates CHECK (ExpiryDate > IssueDate)
);
GO

INSERT INTO dbo.InspectionStations (StationName, Parish) VALUES
    ('Kingston Inspection Depot',     'Kingston'),
    ('Spanish Town Inspection Depot', 'St. Catherine'),
    ('Montego Bay Inspection Depot',  'St. James');

/* The 5 shared test vehicles (same chassis numbers as TAJ and Insurance). */
INSERT INTO dbo.Vehicles (ChassisNumber, Make, Model, ModelYear) VALUES
    ('JTDBR32E720045671', 'Toyota', 'Corolla', 2018),   -- 1: fitness valid
    ('JTDBR32E720045672', 'Honda',  'Fit',     2016),   -- 2: fitness valid
    ('JTDBR32E720045673', 'Nissan', 'Note',    2019),   -- 3: fitness expired
    ('JTDBR32E720045674', 'Suzuki', 'Swift',   2015),   -- 4: fitness expired
    ('JTDBR32E720045675', 'Mazda',  'Demio',   2017);   -- 5: fitness valid

INSERT INTO dbo.Certificates (CertificateNumber, VehicleId, StationId, IssueDate, ExpiryDate) VALUES
    -- Vehicle 1 has an old certificate AND a current one: the service must pick the latest
    ('FT-2024-11204', 1, 1, '2024-04-15', '2025-04-15'),
    ('FT-2026-55821', 1, 1, '2026-04-15', '2027-04-15'),
    ('FT-2026-55907', 2, 2, '2026-04-15', '2027-04-15'),
    ('FT-2024-30112', 3, 3, '2024-05-10', '2025-05-10'),
    ('FT-2024-30245', 4, 1, '2024-05-10', '2025-05-10'),
    ('FT-2026-56014', 5, 2, '2026-04-15', '2027-04-15');
GO

-- Quick check: one row per vehicle with its latest certificate
SELECT v.ChassisNumber, c.CertificateNumber, s.StationName, c.ExpiryDate
FROM dbo.Vehicles v
JOIN dbo.Certificates c ON c.VehicleId = v.VehicleId
JOIN dbo.InspectionStations s ON s.StationId = c.StationId
WHERE c.ExpiryDate = (SELECT MAX(c2.ExpiryDate) FROM dbo.Certificates c2 WHERE c2.VehicleId = v.VehicleId)
ORDER BY v.VehicleId;
GO
