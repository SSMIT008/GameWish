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

    [HttpPatch("games/{id:guid}")]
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
        if (validationResult != null) return validationResult;
        bool updated = gameStorage.Update(id, gameDto);
        if (!updated) return ApiResponseHelper.GameNotFound(id);
        return ApiResponseHelper.GameUpdated();
    }

    [HttpDelete("games/{id:guid}")]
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

    [HttpGet("games/page")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GetAllGames(int pageNumber = 1, int pageSize = 10)
    {
        if (pageNumber < 1)
        {
            return BadRequest("Page number must be greater than 0.");
        }

        if (pageSize < 1 || pageSize > 100)
        {
            return BadRequest("Page size must be between 1 and 100.");
        }

        var (games, total) = gameStorage.GetAll(pageNumber, pageSize);

        return Ok(new
        {
            Games = games,
            TotalCount = total,
            CurrentPage = pageNumber,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling((double)total / pageSize)
        });
    }

    [HttpGet("games/{id:guid}")]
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

    [HttpPost("games/{id:guid}/image")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadImage(Guid id, IFormFile image)
    {
        IActionResult? validationResult = GameValidator.ValidateGameId(id);

        if (validationResult != null)
        {
            return validationResult;
        }

        if (gameStorage.GetById(id) == null)
        {
            return ApiResponseHelper.GameNotFound(id);
        }

        if (image == null || image.Length == 0)
        {
            return BadRequest("Please select an image.");
        }

        const long maximumFileSize = 5 * 1024 * 1024;

        if (image.Length > maximumFileSize)
        {
            return BadRequest("The image must not exceed 5 MB.");
        }

        string[] allowedContentTypes = ["image/jpeg", "image/png", "image/webp"];

        if (!allowedContentTypes.Contains(image.ContentType))
        {
            return BadRequest("Only JPEG, PNG, and WebP images are allowed.");
        }

        using var memoryStream = new MemoryStream();

        await image.CopyToAsync(memoryStream);

        var gameImage = new GameImage
        {
            GameId = id,
            Data = memoryStream.ToArray(),
            ContentType = image.ContentType,
            FileName = Path.GetFileName(image.FileName)
        };

        bool imageSaved = gameStorage.SaveImage(id, gameImage);

        if (!imageSaved)
        {
            return ApiResponseHelper.GameNotFound(id);
        }

        return Ok(new { message = "Game image uploaded successfully." });
    }

    [HttpGet("games/{id:guid}/image")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetImage(Guid id)
    {
        IActionResult? validationResult = GameValidator.ValidateGameId(id);

        if (validationResult != null)
        {
            return validationResult;
        }

        GameImage? image = gameStorage.GetImage(id);

        if (image == null)
        {
            return NotFound(new { message = "Game image not found.", gameId = id });
        }

        return File(image.Data, image.ContentType);
    }
}