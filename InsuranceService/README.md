# Motor Vehicle Insurance System (Member 3)

Web service that lets the TAJ registration site check whether a vehicle's insurance is up to date, by **licence plate OR chassis number**.

ASP.NET Core Web API (.NET 10) · SQL Server LocalDB · ADO.NET · HTTPS on port **5002**

---

## Setup (about 5 minutes)

1. **Create the database.** In Visual Studio: *View > SQL Server Object Explorer* → right-click `(localdb)\MSSQLLocalDB` → *New Query* → paste `Database/InsuranceDB.sql` → *Execute* (Ctrl+Shift+E). The last result should show 4 vehicles.
2. **Open the project.** *File > Open > Project/Solution* → `MotorVehicleRegistration.slnx` (or `InsuranceService.csproj` on its own). Visual Studio downloads the SQL Server package by itself.
3. **Run it** (green ▶ button, `https` profile). The browser opens the result for plate 1234 AB. If asked to trust the development HTTPS certificate, click *Yes*.
4. **Test every case.** Open `InsuranceService.http` and click *Send request* above each line.

---

## The service (send this to Member 2)

```
GET https://localhost:5002/api/insurance/status?plate=1234AB
GET https://localhost:5002/api/insurance/status?chassis=JTDBR32E720045671
```

Plates work with or without the space ("1234AB" or "1234 AB"), and upper or lower case.

| Result | HTTP code | Body |
|---|---|---|
| Found, valid | 200 | `{"found":true,"plateNumber":"1234 AB","chassisNumber":"JTDBR32E720045671","policyNumber":"IGI-2025-00482","insurer":"Island General Insurance","expiryDate":"2027-06-30","isValid":true,"message":"Insurance is valid until 30 Jun 2027."}` |
| Found, expired | 200 | same fields, `"isValid":false`, `"message":"Insurance expired on 1 Aug 2025."` |
| No record | 404 | `{"found":false,"message":"No insurance record was found for this vehicle."}` |
| Nothing sent | 400 | `{"found":false,"message":"Provide a licence plate number or a chassis number."}` |
| Database down | 503 | `{"found":false,"message":"The insurance service could not reach its database. Please try again later."}` |

**Every response has a `message` the TAJ site can show the user directly.** Renewal should only go ahead when the status is 200 **and** `isValid` is `true`.

Calling it from the TAJ site (C#):

```csharp
var http = new HttpClient();
var response = await http.GetAsync($"https://localhost:5002/api/insurance/status?plate={Uri.EscapeDataString(plate)}");
var result = await response.Content.ReadFromJsonAsync<InsuranceResult>();
bool insuranceOk = response.IsSuccessStatusCode && result?.IsValid == true;
// if (!insuranceOk) show result?.Message to the user
// (wrap in try/catch for HttpRequestException in case the service isn't running)

public class InsuranceResult { public bool Found { get; set; } public bool? IsValid { get; set; } public string? ExpiryDate { get; set; } public string Message { get; set; } = ""; }
```

---

## Test vehicles

| # | Plate | Chassis | Insurance | Expected |
|---|---|---|---|---|
| 1 | 1234 AB | JTDBR32E720045671 | expires 2027-06-30 | valid (also has an old 2025 policy; the latest one is used) |
| 2 | 5678 CD | JTDBR32E720045672 | expired 2025-08-01 | expired |
| 3 | 9012 EF | JTDBR32E720045673 | expires 2027-06-30 | valid |
| 4 | 3456 GH | JTDBR32E720045674 | expired 2025-08-01 | expired |
| 5 | 7890 JK | JTDBR32E720045675 | not in database | 404 not found |

---

## How it works (for the demo)

| File | What it does |
|---|---|
| `Database/InsuranceDB.sql` | Creates InsuranceDB: **Insurers**, **Vehicles**, **Policies** (3NF: a vehicle can have many policies over time, so policies are their own table). Safe to run again. |
| `Controllers/InsuranceController.cs` | The web service. Cleans the input, returns 400 if nothing was sent, asks the repository for the latest policy, returns 404 if none, otherwise works out **valid = expiry date is today or later** and builds the message. Catches database errors and returns 503. |
| `Data/InsuranceRepository.cs` | ADO.NET: `SqlConnection` + `SqlCommand` with **parameters** (prevents SQL injection) + `SqlDataReader`. `TOP 1 … ORDER BY ExpiryDate DESC` picks the most recent policy. |
| `Data/IInsuranceRepository.cs` | Interface, so the controller doesn't depend on the database code directly. |
| `Models/InsuranceStatusResponse.cs` | The JSON shape sent back. |
| `Program.cs` | Starts the app: HTTPS redirect, error handler that never shows a stack trace, CORS for GET, routes. |
| `appsettings.json` | Connection string to `(localdb)\MSSQLLocalDB`, database `InsuranceDB`. |
| `Properties/launchSettings.json` | Runs on https://localhost:5002. |

**Assumptions:** insurance is "up to date" if its expiry date is today or later. If both plate and chassis are sent, they must belong to the same vehicle.
