using GameWish.Api.ModelDtos;
using GameWish.Api.Enums;

namespace GameWish.Api.Models;

public class Game
{
    public Guid Id { get; private set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public GameGenre Genre { get; set; }
    public GamePlatform Platform { get; set; }
    public string Studio { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public DateOnly ReleaseDate { get; set; }
    public decimal Price { get; set; }
    public bool HasImage { get; set; }

    public Game()
    {
        Id = Guid.NewGuid();
    }

    public Game(CreateGameDto dto) : this()
    {
        Title = dto.Title;
        Description = dto.Description;
        Genre = dto.Genre;
        Platform = dto.Platform;
        Studio = dto.Studio;
        Publisher = dto.Publisher;
        ReleaseDate = dto.ReleaseDate;
        Price = dto.Price;
    }

    // Existing game loaded from database
    public Game(Guid id)
    {
        Id = id;
    }
}