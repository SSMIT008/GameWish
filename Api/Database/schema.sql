-- =============================================
-- GameWish Database Schema
-- =============================================

DROP TABLE IF EXISTS games;

CREATE TABLE games (
    id TEXT PRIMARY KEY,
    title TEXT NOT NULL
        CHECK (length(trim(title)) > 0),
    description TEXT,
    genre TEXT NOT NULL,
    platform TEXT NOT NULL,
    studio TEXT,
    publisher TEXT,
    release_date TEXT NOT NULL,
    price DECIMAL(10,2) NOT NULL
        CHECK (price >= 0)
);

CREATE INDEX idx_games_title
    ON games(title);

CREATE INDEX idx_games_genre
    ON games(genre);

CREATE INDEX idx_games_platform
    ON games(platform);