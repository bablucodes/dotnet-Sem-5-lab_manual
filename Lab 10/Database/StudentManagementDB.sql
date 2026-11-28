IF DB_ID(N'StudentManagementDB') IS NULL
BEGIN
    CREATE DATABASE StudentManagementDB;
END;
GO

USE StudentManagementDB;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        Course NVARCHAR(100) NOT NULL
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (Name, Email, Course)
    VALUES
        ('Bablu Kumar', 'bablu.kumar@example.com', 'B.Tech CE'),
        ('Aarav Sharma', 'aarav.sharma@example.com', 'B.Tech CSE'),
        ('Priya Singh', 'priya.singh@example.com', 'B.Tech IT');
END;
GO
