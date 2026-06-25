CREATE TABLE [dbo].[Book]
(
    [Id]          INT IDENTITY (1, 1)   NOT NULL,
    [ExternalId]  UNIQUEIDENTIFIER      NOT NULL,
    [Isbn]        NVARCHAR (32)         NOT NULL,
    [Title]       NVARCHAR (400)        NOT NULL,
    [Author]      NVARCHAR (200)        NOT NULL,
    [Description] NVARCHAR (4000)       NOT NULL,
    [GenreId]     INT                   NOT NULL,
    [CreatedBy]   NVARCHAR (256)        NOT NULL,
    [CreatedUtc]  DATETIME2             NOT NULL,
    [UpdatedBy]   NVARCHAR (256)        NULL,
    [UpdatedUtc]  DATETIME2             NULL,
    [RowVersion]  ROWVERSION            NOT NULL,
    CONSTRAINT [PK_Book] PRIMARY KEY ([Id]),
    CONSTRAINT [UQ_Book_ExternalId] UNIQUE ([ExternalId]),
    CONSTRAINT [FK_Book_Genre] FOREIGN KEY ([GenreId]) REFERENCES [dbo].[Genre] ([Id])
);
GO
CREATE NONCLUSTERED INDEX [IX_Book_GenreId] ON [dbo].[Book] ([GenreId]);
