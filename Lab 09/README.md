# .NET Technologies Lab - Experiment 9

## Aim

Create a Placement Dashboard using data controls and reporting.

## Student

- Name: Bablu Kumar
- Enrollment number: 92400103254
- Class: 5EC-4
- Batch: A

## Features

- Placement summary cards
- Company and placement-status filtering
- Student placement data table
- Printable placement report

The current implementation uses an in-memory data source for a complete,
self-contained demo. It can be replaced with SQL Server data access by
implementing `StudentDataAccess.GetAllStudents()` through `SqlConnection`
and `SqlDataAdapter`, matching the manual's data-access design.

## Run

From this directory, run:

```text
dotnet run
```

Open the dashboard URL printed by the terminal.
