DECLARE @SeededBy NVARCHAR(256) = 'seed-script';
DECLARE @Now DATETIME2 = SYSUTCDATETIME();

MERGE INTO [dbo].[Genre] AS target
USING (VALUES ('Fiction'), ('Fantasy'), ('Sci-Fi'), ('Biography'), ('History')) AS source(Description)
ON target.[Description] = source.[Description]
WHEN NOT MATCHED THEN
    INSERT ([Description], [CreatedBy], [CreatedUtc])
    VALUES (source.[Description], @SeededBy, @Now);

MERGE INTO [dbo].[Book] AS target
USING (VALUES
    ('978-0547928227', 'The Hobbit', 'J.R.R. Tolkien', 'A reluctant hobbit sets out on an unexpected journey.', 'Fantasy'),
    ('978-0441013593', 'Dune', 'Frank Herbert', 'A desert planet, a noble family and a battle for survival.', 'Sci-Fi'),
    ('978-0061120084', 'To Kill a Mockingbird', 'Harper Lee', 'A young girl witnesses injustice in the American South.', 'Fiction'),
    ('978-1982115067', 'Educated', 'Tara Westover', 'A memoir about education and family.', 'Biography'),
    ('978-0143127741', 'Sapiens', 'Yuval Noah Harari', 'A brief history of humankind.', 'History')
) AS source(Isbn, Title, Author, Description, GenreDescription)
ON target.[Isbn] = source.[Isbn]
WHEN NOT MATCHED THEN
    INSERT ([ExternalId], [Isbn], [Title], [Author], [Description], [GenreId], [CreatedBy], [CreatedUtc])
    VALUES (
        NEWID(), source.[Isbn], source.[Title], source.[Author], source.[Description],
        (SELECT g.[Id] FROM [dbo].[Genre] g WHERE g.[Description] = source.[GenreDescription]),
        @SeededBy, @Now
    );

MERGE INTO [dbo].[StockItem] AS target
USING (
    SELECT b.[Id] AS BookId, b.[Isbn] + '-COPY-' + CAST(copyNumber.n AS NVARCHAR(2)) AS BarCode
    FROM [dbo].[Book] b
    CROSS JOIN (VALUES (1), (2), (3)) AS copyNumber(n)
) AS source
ON target.[BarCode] = source.[BarCode]
WHEN NOT MATCHED THEN
    INSERT ([ExternalId], [BookId], [BarCode], [Available], [CreatedBy], [CreatedUtc])
    VALUES (NEWID(), source.[BookId], source.[BarCode], 1, @SeededBy, @Now);
