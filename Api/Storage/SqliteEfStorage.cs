using GameWish.Api.ModelDtos;
using GameWish.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameWish.Api.Storage;

public class SqliteEfStorage : IStorage
{
    private readonly SqliteDbContext context;

    public SqliteEfStorage(SqliteDbContext context)
    {
        this.context = context;
    }

    public List<Game> GetAll()
    {
        return context.Games.AsNoTracking().Select(game => new Game(game.Id)
        {
            Title = game.Title,
            Description = game.Description,
            Genre = game.Genre,
            Platform = game.Platform,
            Studio = game.Studio,
            Publisher = game.Publisher,
            ReleaseDate = game.ReleaseDate,
            Price = game.Price,
            HasImage = context.GameImages.Any(image => image.GameId == game.Id)
        }).ToList();
    }

    public (List<Game>, int TotalCount) GetAll(int pageNumber, int pageSize)
    {
        int total = context.Games.Count();
        List<Game> games = context.Games.AsNoTracking().OrderBy(game => game.Title).Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(game => new Game(game.Id)
        {
            Title = game.Title,
            Description = game.Description,
            Genre = game.Genre,
            Platform = game.Platform,
            Studio = game.Studio,
            Publisher = game.Publisher,
            ReleaseDate = game.ReleaseDate,
            Price = game.Price,
            HasImage = context.GameImages.Any(image => image.GameId == game.Id)
        }).ToList();
        return (games, total);
    }

    public Game? GetById(Guid id)
    {
        return context.Games.AsNoTracking().Where(game => game.Id == id).Select(game => new Game(game.Id)
        {
            Title = game.Title,
            Description = game.Description,
            Genre = game.Genre,
            Platform = game.Platform,
            Studio = game.Studio,
            Publisher = game.Publisher,
            ReleaseDate = game.ReleaseDate,
            Price = game.Price,
            HasImage = context.GameImages.Any(image => image.GameId == game.Id)
        }).FirstOrDefault();
    }

    public void Add(Game game)
    {
        context.Games.Add(game);
        context.SaveChanges();
    }

    public bool Delete(Guid id)
    {
        var game = context.Games.Find(id);
        if (game == null)
        {
            return false;
        }
        context.Games.Remove(game);
        context.SaveChanges();
        return true;
    }

    public bool Update(Guid id, UpdateGameDto gameDto)
    {
        var game = context.Games.Find(id);
        if (game == null)
        {
            return false;
        }
        var hasUpdates = false;
        if (!string.IsNullOrWhiteSpace(gameDto.Title))
        {
            game.Title = gameDto.Title;
            hasUpdates = true;
        }
        if (!string.IsNullOrWhiteSpace(gameDto.Description))
        {
            game.Description = gameDto.Description;
            hasUpdates = true;
        }
        if (gameDto.Genre.HasValue)
        {
            game.Genre = gameDto.Genre.Value;
            hasUpdates = true;
        }
        if (gameDto.Platform.HasValue)
        {
            game.Platform = gameDto.Platform.Value;
            hasUpdates = true;
        }
        if (!string.IsNullOrWhiteSpace(gameDto.Studio))
        {
            game.Studio = gameDto.Studio;
            hasUpdates = true;
        }
        if (!string.IsNullOrWhiteSpace(gameDto.Publisher))
        {
            game.Publisher = gameDto.Publisher;
            hasUpdates = true;
        }
        if (gameDto.ReleaseDate.HasValue)
        {
            game.ReleaseDate = gameDto.ReleaseDate.Value;
            hasUpdates = true;
        }
        if (gameDto.Price.HasValue)
        {
            game.Price = gameDto.Price.Value;
            hasUpdates = true;
        }
        if (!hasUpdates)
        {
            return false;
        }
        context.SaveChanges();
        return true;
    }

    public bool SaveImage(Guid gameId, GameImage image)
    {
        bool gameExists = context.Games.Any(game => game.Id == gameId);
        if (!gameExists)
        {
            return false;
        }
        GameImage? existingImage = context.GameImages.FirstOrDefault(gameImage => gameImage.GameId == gameId);
        if (existingImage == null)
        {
            image.GameId = gameId;
            context.GameImages.Add(image);
        }
        else
        {
            existingImage.Data = image.Data;
            existingImage.ContentType = image.ContentType;
            existingImage.FileName = image.FileName;
        }
        context.SaveChanges();
        return true;
    }

    public GameImage? GetImage(Guid gameId)
    {
        return context.GameImages.AsNoTracking().FirstOrDefault(gameImage => gameImage.GameId == gameId);
    }
}