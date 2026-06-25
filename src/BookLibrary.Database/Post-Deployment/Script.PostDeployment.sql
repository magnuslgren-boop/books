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

-- ============================================================
-- Books (30 additional titles)
-- ============================================================
MERGE INTO [dbo].[Book] AS target
USING (VALUES
    ('978-0261102354', 'The Lord of the Rings',                  'J.R.R. Tolkien',       'An epic quest to destroy the One Ring.',                                  'Fantasy'),
    ('978-0553293357', 'Foundation',                              'Isaac Asimov',         'A mathematician foresees the fall of a galactic empire.',                 'Sci-Fi'),
    ('978-0451524935', '1984',                                    'George Orwell',        'A totalitarian society ruled by surveillance and fear.',                  'Fiction'),
    ('978-0060850524', 'Brave New World',                         'Aldous Huxley',        'A dystopian future where happiness is chemically engineered.',            'Sci-Fi'),
    ('978-0756404741', 'The Name of the Wind',                    'Patrick Rothfuss',     'The legend of Kvothe, told in his own words.',                           'Fantasy'),
    ('978-1451648539', 'Steve Jobs',                              'Walter Isaacson',      'The biography of Apple''s visionary co-founder.',                        'Biography'),
    ('978-0553380163', 'A Brief History of Time',                 'Stephen Hawking',      'Exploring the nature of time, space and the cosmos.',                    'History'),
    ('978-0765326355', 'The Way of Kings',                        'Brandon Sanderson',    'A knight destined for greatness on a world of eternal storms.',           'Fantasy'),
    ('978-0812550702', 'Ender''s Game',                           'Orson Scott Card',     'A child genius is trained to command humanity''s last defense.',          'Sci-Fi'),
    ('978-0743273565', 'The Great Gatsby',                        'F. Scott Fitzgerald',  'A portrait of the Jazz Age and the American Dream.',                     'Fiction'),
    ('978-1524763138', 'Becoming',                                'Michelle Obama',       'The memoir of a former U.S. First Lady.',                                'Biography'),
    ('978-0393317558', 'Guns, Germs, and Steel',                  'Jared Diamond',        'Why some civilizations conquered while others fell.',                     'History'),
    ('978-0151446476', 'The Name of the Rose',                    'Umberto Eco',          'A monk investigates murders in a medieval monastery.',                    'Fiction'),
    ('978-0553283686', 'Hyperion',                                'Dan Simmons',          'Seven pilgrims journey to face the mysterious Shrike.',                  'Sci-Fi'),
    ('978-0345391803', 'The Hitchhiker''s Guide to the Galaxy',   'Douglas Adams',        'The universe is big, weird and mostly harmless.',                        'Sci-Fi'),
    ('978-0060558123', 'American Gods',                           'Neil Gaiman',          'Old gods battle new ones in modern America.',                            'Fantasy'),
    ('978-0061122415', 'The Alchemist',                           'Paulo Coelho',         'A shepherd''s journey to find his personal legend.',                     'Fiction'),
    ('978-0316346627', 'Long Walk to Freedom',                    'Nelson Mandela',       'The autobiography of Nelson Mandela.',                                   'Biography'),
    ('978-1408839973', 'The Silk Roads',                          'Peter Frankopan',      'A new history centred on the roads connecting East and West.',           'History'),
    ('978-0553103540', 'A Game of Thrones',                       'George R.R. Martin',   'Noble houses battle for the Iron Throne.',                               'Fantasy'),
    ('978-0553418026', 'The Martian',                             'Andy Weir',            'An astronaut stranded on Mars must survive alone.',                      'Sci-Fi'),
    ('978-0486415871', 'Crime and Punishment',                    'Fyodor Dostoevsky',    'A student murders a pawnbroker and wrestles with guilt.',                'Fiction'),
    ('978-1501139154', 'Leonardo da Vinci',                       'Walter Isaacson',      'A biography of history''s greatest creative genius.',                    'Biography'),
    ('978-1846683817', 'SPQR',                                    'Mary Beard',           'A history of ancient Rome and how it shaped the world.',                 'History'),
    ('978-0765311788', 'Mistborn',                                'Brandon Sanderson',    'A thief crew plots to overthrow an immortal ruler.',                     'Fantasy'),
    ('978-1451673319', 'Fahrenheit 451',                          'Ray Bradbury',         'A fireman who burns books begins to question his world.',                'Sci-Fi'),
    ('978-0140449266', 'The Count of Monte Cristo',               'Alexandre Dumas',      'A wrongly imprisoned man plans a meticulous revenge.',                   'Fiction'),
    ('978-0141032474', 'Churchill',                               'Andrew Roberts',       'A definitive biography of Winston Churchill.',                           'Biography'),
    ('978-0345476098', 'The Guns of August',                      'Barbara Tuchman',      'The catastrophic opening weeks of World War I.',                         'History'),
    ('978-0765508706', 'The Eye of the World',                    'Robert Jordan',        'Five young villagers flee dark forces into the unknown.',                'Fantasy')
) AS source(Isbn, Title, Author, Description, GenreDescription)
ON target.[Isbn] = source.[Isbn]
WHEN NOT MATCHED THEN
    INSERT ([ExternalId], [Isbn], [Title], [Author], [Description], [GenreId], [CreatedBy], [CreatedUtc])
    VALUES (
        NEWID(), source.[Isbn], source.[Title], source.[Author], source.[Description],
        (SELECT g.[Id] FROM [dbo].[Genre] g WHERE g.[Description] = source.[GenreDescription]),
        @SeededBy, @Now
    );

-- ============================================================
-- Stock items for new books (3 copies each)
-- ============================================================
MERGE INTO [dbo].[StockItem] AS target
USING (
    SELECT b.[Id] AS BookId, b.[Isbn] + '-COPY-' + CAST(n.n AS NVARCHAR(2)) AS BarCode
    FROM [dbo].[Book] b
    CROSS JOIN (VALUES (1), (2), (3)) AS n(n)
    WHERE b.[Isbn] IN (
        '978-0261102354', '978-0553293357', '978-0451524935', '978-0060850524', '978-0756404741',
        '978-1451648539', '978-0553380163', '978-0765326355', '978-0812550702', '978-0743273565',
        '978-1524763138', '978-0393317558', '978-0151446476', '978-0553283686', '978-0345391803',
        '978-0060558123', '978-0061122415', '978-0316346627', '978-1408839973', '978-0553103540',
        '978-0553418026', '978-0486415871', '978-1501139154', '978-1846683817', '978-0765311788',
        '978-1451673319', '978-0140449266', '978-0141032474', '978-0345476098', '978-0765508706'
    )
) AS source
ON target.[BarCode] = source.[BarCode]
WHEN NOT MATCHED THEN
    INSERT ([ExternalId], [BookId], [BarCode], [Available], [CreatedBy], [CreatedUtc])
    VALUES (NEWID(), source.[BookId], source.[BarCode], 1, @SeededBy, @Now);

-- ============================================================
-- Users (30 library members)
-- ============================================================
MERGE INTO [dbo].[User] AS target
USING (VALUES
    ('alice.johnson@booklib.se'),
    ('bob.smith@booklib.se'),
    ('carol.white@booklib.se'),
    ('david.brown@booklib.se'),
    ('emma.davis@booklib.se'),
    ('frank.miller@booklib.se'),
    ('grace.wilson@booklib.se'),
    ('henry.moore@booklib.se'),
    ('isabella.taylor@booklib.se'),
    ('james.anderson@booklib.se'),
    ('kate.thomas@booklib.se'),
    ('liam.jackson@booklib.se'),
    ('mia.harris@booklib.se'),
    ('noah.martin@booklib.se'),
    ('olivia.thompson@booklib.se'),
    ('peter.garcia@booklib.se'),
    ('quinn.martinez@booklib.se'),
    ('rachel.robinson@booklib.se'),
    ('sam.clark@booklib.se'),
    ('tina.rodriguez@booklib.se'),
    ('ulrik.lewis@booklib.se'),
    ('vera.lee@booklib.se'),
    ('william.walker@booklib.se'),
    ('xena.hall@booklib.se'),
    ('yasmine.allen@booklib.se'),
    ('zach.young@booklib.se'),
    ('anna.hernandez@booklib.se'),
    ('ben.king@booklib.se'),
    ('claire.wright@booklib.se'),
    ('daniel.scott@booklib.se')
) AS source(Email)
ON target.[Email] = source.[Email]
WHEN NOT MATCHED THEN
    INSERT ([Email], [CreatedBy], [CreatedUtc])
    VALUES (source.[Email], @SeededBy, @Now);

-- ============================================================
-- Loan history (~2 completed loans per user, 10–30 day duration)
-- ============================================================
MERGE INTO [dbo].[Loan] AS target
USING (
    SELECT
        u.[Id]                                                               AS UserId,
        s.[Id]                                                               AS StockItemId,
        DATEADD(day, -src.StartDaysAgo, CAST(@Now AS DATE))                 AS StartDate,
        DATEADD(day, -src.StartDaysAgo + 21, CAST(@Now AS DATE))            AS ExpireDate,
        DATEADD(day, -src.StartDaysAgo + src.LoanDays, CAST(@Now AS DATE))  AS ReturnDate
    FROM (VALUES
        ('alice.johnson@booklib.se',    '978-0547928227-COPY-1', 160, 18),
        ('alice.johnson@booklib.se',    '978-0261102354-COPY-1',  80, 25),
        ('bob.smith@booklib.se',        '978-0441013593-COPY-2', 200, 14),
        ('bob.smith@booklib.se',        '978-0553293357-COPY-1',  70, 20),
        ('carol.white@booklib.se',      '978-0451524935-COPY-1', 180, 22),
        ('carol.white@booklib.se',      '978-0060850524-COPY-1',  50, 15),
        ('david.brown@booklib.se',      '978-0756404741-COPY-1', 220, 30),
        ('david.brown@booklib.se',      '978-0765326355-COPY-2', 100, 12),
        ('emma.davis@booklib.se',       '978-0812550702-COPY-1', 170, 16),
        ('emma.davis@booklib.se',       '978-0553418026-COPY-1',  45, 28),
        ('frank.miller@booklib.se',     '978-0743273565-COPY-1', 250, 11),
        ('frank.miller@booklib.se',     '978-0061122415-COPY-1',  90, 19),
        ('grace.wilson@booklib.se',     '978-0143127741-COPY-1', 140, 24),
        ('grace.wilson@booklib.se',     '978-0393317558-COPY-1',  60, 13),
        ('henry.moore@booklib.se',      '978-0547928227-COPY-2', 300, 21),
        ('henry.moore@booklib.se',      '978-0553293357-COPY-2', 120, 17),
        ('isabella.taylor@booklib.se',  '978-0441013593-COPY-1', 190, 29),
        ('isabella.taylor@booklib.se',  '978-0553283686-COPY-1',  55, 23),
        ('james.anderson@booklib.se',   '978-1982115067-COPY-1', 230, 14),
        ('james.anderson@booklib.se',   '978-1524763138-COPY-1',  85, 18),
        ('kate.thomas@booklib.se',      '978-0451524935-COPY-2', 160, 20),
        ('kate.thomas@booklib.se',      '978-1451673319-COPY-1',  40, 11),
        ('liam.jackson@booklib.se',     '978-1451648539-COPY-1', 210, 26),
        ('liam.jackson@booklib.se',     '978-1501139154-COPY-1',  95, 16),
        ('mia.harris@booklib.se',       '978-0060558123-COPY-1', 175, 13),
        ('mia.harris@booklib.se',       '978-0765508706-COPY-1',  65, 30),
        ('noah.martin@booklib.se',      '978-0553103540-COPY-1', 240, 22),
        ('noah.martin@booklib.se',      '978-0765311788-COPY-1', 110, 19),
        ('olivia.thompson@booklib.se',  '978-0547928227-COPY-3', 280, 15),
        ('olivia.thompson@booklib.se',  '978-0261102354-COPY-2', 130, 27),
        ('peter.garcia@booklib.se',     '978-0553380163-COPY-1', 200, 18),
        ('peter.garcia@booklib.se',     '978-1408839973-COPY-1',  75, 12),
        ('quinn.martinez@booklib.se',   '978-0345391803-COPY-1', 155, 21),
        ('quinn.martinez@booklib.se',   '978-0345391803-COPY-2',  35, 14),
        ('rachel.robinson@booklib.se',  '978-0061122415-COPY-2', 260, 16),
        ('rachel.robinson@booklib.se',  '978-0140449266-COPY-1', 115, 28),
        ('sam.clark@booklib.se',        '978-0151446476-COPY-1', 185, 20),
        ('sam.clark@booklib.se',        '978-0486415871-COPY-1',  50, 22),
        ('tina.rodriguez@booklib.se',   '978-0143127741-COPY-2', 145, 25),
        ('tina.rodriguez@booklib.se',   '978-1846683817-COPY-1',  80, 17),
        ('ulrik.lewis@booklib.se',      '978-0441013593-COPY-3', 290, 12),
        ('ulrik.lewis@booklib.se',      '978-0553293357-COPY-3', 100, 29),
        ('vera.lee@booklib.se',         '978-0393317558-COPY-2', 165, 19),
        ('vera.lee@booklib.se',         '978-0141032474-COPY-1',  55, 11),
        ('william.walker@booklib.se',   '978-0765326355-COPY-1', 215, 23),
        ('william.walker@booklib.se',   '978-0765508706-COPY-2',  90, 20),
        ('xena.hall@booklib.se',        '978-0316346627-COPY-1', 195, 27),
        ('xena.hall@booklib.se',        '978-1524763138-COPY-2',  70, 15),
        ('yasmine.allen@booklib.se',    '978-0743273565-COPY-2', 235, 13),
        ('yasmine.allen@booklib.se',    '978-0061122415-COPY-3', 105, 24),
        ('zach.young@booklib.se',       '978-0547928227-COPY-1', 320, 17),
        ('zach.young@booklib.se',       '978-0261102354-COPY-3', 140, 21),
        ('anna.hernandez@booklib.se',   '978-0553418026-COPY-2', 170, 26),
        ('anna.hernandez@booklib.se',   '978-0812550702-COPY-2',  60, 18),
        ('ben.king@booklib.se',         '978-0345476098-COPY-1', 205, 14),
        ('ben.king@booklib.se',         '978-1408839973-COPY-2',  85, 22),
        ('claire.wright@booklib.se',    '978-0765311788-COPY-2', 225, 20),
        ('claire.wright@booklib.se',    '978-0553103540-COPY-2',  95, 28),
        ('daniel.scott@booklib.se',     '978-0553380163-COPY-2', 155, 23),
        ('daniel.scott@booklib.se',     '978-1846683817-COPY-2',  45, 16)
    ) AS src(UserEmail, BarCode, StartDaysAgo, LoanDays)
    JOIN [dbo].[User]      u ON u.[Email]   = src.UserEmail
    JOIN [dbo].[StockItem] s ON s.[BarCode] = src.BarCode
) AS source
ON target.[StockItemId] = source.[StockItemId]
   AND CAST(target.[StartDate] AS DATE) = CAST(source.[StartDate] AS DATE)
WHEN NOT MATCHED THEN
    INSERT ([StockItemId], [UserId], [StartDate], [ExpireDate], [ReturnDate], [CreatedBy], [CreatedUtc])
    VALUES (source.[StockItemId], source.[UserId], source.[StartDate], source.[ExpireDate], source.[ReturnDate], @SeededBy, @Now);
