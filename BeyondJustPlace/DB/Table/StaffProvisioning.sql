CREATE TABLE [dbo].[StaffProvisioning]
(
    [Id] INT NOT NULL CONSTRAINT [PK_StaffProvisioning] PRIMARY KEY,
    [CompletedAt] DATETIME2 NOT NULL CONSTRAINT [DF_StaffProvisioning_CompletedAt] DEFAULT SYSDATETIME()
);
