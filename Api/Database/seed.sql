-- =============================================
-- GameWish Database
-- Seed Games
-- =============================================

INSERT INTO games (
    id,
    title,
    description,
    genre,
    platform,
    studio,
    publisher,
    release_date,
    price
)
VALUES

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Animal Well',
'Explore a mysterious interconnected labyrinth filled with secrets and clever environmental puzzles.',
'Metroidvania',
'PC',
'Shared Memory',
'Bigmode',
'2024-05-09',
24.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Dead Cells',
'Fight through an ever-changing castle in a fast-paced roguelike metroidvania.',
'Roguelike',
'PC',
'Motion Twin',
'Motion Twin',
'2018-08-07',
24.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'The Last of Us Part II',
'A powerful story of survival, revenge, and redemption.',
'Adventure',
'PlayStation',
'Naughty Dog',
'Sony Interactive Entertainment',
'2020-06-19',
49.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Elden Ring',
'Explore the vast Lands Between in an award-winning action RPG.',
'RPG',
'PlayStation',
'FromSoftware',
'Bandai Namco Entertainment',
'2022-02-25',
59.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Baldur''s Gate 3',
'Gather your party and shape the fate of the Forgotten Realms.',
'RPG',
'PC',
'Larian Studios',
'Larian Studios',
'2023-08-03',
59.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Sea of Stars: Sunset Edition',
'The complete edition of the acclaimed turn-based RPG including additional content.',
'JRPG',
'PlayStation',
'Sabotage Studio',
'Sabotage Studio',
'2026-05-20',
44.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Blasphemous 2',
'Return as the Penitent One in a brutal dark fantasy metroidvania.',
'Metroidvania',
'PC',
'The Game Kitchen',
'Team17',
'2023-08-24',
29.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'No Rest for the Wicked',
'A brutal precision action RPG from Moon Studios.',
'RPG',
'PC',
'Moon Studios',
'Private Division',
'2024-04-18',
39.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Clair Obscur: Expedition 33',
'Lead Expedition 33 on a desperate mission to stop the Paintress.',
'TurnBased',
'PC',
'Sandfall Interactive',
'Kepler Interactive',
'2025-04-24',
49.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Death Stranding 2: On the Beach',
'Embark on a new journey beyond the United Cities of America.',
'Adventure',
'PlayStation',
'Kojima Productions',
'Sony Interactive Entertainment',
'2025-06-26',
69.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Hades II',
'Battle beyond the Underworld as Melinoë.',
'Roguelike',
'PC',
'Supergiant Games',
'Supergiant Games',
'2025-09-03',
29.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Hollow Knight: Silksong',
'Play as Hornet in Team Cherry''s long-awaited sequel.',
'Metroidvania',
'PlayStation',
'Team Cherry',
'Team Cherry',
'2025-09-04',
29.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Grand Theft Auto VI',
'Experience Rockstar Games'' next-generation open-world epic.',
'OpenWorld',
'PlayStation',
'Rockstar Games',
'Rockstar Games',
'2026-11-19',
79.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Marvel''s Wolverine',
'Become Logan in Insomniac Games'' original Marvel adventure.',
'Action',
'PlayStation',
'Insomniac Games',
'Sony Interactive Entertainment',
'2026-09-15',
69.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'The Blood of Dawnwalker',
'Embark on a dark fantasy journey where every choice matters.',
'RPG',
'PC',
'Rebel Wolves',
'Bandai Namco Entertainment',
'2026-09-03',
69.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Resident Evil Veronica',
'Survive a terrifying nightmare in Capcom''s modern reimagining of the classic horror game.',
'Horror',
'PlayStation',
'Capcom',
'Capcom',
'2027-12-31',
69.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Fable',
'Forge your own legend in the magical land of Albion.',
'RPG',
'Xbox',
'Playground Games',
'Xbox Game Studios',
'2027-12-31',
69.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'God of War: Laufey',
'Discover a new chapter in the God of War saga.',
'Action',
'PlayStation',
'Santa Monica Studio',
'Sony Interactive Entertainment',
'2027-12-31',
69.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'The Witcher IV',
'Begin a new Witcher saga in a vast open-world RPG.',
'RPG',
'PC',
'CD Projekt RED',
'CD Projekt',
'2027-12-31',
69.99
),

(
(lower(hex(randomblob(4)))||'-'||lower(hex(randomblob(2)))||'-4'||substr(lower(hex(randomblob(2))),2)||'-'||substr('89ab',abs(random())%4+1,1)||substr(lower(hex(randomblob(2))),2)||'-'||lower(hex(randomblob(6)))),
'Until Dawn 2',
'Face another night of impossible choices where every decision has consequences.',
'Horror',
'PlayStation',
'Ballistic Moon',
'Sony Interactive Entertainment',
'2027-12-31',
69.99
);