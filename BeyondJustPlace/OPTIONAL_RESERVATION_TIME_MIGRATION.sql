-- OPTIONAL MANUAL FIX FOR EXISTING INSTALLATIONS.
-- Normally, DatabaseInitializer performs this automatically.
-- Use SSMS connected to the same SQL Server instance as the WinForms app.
-- Back up the database first. This script does NOT delete reservations.
USE [BeyondJustPlaceDB];
GO
IF COL_LENGTH(N'dbo.Reservations', N'CheckInTime') IS NULL
    ALTER TABLE dbo.Reservations ADD CheckInTime TIME(0) NOT NULL
        CONSTRAINT DF_Reservations_CheckInTime_Upgrade DEFAULT ('14:00:00');
GO
IF COL_LENGTH(N'dbo.Reservations', N'CheckOutTime') IS NULL
    ALTER TABLE dbo.Reservations ADD CheckOutTime TIME(0) NOT NULL
        CONSTRAINT DF_Reservations_CheckOutTime_Upgrade DEFAULT ('12:00:00');
GO
IF EXISTS (SELECT 1 FROM sys.check_constraints
           WHERE parent_object_id=OBJECT_ID(N'dbo.Reservations')
             AND name=N'CK_Reservations_Dates')
    ALTER TABLE dbo.Reservations DROP CONSTRAINT CK_Reservations_Dates;
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
               WHERE parent_object_id=OBJECT_ID(N'dbo.Reservations')
                 AND name=N'CK_Reservations_Dates')
    ALTER TABLE dbo.Reservations WITH CHECK ADD CONSTRAINT CK_Reservations_Dates
    CHECK (CheckOutDate>CheckInDate OR
           (CheckOutDate=CheckInDate AND CheckOutTime>CheckInTime));
GO
SELECT TOP 10 ReservationId, CheckInDate, CheckInTime, CheckOutDate, CheckOutTime
FROM dbo.Reservations ORDER BY ReservationId DESC;
GO
