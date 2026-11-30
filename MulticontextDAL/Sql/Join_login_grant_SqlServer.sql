-- One-time (SQL Server): let the join login read Schema2.
-- ConnectionStrings:JoinDb uses User1Login, which already owns Schema1.
USE MultiDB;
GO
GRANT SELECT ON SCHEMA::Schema2 TO User1;
GO

-- Optional alternative: a dedicated read-only login for joins (then point JoinDb at it)
-- CREATE LOGIN JoinLogin WITH PASSWORD = 'StrongPass@789';
-- USE MultiDB; CREATE USER JoinUser FOR LOGIN JoinLogin;
-- GRANT SELECT ON SCHEMA::Schema1 TO JoinUser;
-- GRANT SELECT ON SCHEMA::Schema2 TO JoinUser;

-- Other databases (same idea):
--   PostgreSQL: GRANT USAGE ON SCHEMA "Schema2" TO user1; GRANT SELECT ON ALL TABLES IN SCHEMA "Schema2" TO user1;
--   Oracle    : GRANT SELECT ON SCHEMA2."TApplicationlog_1" TO SCHEMA1;
--   MySQL     : GRANT SELECT ON schema2db.* TO 'user1'@'%';
