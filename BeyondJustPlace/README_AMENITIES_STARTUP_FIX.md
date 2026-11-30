# Beyond Just Place - Local Database Amenities startup fix

## Fix included

The initial RoomTypes schema from older installations does not have `Amenities`.
The app previously tried to add Amenities and then run UPDATE on the column in the same SQL command. SQL Server compiles the entire command before the ALTER TABLE finishes, producing `Invalid column name 'Amenities'` on startup.

`BusinessLogic/DatabaseInitializer.cs` now executes the database upgrade in this order:

1. Ensure `CustomerAccounts` exists.
2. Add `Reservations.CustomerAccountId` separately (if missing).
3. Add its foreign key separately (if missing).
4. Add `RoomTypes.Amenities` separately (if missing).
5. Backfill default amenities on room types whose amenities are empty.

This is idempotent and designed to preserve existing rooms, reservations, and guest records. It does not drop the database or reset data. All previous WinForms Klook-style UI files are still present.

## Install

Extract the full ZIP, open `BeyondJustPlace.sln` in Visual Studio, set UI as startup project, and run it. The app will attempt the schema migration automatically. The existing configuration uses `(localdb)\MSSQLLocalDB` and database `BeyondJustPlaceDB`, unless changed in UI/App.config.

Alternatively, replace only `BeyondJustPlace/BusinessLogic/DatabaseInitializer.cs` with the one in the Changed Files ZIP, then rebuild your project.

## Optional SQL quick fix (only if not updating the application)

Open SSMS connected to the SQL Server instance actually used by the application and run:

```sql
USE [BeyondJustPlaceDB];
IF COL_LENGTH(N'dbo.RoomTypes', N'Amenities') IS NULL
BEGIN
    ALTER TABLE dbo.RoomTypes ADD Amenities NVARCHAR(1000) NOT NULL
        CONSTRAINT DF_RoomTypes_Amenities DEFAULT (N'');
END;
```

Do not delete the existing DB. The updated app automatically creates and fills the column, so no SSMS step is needed when using the fixed source.

## Testing status

The updated ZIP and migration code were checked for consistency; live compilation and SQL Server/LocalDB execution are not available in this Linux environment.
