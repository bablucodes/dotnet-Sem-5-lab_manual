# Lab 11 - Smart Campus Service Portal

Experiment 11 demonstrates MVC, SQL Server database access, and REST API integration.

## Student Details
- Name: Bablu Kumar
- Enrollment: 92400103254
- Class: 5EC-4
- Batch: A

## Features
- Create campus service requests
- View all requests
- Update request status
- Get and create requests through REST API
- Swagger API documentation

## Database Setup
Run `Database/SmartCampusDB.sql` using SQL Server LocalDB or SQLCMD:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -i "Database\SmartCampusDB.sql"
```

## Run
```powershell
dotnet run
```

MVC: `/ServiceRequest`
Swagger: `/swagger`
API: `/api/ServiceApi`
