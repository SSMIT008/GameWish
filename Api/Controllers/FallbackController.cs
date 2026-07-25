using Microsoft.AspNetCore.Mvc;

namespace GameWish.Api.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
public class FallbackController : ControllerBase
{
    public IActionResult Index()
    {
        return PhysicalFile(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "index.html"), "text/html");
    }
}