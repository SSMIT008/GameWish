using Microsoft.AspNetCore.Mvc;
using GameWish.Api.Validators;
using GameWish.Api.Helpers;
using GameWish.Api.Models;
using GameWish.Api.ModelDtos;
using GameWish.Api.Storage;

namespace GameWish.Api.Controllers;

public class GameManagementController : BaseController
{
    private readonly IStorage gameStorage;

    public GameManagementController(IStorage storage)
    {
        gameStorage = storage;
    }

    [HttpPost("games")]
    [ProducesResponseType(typeof(Game), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult AddGame([FromBody] CreateGameDto dto)
    {
        var game = new Game(dto);
        GameValidator.TrimGame(game);
        IActionResult? validationResult = GameValidator.ValidateNewGame(game);
        if (validationResult != null)
            return validationResult;
        gameStorage.Add(game);
        return ApiResponseHelper.GameCreated(game);
    }

    [HttpPatch("games/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult UpdateGame(Guid id, [FromBody] UpdateGameDto gameDto)
    {
        GameValidator.TrimGameUpdate(gameDto);
        IActionResult? validationResult = GameValidator.ValidateGameId(id);
        if (validationResult != null)
            return validationResult;

        validationResult = GameValidator.ValidateGameUpdate(gameDto);
        if (validationResult != null)
            return validationResult;

        GameValidator.TrimGameUpdate(gameDto);

        bool updated = gameStorage.Update(id, gameDto);
        if (!updated) return ApiResponseHelper.GameNotFound(id);

        return ApiResponseHelper.GameUpdated();
    }

    [HttpDelete("games/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteGame(Guid id)
    {
        IActionResult? validationResult = GameValidator.ValidateGameId(id);
        if (validationResult != null) return validationResult;

        bool deleted = gameStorage.Delete(id);
        if (!deleted) return ApiResponseHelper.GameNotFound(id);

        return ApiResponseHelper.GameDeleted();
    }

    [HttpGet("games")]
    [ProducesResponseType(typeof(List<Game>), StatusCodes.Status200OK)]
    public ActionResult<List<Game>> GetAllGames()
    {
        return Ok(gameStorage.GetAll());
    }

    [HttpGet("games/{id}")]
    [ProducesResponseType(typeof(Game), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetGameById(Guid id)
    {
        IActionResult? validationResult = GameValidator.ValidateGameId(id);
        if (validationResult != null) return validationResult;

        Game? game = gameStorage.GetById(id);

        if (game == null) return ApiResponseHelper.GameNotFound(id);

        return Ok(game);
    }
}