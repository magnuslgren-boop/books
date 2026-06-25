CREATE TABLE [dbo].[Genre]
(
    [Id]          INT IDENTITY (1, 1) NOT NULL,
    [Description] NVARCHAR (200)      NOT NULL,
    [CreatedBy]   NVARCHAR (256)      NOT NULL,
    [CreatedUtc]  DATETIME2           NOT NULL,
    [UpdatedBy]   NVARCHAR (256)      NULL,
    [UpdatedUtc]  DATETIME2           NULL,
    [RowVersion]  ROWVERSION          NOT NULL,
    CONSTRAINT [PK_Genre] PRIMARY KEY ([Id])
);
