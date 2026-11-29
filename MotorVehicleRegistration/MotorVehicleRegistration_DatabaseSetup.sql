
-- Store the vehicles available for registration linking.
CREATE TABLE dbo.Vehicles
(
    VehicleId INT IDENTITY(1,1) PRIMARY KEY,
    RegistrationNumber NVARCHAR(15) NOT NULL UNIQUE,
    ChassisNumber NVARCHAR(17) NOT NULL UNIQUE,
    Make NVARCHAR(50) NOT NULL,
    Model NVARCHAR(50) NOT NULL,
    ModelYear INT NOT NULL,
    RegistrationExpiryDate DATE NOT NULL
);

-- Connect vehicles to the accounts that link them.
CREATE TABLE dbo.UserVehicles
(
    UserId NVARCHAR(128) NOT NULL,
    VehicleId INT NOT NULL,
    LinkedDate DATETIME NOT NULL DEFAULT GETDATE(),

    PRIMARY KEY (UserId, VehicleId),

    FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id),
    FOREIGN KEY (VehicleId) REFERENCES dbo.Vehicles(VehicleId)
);

-- Add sample vehicles for testing.
INSERT INTO dbo.Vehicles
(RegistrationNumber, ChassisNumber, Make, Model, ModelYear, RegistrationExpiryDate)
VALUES
('1234 AB', 'JTDBR32E720045671', 'Toyota', 'Corolla', 2018, '2027-06-30'),
('5678 CD', 'JTDBR32E720045672', 'Honda', 'Fit', 2016, '2027-02-15'),
('9012 EF', 'JTDBR32E720045673', 'Nissan', 'Note', 2019, '2027-08-20'),
('3456 GH', 'JTDBR32E720045674', 'Suzuki', 'Swift', 2015, '2027-04-10'),
('7890 JK', 'JTDBR32E720045675', 'Toyota', 'Vitz', 2017, '2027-09-15');

-- Confirm the vehicles were added.
SELECT * FROM dbo.Vehicles;
