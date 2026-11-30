-- Optional manual repair for an older local database.
-- Normally NO manual SQL is needed: DatabaseInitializer runs this on startup.
-- Connect in SSMS to the SAME SQL instance used by Beyond Just Place.
-- Select the correct database before running this script.

IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Users', N'CreatedAt') IS NULL
    ALTER TABLE dbo.Users ADD CreatedAt DATETIME2 NULL
        CONSTRAINT DF_Users_CreatedAt_Upgrade DEFAULT SYSDATETIME();

IF OBJECT_ID(N'dbo.Guests', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Guests', N'CreatedAt') IS NULL
    ALTER TABLE dbo.Guests ADD CreatedAt DATETIME2 NULL
        CONSTRAINT DF_Guests_CreatedAt_Upgrade DEFAULT SYSDATETIME();

IF OBJECT_ID(N'dbo.Rooms', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Rooms', N'CreatedAt') IS NULL
    ALTER TABLE dbo.Rooms ADD CreatedAt DATETIME2 NULL
        CONSTRAINT DF_Rooms_CreatedAt_Upgrade DEFAULT SYSDATETIME();

SELECT t.name AS TableName, c.name AS ColumnName, ty.name AS DataType, c.is_nullable AS IsNullable
FROM sys.tables t JOIN sys.columns c ON t.object_id = c.object_id
JOIN sys.types ty ON c.user_type_id = ty.user_type_id
WHERE t.name IN (N'Users',N'Guests',N'Rooms') AND c.name=N'CreatedAt';
