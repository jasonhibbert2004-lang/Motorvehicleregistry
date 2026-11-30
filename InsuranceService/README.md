# Motor Vehicle Insurance System (Member 3)

Web service that lets the TAJ registration site check whether a vehicle's insurance is up to date, by **licence plate OR chassis number**.

ASP.NET Core Web API (.NET 10) · SQL Server LocalDB · ADO.NET · HTTPS on port **5002**


## Test vehicles

| # | Plate | Chassis | Insurance | Expected |
|---|---|---|---|---|
| 1 | 1234 AB | JTDBR32E720045671 | expires 2027-06-30 | valid (also has an old 2025 policy; the latest one is used) |
| 2 | 5678 CD | JTDBR32E720045672 | expired 2025-08-01 | expired |
| 3 | 9012 EF | JTDBR32E720045673 | expires 2027-06-30 | valid |
| 4 | 3456 GH | JTDBR32E720045674 | expired 2025-08-01 | expired |
| 5 | 7890 JK | JTDBR32E720045675 | not in database | 404 not found |

---

**Assumptions:** insurance is "up to date" if its expiry date is today or later. If both plate and chassis are sent, they must belong to the same vehicle.
