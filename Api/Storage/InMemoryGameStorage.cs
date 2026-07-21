using GameWish.Api.Models;
using GameWish.Api.ModelDtos;

namespace GameWish.Api.Storage;

public class InMemoryGameStorage : IStorage
{
    public List<Game> Games { get; set; }
    public List<GameImage> GameImages { get; set; }

    public InMemoryGameStorage()
    {
        Games = new List<Game>();
        GameImages = new List<GameImage>();
    }

    public void Add(Game game)
    {
        Games.Add(game);
    }

    public bool Update(Guid id, UpdateGameDto gameDto)
    {
        for (int i = 0; i < Games.Count; i++)
        {
            if (Games[i].Id != id)
            {
                continue;
            }
            Game game = Games[i];
            if (!string.IsNullOrWhiteSpace(gameDto.Title))
            {
                game.Title = gameDto.Title;
            }
            if (!string.IsNullOrWhiteSpace(gameDto.Description))
            {
                game.Description = gameDto.Description;
            }
            if (gameDto.Genre.HasValue)
            {
                game.Genre = gameDto.Genre.Value;
            }
            if (gameDto.Platform.HasValue)
            {
                game.Platform = gameDto.Platform.Value;
            }
            if (!string.IsNullOrWhiteSpace(gameDto.Studio))
            {
                game.Studio = gameDto.Studio;
            }
            if (!string.IsNullOrWhiteSpace(gameDto.Publisher))
            {
                game.Publisher = gameDto.Publisher;
            }
            if (gameDto.ReleaseDate.HasValue)
            {
                game.ReleaseDate = gameDto.ReleaseDate.Value;
            }
            if (gameDto.Price.HasValue)
            {
                game.Price = gameDto.Price.Value;
            }
            return true;
        }
        return false;
    }

    public bool Delete(Guid id)
    {
        for (int i = 0; i < Games.Count; i++)
        {
            if (Games[i].Id != id)
            {
                continue;
            }
            Games.RemoveAt(i);
            GameImages.RemoveAll(image => image.GameId == id);
            return true;
        }
        return false;
    }

    public List<Game> GetAll()
    {
        foreach (Game game in Games)
        {
            game.HasImage = GameImages.Any(image => image.GameId == game.Id);
        }
        return Games;
    }

    public (List<Game>, int TotalCount) GetAll(int pageNumber, int pageSize)
    {
        int total = Games.Count;
        List<Game> games = Games.OrderBy(game => game.Title).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        foreach (Game game in games)
        {
            game.HasImage = GameImages.Any(image => image.GameId == game.Id);
        }
        return (games, total);
    }

    public Game? GetById(Guid id)
    {
        Game? game = Games.FirstOrDefault(game => game.Id == id);
        if (game != null)
        {
            game.HasImage = GameImages.Any(image => image.GameId == id);
        }
        return game;
    }

    public bool SaveImage(Guid gameId, GameImage image)
    {
        Game? game = Games.FirstOrDefault(game => game.Id == gameId);
        if (game == null)
        {
            return false;
        }
        GameImage? existingImage = GameImages.FirstOrDefault(gameImage => gameImage.GameId == gameId);
        if (existingImage == null)
        {
            image.GameId = gameId;
            GameImages.Add(image);
        }
        else
        {
            existingImage.Data = image.Data;
            existingImage.ContentType = image.ContentType;
            existingImage.FileName = image.FileName;
        }
        game.HasImage = true;
        return true;
    }

    public GameImage? GetImage(Guid gameId)
    {
        return GameImages.FirstOrDefault(image => image.GameId == gameId);
    }
}