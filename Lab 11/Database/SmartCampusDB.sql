IF DB_ID('SmartCampusDB') IS NULL
    CREATE DATABASE SmartCampusDB;
GO

USE SmartCampusDB;
GO

IF OBJECT_ID('dbo.ServiceRequests', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ServiceRequests
    (
        RequestId INT IDENTITY(1,1) PRIMARY KEY,
        StudentName NVARCHAR(100) NOT NULL,
        Department NVARCHAR(100) NOT NULL,
        ServiceType NVARCHAR(100) NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,
        Priority NVARCHAR(20) NOT NULL,
        Status NVARCHAR(20) NOT NULL,
        RequestDate DATETIME NOT NULL DEFAULT GETDATE()
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.ServiceRequests)
BEGIN
    INSERT INTO dbo.ServiceRequests
        (StudentName, Department, ServiceType, Description, Priority, Status)
    VALUES
        ('Bablu Kumar', 'Computer Engineering', 'IT Support',
         'Laptop cannot connect to the campus Wi-Fi.', 'High', 'Pending');
END;
GO
