# .NET Technologies Lab - Experiment 8

## Aim

Develop an Inventory Management Module using ADO.NET and CRUD operations.

## Student

- Name: Bablu Kumar
- Enrollment number: 92400103254
- Class: 5EC-4
- Batch: A

## Requirements

- .NET 10 SDK
- SQL Server LocalDB

## Database setup

Open `Database\InventoryDB.sql` in SQL Server Management Studio and execute it.
The script creates the `InventoryDB` database and its `InventoryItems` table.
The default connection string is in `appsettings.json` and uses
`(localdb)\MSSQLLocalDB`; edit it if your SQL Server instance is different.

## Run

From this directory, run:

```text
dotnet run
```

The application opens on the inventory list. Use **Add Product**, **Edit**, and
**Delete** to perform CRUD operations.
