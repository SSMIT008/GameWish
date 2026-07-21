using GameWish.Api.Models;
using GameWish.Api.ModelDtos;

namespace GameWish.Api.Storage;

public interface IStorage
{
    public void Add(Game game);
    public bool Update(Guid id, UpdateGameDto gameDto);
    public bool Delete(Guid id);

    public List<Game> GetAll();

    public (List<Game>, int TotalCount) GetAll(int pageNumber, int pageSize);

    public Game? GetById(Guid id);

    public bool SaveImage(Guid gameId, GameImage image);

    public GameImage? GetImage(Guid gameId);
}