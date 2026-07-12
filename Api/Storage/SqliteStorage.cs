using GameWish.Api.ModelDtos;
using GameWish.Api.Models;
using Microsoft.Data.Sqlite;
using GameWish.Api.Storage;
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
            Price = reader.GetDecimal(reader.GetOrdinal("price"))
        };
    }

    public void Add(Game game)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        // string sql = new StringBuilder()
        //     .Append("INSERT INTO games (id, title, description, genre, platform, studio, publisher, release_date, price) VALUES")
        //     .Append($"('{game.Id}', '{game.Title}', '{game.Description}', '{game.Genre}', '{game.Platform}', '{game.Studio}', '{game.Publisher}', '{game.ReleaseDate}', '{game.Price}')").ToString();
        string sql = "INSERT INTO games (id, title, description, genre, platform, studio, publisher, release_date, price) VALUES (@id, @title, @description, @genre, @platform, @studio, @publisher, @release_date, @price);";
        command.CommandText = sql;
        command.Parameters.AddWithValue("@id", game.Id.ToString());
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
        string sql = "DELETE FROM games WHERE id = @id;";
        command.CommandText = sql;
        command.Parameters.AddWithValue("@id", id.ToString());

        return command.ExecuteNonQuery() > 0;
    }

    public List<Game> GetAll()
    {
        var games = new List<Game>();

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM games;";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            games.Add(ReadGame(reader));
        }

        return games;
    }

    public Game? GetById(Guid id)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM games WHERE id = @id;";
        command.Parameters.AddWithValue("@id", id.ToString());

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

        command.CommandText = $"UPDATE games SET {string.Join(", ", updates)} WHERE id = @id;";

        command.Parameters.AddWithValue("@id", id.ToString());

        return command.ExecuteNonQuery() > 0;
    }
}