-- One-time change (SQL Server): Schema2.TApplicationlog_1.AppId becomes a plain INT primary key
-- (no IDENTITY), because its value now always comes from Schema1.TApplicationlog.AppId.
-- Existing rows are kept. Run as an admin in SSMS, on MultiDB.

USE MultiDB;
GO

BEGIN TRANSACTION;

CREATE TABLE Schema2.TApplicationlog_1_new (
    AppId INT           NOT NULL,
    Name  NVARCHAR(MAX) NULL,
    CONSTRAINT PK_Schema2_TApplicationlog_1_new PRIMARY KEY (AppId)
);

INSERT INTO Schema2.TApplicationlog_1_new (AppId, Name)
SELECT AppId, Name FROM Schema2.TApplicationlog_1;

DROP TABLE Schema2.TApplicationlog_1;

EXEC sp_rename 'Schema2.TApplicationlog_1_new', 'TApplicationlog_1';
EXEC sp_rename 'Schema2.PK_Schema2_TApplicationlog_1_new', 'PK_Schema2_TApplicationlog_1', 'OBJECT';

COMMIT TRANSACTION;
GO

-- The table is still owned by User2 through Schema2, so User2's rights are unchanged.

-- Equivalent table definitions on other databases (AppId in Schema2 is a plain INT, no identity):
--   PostgreSQL : CREATE TABLE "Schema2"."TApplicationlog_1" ("AppId" integer PRIMARY KEY, "Name" text);
--   Oracle     : CREATE TABLE "SCHEMA2"."TApplicationlog_1" ("AppId" NUMBER(10) PRIMARY KEY, "Name" NCLOB);
--                (EF quotes names, so they are case-sensitive; an Oracle user created as Schema2 is SCHEMA2,
--                 so set DbSchemas:Schema2Db = "SCHEMA2")
--   MySQL      : CREATE TABLE TApplicationlog_1 (AppId INT PRIMARY KEY, Name LONGTEXT);  -- in the Schema2 database
