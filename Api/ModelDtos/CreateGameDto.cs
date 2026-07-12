using GameWish.Api.Enums;

namespace GameWish.Api.ModelDtos;

public class CreateGameDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public GameGenre Genre { get; set; }
    public GamePlatform Platform { get; set; }
    public string Studio { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public DateOnly ReleaseDate { get; set; }
    public decimal Price { get; set; }
}