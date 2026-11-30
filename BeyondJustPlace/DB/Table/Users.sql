CREATE TABLE [dbo].[Users]
(
    [UserId] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Users] PRIMARY KEY,
    [Username] NVARCHAR(50) NOT NULL,
    [Password] NVARCHAR(300) NOT NULL,
    [Role] NVARCHAR(20) NOT NULL,
    [IsActive] BIT NOT NULL CONSTRAINT [DF_Users_IsActive] DEFAULT 1,
    [DeactivatedAt] DATETIME2 NULL,
    [DeactivatedBy] NVARCHAR(100) NULL,
    [MustChangePassword] BIT NOT NULL CONSTRAINT [DF_Users_ForceChange] DEFAULT 0,
    [FailedLoginAttempts] INT NOT NULL CONSTRAINT [DF_Users_LoginFailures] DEFAULT 0,
    [LockoutUntil] DATETIME2 NULL,
    [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_Users_CreatedAt] DEFAULT SYSDATETIME()
);
GO

CREATE UNIQUE INDEX [UX_Users_Username] ON [dbo].[Users]([Username]);
