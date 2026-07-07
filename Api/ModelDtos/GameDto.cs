namespace GameWish.Api.ModelDtos;

public class UpdateGameDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Genre { get; set; }
    public string? Platform { get; set; }
    public string? Studio { get; set; }
    public string? Publisher { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public decimal? Price { get; set; }
}