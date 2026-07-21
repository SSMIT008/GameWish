using GameWish.Api.ModelDtos;
using GameWish.Api.Models;
using Microsoft.Data.Sqlite;
using GameWish.Api.Enums;

namespace GameWish.Api.Storage;

public class SqliteStorage : IStorage
{
    private readonly string connectionString;

    public SqliteStorage(IConfiguration configuration)
    {
        connectionString = configuration.GetConnectionString("GameWish")!;
    }

    private static Game ReadGame(SqliteDataReader reader)
    {
        return new Game(Guid.Parse(reader.GetString(reader.GetOrdinal("id"))))
        {
            Title = reader.GetString(reader.GetOrdinal("title")),
            Description = reader.GetString(reader.GetOrdinal("description")),
            Genre = Enum.Parse<GameGenre>(reader.GetString(reader.GetOrdinal("genre"))),
            Platform = Enum.Parse<GamePlatform>(reader.GetString(reader.GetOrdinal("platform"))),
            Studio = reader.GetString(reader.GetOrdinal("studio")),
            Publisher = reader.GetString(reader.GetOrdinal("publisher")),
            ReleaseDate = DateOnly.Parse(reader.GetString(reader.GetOrdinal("release_date"))),
            Price = reader.GetDecimal(reader.GetOrdinal("price")),
            HasImage = reader.GetBoolean(reader.GetOrdinal("has_image"))
        };
    }

    private static GameImage ReadGameImage(SqliteDataReader reader)
    {
        return new GameImage
        {
            GameId = Guid.Parse(reader.GetString(reader.GetOrdinal("game_id"))),
            Data = (byte[])reader["data"],
            ContentType = reader.GetString(reader.GetOrdinal("content_type")),
            FileName = reader.GetString(reader.GetOrdinal("file_name"))
        };
    }

    public void Add(Game game)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        string sql =
            "INSERT INTO games " +
            "(id, title, description, genre, platform, studio, publisher, release_date, price) " +
            "VALUES " +
            "(@id, @title, @description, @genre, @platform, @studio, @publisher, @release_date, @price);";
        command.CommandText = sql;
        command.Parameters.AddWithValue("@id", game.Id.ToString("D").ToLowerInvariant());
        command.Parameters.AddWithValue("@title", game.Title);
        command.Parameters.AddWithValue("@description", game.Description);
        command.Parameters.AddWithValue("@genre", game.Genre.ToString());
        command.Parameters.AddWithValue("@platform", game.Platform.ToString());
        command.Parameters.AddWithValue("@studio", game.Studio);
        command.Parameters.AddWithValue("@publisher", game.Publisher);
        command.Parameters.AddWithValue("@release_date", game.ReleaseDate.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@price", game.Price);
        command.ExecuteNonQuery();
    }

    public bool Delete(Guid id)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM games WHERE id = @id;";
        command.Parameters.AddWithValue("@id", id.ToString("D").ToLowerInvariant());
        return command.ExecuteNonQuery() > 0;
    }

    public List<Game> GetAll()
    {
        var games = new List<Game>();
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                games.*,
                EXISTS
                (
                    SELECT 1
                    FROM game_images
                    WHERE game_images.game_id = games.id
                ) AS has_image
            FROM games;
            """;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            games.Add(ReadGame(reader));
        }
        return games;
    }

    public (List<Game>, int TotalCount) GetAll(int pageNumber, int pageSize)
    {
        var games = new List<Game>();
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        int total;
        using (var countCommand = connection.CreateCommand())
        {
            countCommand.CommandText = "SELECT COUNT(*) FROM games;";
            total = Convert.ToInt32(countCommand.ExecuteScalar());
        }
        using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                SELECT
                    games.*,
                    EXISTS
                    (
                        SELECT 1
                        FROM game_images
                        WHERE game_images.game_id = games.id
                    ) AS has_image
                FROM games
                ORDER BY title
                LIMIT @pageSize
                OFFSET @offset;
                """;
            command.Parameters.AddWithValue("@pageSize", pageSize);
            command.Parameters.AddWithValue("@offset", (pageNumber - 1) * pageSize);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                games.Add(ReadGame(reader));
            }
        }
        return (games, total);
    }

    public Game? GetById(Guid id)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                games.*,
                EXISTS
                (
                    SELECT 1
                    FROM game_images
                    WHERE game_images.game_id = games.id
                ) AS has_image
            FROM games
            WHERE games.id = @id;
            """;
        command.Parameters.AddWithValue("@id", id.ToString("D").ToLowerInvariant());
        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadGame(reader) : null;
    }

    public bool Update(Guid id, UpdateGameDto gameDto)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        var updates = new List<string>();
        if (!string.IsNullOrWhiteSpace(gameDto.Title))
        {
            updates.Add("title = @title");
            command.Parameters.AddWithValue("@title", gameDto.Title);
        }
        if (!string.IsNullOrWhiteSpace(gameDto.Description))
        {
            updates.Add("description = @description");
            command.Parameters.AddWithValue("@description", gameDto.Description);
        }
        if (gameDto.Genre.HasValue)
        {
            updates.Add("genre = @genre");
            command.Parameters.AddWithValue("@genre", gameDto.Genre.Value.ToString());
        }
        if (gameDto.Platform.HasValue)
        {
            updates.Add("platform = @platform");
            command.Parameters.AddWithValue("@platform", gameDto.Platform.Value.ToString());
        }
        if (!string.IsNullOrWhiteSpace(gameDto.Studio))
        {
            updates.Add("studio = @studio");
            command.Parameters.AddWithValue("@studio", gameDto.Studio);
        }
        if (!string.IsNullOrWhiteSpace(gameDto.Publisher))
        {
            updates.Add("publisher = @publisher");
            command.Parameters.AddWithValue("@publisher", gameDto.Publisher);
        }
        if (gameDto.ReleaseDate.HasValue)
        {
            updates.Add("release_date = @release_date");
            command.Parameters.AddWithValue("@release_date", gameDto.ReleaseDate.Value.ToString("yyyy-MM-dd"));
        }
        if (gameDto.Price.HasValue)
        {
            updates.Add("price = @price");
            command.Parameters.AddWithValue("@price", gameDto.Price.Value);
        }
        if (updates.Count == 0)
        {
            return false;
        }
        command.CommandText =
            $"UPDATE games " +
            $"SET {string.Join(", ", updates)} " +
            $"WHERE id = @id;";
        command.Parameters.AddWithValue("@id", id.ToString("D").ToLowerInvariant());
        return command.ExecuteNonQuery() > 0;
    }

    public bool SaveImage(Guid gameId, GameImage image)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using (var gameCommand = connection.CreateCommand())
        {
            gameCommand.CommandText =
                "SELECT COUNT(*) " +
                "FROM games " +
                "WHERE id = @id;";
            gameCommand.Parameters.AddWithValue("@id", gameId.ToString("D").ToLowerInvariant());
            long gameCount = Convert.ToInt64(gameCommand.ExecuteScalar());
            if (gameCount == 0)
            {
                return false;
            }
        }
        using var imageCommand = connection.CreateCommand();
        imageCommand.CommandText = """
            INSERT INTO game_images
            (
                game_id,
                data,
                content_type,
                file_name
            )
            VALUES
            (
                @gameId,
                @data,
                @contentType,
                @fileName
            )
            ON CONFLICT(game_id)
            DO UPDATE SET
                data = excluded.data,
                content_type = excluded.content_type,
                file_name = excluded.file_name;
            """;
        imageCommand.Parameters.AddWithValue("@gameId", gameId.ToString("D").ToLowerInvariant());
        imageCommand.Parameters.Add("@data", SqliteType.Blob).Value = image.Data;
        imageCommand.Parameters.AddWithValue("@contentType", image.ContentType);
        imageCommand.Parameters.AddWithValue("@fileName", image.FileName);
        return imageCommand.ExecuteNonQuery() > 0;
    }

    public GameImage? GetImage(Guid gameId)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                game_id,
                data,
                content_type,
                file_name
            FROM game_images
            WHERE game_id = @gameId;
            """;
        command.Parameters.AddWithValue("@gameId", gameId.ToString("D").ToLowerInvariant());
        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadGameImage(reader) : null;
    }
}