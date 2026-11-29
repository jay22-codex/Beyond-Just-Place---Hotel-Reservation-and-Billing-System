CREATE TABLE [dbo].[Reservations]
(
    [ReservationId] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Reservations] PRIMARY KEY,
    [GuestId] INT NOT NULL,
    [CustomerAccountId] INT NULL,
    [RoomId] INT NOT NULL,
    [CheckInDate] DATE NOT NULL,
    [CheckOutDate] DATE NOT NULL,
    [CheckInTime] TIME(0) NOT NULL CONSTRAINT [DF_Reservations_CheckInTime] DEFAULT ('14:00:00'),
    [CheckOutTime] TIME(0) NOT NULL CONSTRAINT [DF_Reservations_CheckOutTime] DEFAULT ('12:00:00'),
    [ReservationStatus] NVARCHAR(30) NOT NULL,
    [NumberOfGuests] INT NOT NULL CONSTRAINT [DF_Reservations_Guests] DEFAULT 1,
    [Adults] INT NOT NULL CONSTRAINT [DF_Reservations_Adults] DEFAULT 1,
    [Children] INT NOT NULL CONSTRAINT [DF_Reservations_Children] DEFAULT 0,
    [RoomCount] INT NOT NULL CONSTRAINT [DF_Reservations_RoomCount] DEFAULT 1,
    [SpecialRequest] NVARCHAR(1000) NULL,
    [ReservationFeeAmount] DECIMAL(18,2) NULL,
    [ReservationFeePaymentMethod] NVARCHAR(30) NULL,
    [ReservationFeeStatus] NVARCHAR(30) NOT NULL CONSTRAINT [DF_Reservations_FeeStatus] DEFAULT N'Unpaid',
    [ReservationFeeReference] NVARCHAR(100) NULL,
    [KeysIssued] BIT NOT NULL CONSTRAINT [DF_Reservations_KeysIssued] DEFAULT 0,
    [IdentityChecked] BIT NOT NULL CONSTRAINT [DF_Reservations_IdChecked] DEFAULT 0,
    [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_Reservations_CreatedAt] DEFAULT SYSDATETIME(),
    CONSTRAINT [FK_Reservations_CustomerAccounts] FOREIGN KEY ([CustomerAccountId]) REFERENCES [dbo].[CustomerAccounts]([CustomerAccountId]),
    CONSTRAINT [FK_Reservations_Guests] FOREIGN KEY ([GuestId]) REFERENCES [dbo].[Guests]([GuestId]),
    CONSTRAINT [FK_Reservations_Rooms] FOREIGN KEY ([RoomId]) REFERENCES [dbo].[Rooms]([RoomId]),
    CONSTRAINT [CK_Reservations_Dates] CHECK ([CheckOutDate] > [CheckInDate] OR ([CheckOutDate] = [CheckInDate] AND [CheckOutTime] > [CheckInTime]))
);
GO

CREATE INDEX [IX_Reservations_RoomDates]
    ON [dbo].[Reservations]([RoomId], [CheckInDate], [CheckOutDate], [ReservationStatus]);
GO
CREATE INDEX [IX_Reservations_GuestStatus]
    ON [dbo].[Reservations]([GuestId], [ReservationStatus], [ReservationId]);
