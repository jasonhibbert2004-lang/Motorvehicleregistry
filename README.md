# Motorvehicleregistry
CIT4009 Group 4 – Scenario 2 Motor Vehicle Registration
# Motor Vehicle Registration – CIT4009 Group 4 (Scenario 2)

A service-oriented system for renewing motor vehicle registrations. Renewal is only allowed when the vehicle has valid insurance and a valid fitness certificate.

## Architecture

Three separate systems, each with its own database. They communicate only through HTTPS web services.

| System | Folder | Port | Database |
| --- | --- | --- | --- |
| TAJ website | `TajRegistration/` | 5001 | TajDB |
| Insurance service | `InsuranceService/` | 5002 | InsuranceDB |
| Fitness service | `FitnessService/` | 5003 | FitnessDB |

The website never reads calls the web services for the fitness service and insurance service directly during renewal.

## Requirements

- Windows with Visual Studio (2022 or later)
- .NET 10 SDK
- SQL Server LocalDB (included with Visual Studio)

## How to run

1. Run `setup-databases.cmd` to create the three databases with test data.
2. Open `MotorVehicleRegistration.slnx` in Visual Studio.
3. Choose **Run all three** and press Start.
4. Open https://localhost:5001.

## Test accounts

Both accounts use the password `Demo@123`.

- `demo@taj.gov.jm`
- `tester@taj.gov.jm`

## Branches

- `Full-version`: the complete, integrated version. Run this one.
- `main`: each member's submitted work (Insurance service, website branch, Fitness branch).

## Contributions

| Member | Contribution |
| --- | --- |
| Jason Hibbert (2106326) | Insurance service; integrated version (website, Fitness service, databases, scripts) |
| Andre Bedward (2202852) | Website branch (login, dashboard, vehicles, link) |
| Obberlee Sutton (1903478) | Fitness service branch |
| Trev-Ann | No contribution submitted |

## Documentation

Solution Design Document, Implementation Instructions and the functional test run-through are submitted separately.
