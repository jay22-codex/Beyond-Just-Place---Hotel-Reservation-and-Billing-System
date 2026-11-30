CREATE TABLE [dbo].[CustomerAccounts]
(
    [CustomerAccountId] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_CustomerAccounts] PRIMARY KEY,
    [Email] NVARCHAR(254) NOT NULL,
    [PasswordHash] NVARCHAR(300) NOT NULL,
    [FullName] NVARCHAR(255) NOT NULL,
    [ContactNumber] NVARCHAR(50) NOT NULL,
    [IsActive] BIT NOT NULL CONSTRAINT [DF_CustomerAccounts_IsActive] DEFAULT (1),
    [FailedAttempts] INT NOT NULL CONSTRAINT [DF_CustomerAccounts_Failed] DEFAULT (0),
    [LockedUntil] DATETIME2 NULL,
    [RegisteredAt] DATETIME2 NOT NULL CONSTRAINT [DF_CustomerAccounts_Registered] DEFAULT SYSDATETIME()
);
GO
CREATE UNIQUE INDEX [UX_CustomerAccounts_Email] ON [dbo].[CustomerAccounts]([Email]);
