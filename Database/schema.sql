-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'Customer_Support')
BEGIN
    CREATE DATABASE Customer_Support;
END
GO

USE Customer_Support;
GO

-- Users Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE Users (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Password NVARCHAR(255) NOT NULL,
        Role NVARCHAR(20) NOT NULL CHECK (Role IN ('User', 'Admin'))
    );
END

-- Tickets Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Tickets]') AND type in (N'U'))
BEGIN
    CREATE TABLE Tickets (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Subject NVARCHAR(255) NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,
        Priority NVARCHAR(20) NOT NULL CHECK (Priority IN ('Low', 'Medium', 'High')),
        Status NVARCHAR(20) DEFAULT 'Open' CHECK (Status IN ('Open', 'Assigned', 'Resolved', 'Closed')),
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UserId INT,
        AssignedToId INT NULL,
        FOREIGN KEY (UserId) REFERENCES Users(Id),
        FOREIGN KEY (AssignedToId) REFERENCES Users(Id)
    );
END

-- Comments Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Comments]') AND type in (N'U'))
BEGIN
    CREATE TABLE Comments (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        TicketId INT,
        UserId INT,
        Content NVARCHAR(MAX) NOT NULL,
        IsInternal BIT DEFAULT 0,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        FOREIGN KEY (TicketId) REFERENCES Tickets(Id),
        FOREIGN KEY (UserId) REFERENCES Users(Id)
    );
END

-- Initial Data
IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (Username, Password, Role) VALUES ('admin', 'admin123', 'Admin');
END

IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'user1')
BEGIN
    INSERT INTO Users (Username, Password, Role) VALUES ('user1', 'user123', 'User');
END
