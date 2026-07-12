using GameWish.Api.Enums;

namespace GameWish.Api.ModelDtos;

public class UpdateGameDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public GameGenre? Genre { get; set; }
    public GamePlatform? Platform { get; set; }
    public string? Studio { get; set; }
    public string? Publisher { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public decimal? Price { get; set; }
}