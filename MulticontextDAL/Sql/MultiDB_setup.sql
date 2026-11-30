-- Run as sysadmin (e.g. sa / Windows admin) in SSMS.

CREATE DATABASE MultiDB;
GO

-- Logins are server-level (master)
USE master;
GO
CREATE LOGIN User1Login WITH PASSWORD = 'StrongPass@123', CHECK_POLICY = ON;
CREATE LOGIN User2Login WITH PASSWORD = 'StrongPass@456', CHECK_POLICY = ON;
GO

-- Users, schemas and tables live inside MultiDB
USE MultiDB;
GO
CREATE USER User1 FOR LOGIN User1Login WITH DEFAULT_SCHEMA = Schema1;
CREATE USER User2 FOR LOGIN User2Login WITH DEFAULT_SCHEMA = Schema2;
GO

CREATE SCHEMA Schema1 AUTHORIZATION User1;
GO
CREATE SCHEMA Schema2 AUTHORIZATION User2;
GO

CREATE TABLE Schema1.TApplicationlog (
    AppId INT IDENTITY(1,1) NOT NULL,
    Name  NVARCHAR(MAX) NULL,
    CONSTRAINT PK_Schema1_TApplicationlog PRIMARY KEY (AppId)
);

CREATE TABLE Schema2.TApplicationlog1 (
    AppId INT IDENTITY(1,1) NOT NULL,
    Name  NVARCHAR(MAX) NULL,
    CONSTRAINT PK_Schema2_TApplicationlog1 PRIMARY KEY (AppId)   -- was PK_Schema1_..., renamed
);
GO

-- Schema owners already have SELECT/INSERT/UPDATE/DELETE on their own schema.
-- User1 cannot see Schema2 and User2 cannot see Schema1 (isolation).

-- Quick check, logged in as each user:
-- EXECUTE AS USER = 'User1'; SELECT * FROM TApplicationlog;  REVERT;   -- works
-- EXECUTE AS USER = 'User1'; SELECT * FROM Schema2.TApplicationlog1; REVERT; -- permission denied (expected)
