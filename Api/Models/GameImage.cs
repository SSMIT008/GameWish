namespace GameWish.Api.Models;

public class GameImage
{
    public Guid GameId { get; set; }

    public byte[] Data { get; set; } = [];

    public string ContentType { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;
}