-- Create Database
CREATE DATABASE TaskTrackerDB;
GO

USE TaskTrackerDB;
GO

-- Create Tasks Table
CREATE TABLE Tasks (
    TaskId INT PRIMARY KEY IDENTITY(1,1),
    Title VARCHAR(150) NOT NULL,
    Description VARCHAR(500),
    DueDate DATE,
    IsCompleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- Sample Data
INSERT INTO Tasks (Title, Description, DueDate, IsCompleted) 
VALUES 
('Complete Project Documentation', 'Prepare notes for interview and resume', '2026-12-01', 0),
('Buy Groceries', 'Milk, bread and fruits', '2026-11-28', 1),
('Submit College Assignment', 'ASP.NET practical file submission', '2026-11-25', 0);
GO
