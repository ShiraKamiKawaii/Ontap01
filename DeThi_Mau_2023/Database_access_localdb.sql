-- Run this script in SSMS connected to (localdb)\MSSQLLocalDB
-- using the same Windows account that runs Ontap01.exe.
-- First create QLHangHoa and its tables by running Database_script.sql
-- against that same LocalDB instance, if the database does not already exist.

USE [master];
GO

IF DB_ID(N'QLHangHoa') IS NULL
	THROW 50000, 'QLHangHoa was not found on this LocalDB instance. Run Database_script.sql first.', 1;
GO

DECLARE @login sysname = SUSER_SNAME();
IF @login IS NULL
	THROW 50001, 'Could not determine the current Windows login.', 1;

IF SUSER_ID(@login) IS NULL
BEGIN
	DECLARE @createLogin nvarchar(max) =
		N'CREATE LOGIN ' + QUOTENAME(@login) + N' FROM WINDOWS;';
	EXEC sys.sp_executesql @createLogin;
END;
GO

USE [QLHangHoa];
GO

DECLARE @login sysname = SUSER_SNAME();
DECLARE @loginSid varbinary(85) = SUSER_SID(@login);
DECLARE @databaseUser sysname;
DECLARE @sql nvarchar(max);

SELECT TOP (1) @databaseUser = name
FROM sys.database_principals
WHERE sid = @loginSid
  AND principal_id > 4
  AND type IN ('S', 'U', 'G');

-- If this login owns the database, it already has the required access.
IF EXISTS (
	SELECT 1
	FROM sys.database_principals
	WHERE principal_id = DATABASE_PRINCIPAL_ID(N'dbo')
	  AND sid = @loginSid
)
BEGIN
	PRINT 'The current Windows login owns QLHangHoa; no additional grants are needed.';
END
ELSE
BEGIN
	IF @databaseUser IS NULL
	BEGIN
		SET @databaseUser = @login;
		SET @sql = N'CREATE USER ' + QUOTENAME(@databaseUser)
				 + N' FOR LOGIN ' + QUOTENAME(@login) + N';';
		EXEC sys.sp_executesql @sql;
	END;

	-- These permissions match the current app: read categories/products and insert products.
	SET @sql = N'GRANT SELECT ON OBJECT::dbo.LoaiHang TO ' + QUOTENAME(@databaseUser) + N';'
			 + N' GRANT SELECT, INSERT ON OBJECT::dbo.HangHoa TO ' + QUOTENAME(@databaseUser) + N';';
	EXEC sys.sp_executesql @sql;

	PRINT 'Granted the current Windows login the permissions required by Ontap01.';
END;
GO
