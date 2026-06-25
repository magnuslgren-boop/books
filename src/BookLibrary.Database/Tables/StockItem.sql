CREATE TABLE [dbo].[StockItem]
(
    [Id]          INT IDENTITY (1, 1) NOT NULL,
    [ExternalId]  UNIQUEIDENTIFIER    NOT NULL,
    [BookId]      INT                 NOT NULL,
    [BarCode]     NVARCHAR (64)       NOT NULL,
    [Available]   BIT                 NOT NULL,
    [CreatedBy]   NVARCHAR (256)      NOT NULL,
    [CreatedUtc]  DATETIME2           NOT NULL,
    [UpdatedBy]   NVARCHAR (256)      NULL,
    [UpdatedUtc]  DATETIME2           NULL,
    [RowVersion]  ROWVERSION          NOT NULL,
    CONSTRAINT [PK_StockItem] PRIMARY KEY ([Id]),
    CONSTRAINT [UQ_StockItem_ExternalId] UNIQUE ([ExternalId]),
    CONSTRAINT [FK_StockItem_Book] FOREIGN KEY ([BookId]) REFERENCES [dbo].[Book] ([Id])
);
GO
CREATE NONCLUSTERED INDEX [IX_StockItem_BookId] ON [dbo].[StockItem] ([BookId]);
