-- =======================================================
-- HabitFlow - Daily Habit Tracker Database Setup Script
-- Database Name: HabitTrackerDB
-- =======================================================

-- 1. Create the Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'HabitTrackerDB')
BEGIN
    CREATE DATABASE HabitTrackerDB;
END
GO

USE HabitTrackerDB;
GO

-- 2. Create the Habits Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = N'Habits' AND type = 'U')
BEGIN
    CREATE TABLE Habits (
        HabitID INT IDENTITY(1,1) PRIMARY KEY,
        HabitName NVARCHAR(100) NOT NULL,
        Category NVARCHAR(50) NOT NULL,
        Priority NVARCHAR(20) NOT NULL,
        DailyGoal NVARCHAR(100) NOT NULL,
        ReminderTime NVARCHAR(20) NOT NULL,
        StartDate DATETIME NOT NULL,
        Notes NVARCHAR(MAX) NULL,
        Color NVARCHAR(20) NOT NULL,
        Status NVARCHAR(20) NOT NULL,
        Progress INT NOT NULL,
        CreatedDate DATETIME DEFAULT GETDATE()
    );
END
GO

-- 3. Insert Dummy Sample Data (Optional, for demo testing)
IF NOT EXISTS (SELECT 1 FROM Habits)
BEGIN
    INSERT INTO Habits (HabitName, Category, Priority, DailyGoal, ReminderTime, StartDate, Notes, Color, Status, Progress)
    VALUES 
    (N'Morning Meditation', N'Health & Fitness', N'High', N'10 Mins', N'07:00 AM', GETDATE(), N'Quiet contemplation and breathing exercises.', N'#3B82F6', N'Completed', 100),
    (N'Read WPF Documentation', N'Learning & Mind', N'Medium', N'5 Pages', N'08:30 PM', GETDATE(), N'Review layout grid and dependency properties.', N'#8B5CF6', N'Pending', 0),
    (N'Drink 8 Glasses Water', N'Health & Fitness', N'High', N'8 Glasses', N'09:00 PM', GETDATE(), N'Keep track of daily hydration levels.', N'#10B981', N'Completed', 100),
    (N'Save Weekly Budget', N'Finance', N'Low', N'1 Time', N'05:00 PM', GETDATE(), N'Deposit savings into the bank account.', N'#F59E0B', N'Pending', 0);
END
GO
