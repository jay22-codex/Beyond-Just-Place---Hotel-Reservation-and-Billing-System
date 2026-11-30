USE [BeyondJustPlaceDB];
GO
IF COL_LENGTH(N'dbo.RoomTypes', N'Amenities') IS NULL
BEGIN
    ALTER TABLE dbo.RoomTypes ADD Amenities NVARCHAR(1000) NOT NULL
        CONSTRAINT DF_RoomTypes_Amenities DEFAULT (N'');
END;
GO
UPDATE dbo.RoomTypes
SET Amenities=CASE TypeName
    WHEN N'Standard' THEN N'Wi-Fi,Air conditioning,TV,Private bathroom,Work desk'
    WHEN N'Deluxe' THEN N'Wi-Fi,Air conditioning,TV,Private bathroom,Sitting area,Mini-fridge'
    WHEN N'Family' THEN N'Wi-Fi,Air conditioning,TV,Private bathroom,Family seating,Dining table'
    WHEN N'Suite' THEN N'Wi-Fi,Air conditioning,TV,Private bathroom,Living area,Mini-fridge'
    ELSE N'Wi-Fi,Air conditioning,Private bathroom'
END
WHERE Amenities IS NULL OR LTRIM(RTRIM(Amenities)) = N'';
GO
