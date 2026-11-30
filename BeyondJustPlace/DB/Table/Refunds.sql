CREATE TABLE [dbo].[Refunds] (
 [RefundId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
 [ReservationId] INT NOT NULL REFERENCES [dbo].[Reservations]([ReservationId]),
 [RefundAmount] DECIMAL(18,2) NOT NULL,
 [RefundMethod] NVARCHAR(30) NOT NULL,
 [RefundReference] NVARCHAR(100) NULL,
 [Reason] NVARCHAR(500) NOT NULL,
 [ProcessedBy] NVARCHAR(100) NOT NULL,
 [RefundedAt] DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
 CONSTRAINT [CK_Refunds_Positive] CHECK ([RefundAmount] > 0)
);
