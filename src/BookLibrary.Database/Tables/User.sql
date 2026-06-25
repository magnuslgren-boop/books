CREATE TABLE [dbo].[User]
(
    [Id]          INT IDENTITY (1, 1) NOT NULL,
    [Email]       NVARCHAR (256)      NOT NULL,
    [CreatedBy]   NVARCHAR (256)      NOT NULL,
    [CreatedUtc]  DATETIME2           NOT NULL,
    [UpdatedBy]   NVARCHAR (256)      NULL,
    [UpdatedUtc]  DATETIME2           NULL,
    [RowVersion]  ROWVERSION          NOT NULL,
    CONSTRAINT [PK_User] PRIMARY KEY ([Id]),
    CONSTRAINT [UQ_User_Email] UNIQUE ([Email])
);
