using Microsoft.AspNetCore.Mvc;
using GameWish.Api.Models;
using GameWish.Api.Controllers;

namespace GameWish.Api.Helpers;

public static class ApiResponseHelper
{
    public static IActionResult GameNotFound(Guid id)
    {
        return new NotFoundObjectResult(new { message = "Game not found.", gameId = id });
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
        return new CreatedAtActionResult(nameof(GameManagementController.GetGameById), "GameManagement", new { id = game.Id }, game);
    }
}