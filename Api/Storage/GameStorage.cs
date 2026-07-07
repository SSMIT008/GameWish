using GameWish.Api.Models;
using GameWish.Api.ModelDtos;

namespace GameWish.Api.Storage;

public class GameStorage
{
    public List<Game> Games { get; set; }

    public GameStorage()
    {
        this.Games = new List<Game>();
    }

    public void Add(Game game)
    {
        Games.Add(game);
    }

    public bool Update(Guid id, UpdateGameDto gameDto)
    {
        Game? game;
        for (int i = 0; i < Games.Count; i++)
        {
            if (Games[i].Id == id)
            {
                game = Games[i];
                if (!string.IsNullOrWhiteSpace(gameDto.Title))
                {
                    game.Title = gameDto.Title;
                }
                if (!string.IsNullOrWhiteSpace(gameDto.Description))
                {
                    game.Description = gameDto.Description;
                }
                if (!string.IsNullOrWhiteSpace(gameDto.Genre))
                {
                    game.Genre = gameDto.Genre;
                }
                if (!string.IsNullOrWhiteSpace(gameDto.Platform))
                {
                    game.Platform = gameDto.Platform;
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
        }
        return false;
    }

    public bool Delete(Guid id)
    {
        for (int i = 0; i < Games.Count; i++)
        {
            if (Games[i].Id == id)
            {
                Games.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    public List<Game> GetAll()
    {
        return Games;
    }

    public Game? GetById(Guid id)
    {
        for (int i = 0; i < Games.Count; i++)
        {
            if (Games[i].Id == id)
            {
                return Games[i];
            }
        }
        return null;
    }
}