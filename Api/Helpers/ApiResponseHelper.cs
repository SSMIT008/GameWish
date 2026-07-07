using Microsoft.AspNetCore.Mvc;
using GameWish.Api.Models;

namespace GameWish.Api.Helpers;

public static class ApiResponseHelper
{
    public static IActionResult GameNotFound(Guid id)
    {
        return new NotFoundObjectResult(new
        {
            message = "Game not found.",
            gameId = id
        });
    }

    public static IActionResult GameDeleted()
    {
        return new OkObjectResult("Game successfully deleted.");
    }

    public static IActionResult GameUpdated()
    {
        return new OkObjectResult("Game successfully updated.");
    }

    public static IActionResult GameCreated(Game game)
    {
        return new CreatedResult(
            $"/api/games/{game.Id}",
            game);
    }
}