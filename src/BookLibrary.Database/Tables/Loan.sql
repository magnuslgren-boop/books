CREATE TABLE [dbo].[Loan]
(
    [Id]          INT IDENTITY (1, 1) NOT NULL,
    [StockItemId] INT                 NOT NULL,
    [UserId]      INT                 NOT NULL,
    [StartDate]   DATETIME2           NOT NULL,
    [ExpireDate]  DATETIME2           NOT NULL,
    [ReturnDate]  DATETIME2           NULL,
    [CreatedBy]   NVARCHAR (256)      NOT NULL,
    [CreatedUtc]  DATETIME2           NOT NULL,
    [UpdatedBy]   NVARCHAR (256)      NULL,
    [UpdatedUtc]  DATETIME2           NULL,
    [RowVersion]  ROWVERSION          NOT NULL,
    CONSTRAINT [PK_Loan] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Loan_StockItem] FOREIGN KEY ([StockItemId]) REFERENCES [dbo].[StockItem] ([Id]),
    CONSTRAINT [FK_Loan_User] FOREIGN KEY ([UserId]) REFERENCES [dbo].[User] ([Id])
);
GO
CREATE NONCLUSTERED INDEX [IX_Loan_StockItemId] ON [dbo].[Loan] ([StockItemId]);
GO
CREATE NONCLUSTERED INDEX [IX_Loan_UserId] ON [dbo].[Loan] ([UserId]);
