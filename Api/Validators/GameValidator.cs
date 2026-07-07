using Microsoft.AspNetCore.Mvc;
using GameWish.Api.Models;
using GameWish.Api.ModelDtos;

namespace GameWish.Api.Validators;

public static class GameValidator
{
    public static IActionResult? ValidateNewGame(Game game)
    {
        if (string.IsNullOrWhiteSpace(game.Title))
            return new BadRequestObjectResult("Title is required.");

        if (string.IsNullOrWhiteSpace(game.Description))
            return new BadRequestObjectResult("Description is required.");

        if (string.IsNullOrWhiteSpace(game.Genre))
            return new BadRequestObjectResult("Genre is required.");

        if (string.IsNullOrWhiteSpace(game.Platform))
            return new BadRequestObjectResult("Platform is required.");

        if (string.IsNullOrWhiteSpace(game.Studio))
            return new BadRequestObjectResult("Studio is required.");

        if (string.IsNullOrWhiteSpace(game.Publisher))
            return new BadRequestObjectResult("Publisher is required.");

        if (game.Price < 0)
            return new BadRequestObjectResult("Price cannot be negative.");

        DateOnly releaseDate = game.ReleaseDate;
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        if (releaseDate == default)
            return new BadRequestObjectResult("Release date is required.");

        if (releaseDate < new DateOnly(1958, 10, 18))
            return new BadRequestObjectResult("Release date is too old.");

        if (releaseDate > today.AddYears(10))
            return new BadRequestObjectResult("Release date is invalid.");

        return null;
    }

    public static IActionResult? ValidateGameUpdate(UpdateGameDto gameDto)
    {
        if (gameDto.Title != null && string.IsNullOrWhiteSpace(gameDto.Title))
            return new BadRequestObjectResult("Title cannot be empty.");

        if (gameDto.Description != null && string.IsNullOrWhiteSpace(gameDto.Description))
            return new BadRequestObjectResult("Description cannot be empty.");

        if (gameDto.Genre != null && string.IsNullOrWhiteSpace(gameDto.Genre))
            return new BadRequestObjectResult("Genre cannot be empty.");

        if (gameDto.Platform != null && string.IsNullOrWhiteSpace(gameDto.Platform))
            return new BadRequestObjectResult("Platform cannot be empty.");

        if (gameDto.Studio != null && string.IsNullOrWhiteSpace(gameDto.Studio))
            return new BadRequestObjectResult("Studio cannot be empty.");

        if (gameDto.Publisher != null && string.IsNullOrWhiteSpace(gameDto.Publisher))
            return new BadRequestObjectResult("Publisher cannot be empty.");

        if (gameDto.Price.HasValue && gameDto.Price.Value < 0)
            return new BadRequestObjectResult("Price cannot be negative.");

        if (gameDto.ReleaseDate.HasValue)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            DateOnly releaseDate = gameDto.ReleaseDate.Value;

            if (releaseDate == default)
                return new BadRequestObjectResult("Release date is invalid.");

            if (releaseDate < new DateOnly(1958, 10, 18))
                return new BadRequestObjectResult("Release date is too old.");

            if (releaseDate > today.AddYears(10))
                return new BadRequestObjectResult("Release date is invalid.");
        }

        return null;
    }

    public static void TrimGame(Game game)
    {
        game.Title = game.Title.Trim();
        game.Description = game.Description.Trim();
        game.Genre = game.Genre.Trim();
        game.Platform = game.Platform.Trim();
        game.Studio = game.Studio.Trim();
        game.Publisher = game.Publisher.Trim();
    }

    public static void TrimGameUpdate(UpdateGameDto gameDto)
    {
        gameDto.Title = gameDto.Title?.Trim();
        gameDto.Description = gameDto.Description?.Trim();
        gameDto.Genre = gameDto.Genre?.Trim();
        gameDto.Platform = gameDto.Platform?.Trim();
        gameDto.Studio = gameDto.Studio?.Trim();
        gameDto.Publisher = gameDto.Publisher?.Trim();
    }

    public static IActionResult? ValidateGameId(Guid id)
    {
        if (id == Guid.Empty)
            return new BadRequestObjectResult("Game id is required.");

        return null;
    }
}