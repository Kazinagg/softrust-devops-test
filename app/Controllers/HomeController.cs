using Microsoft.AspNetCore.Mvc;

namespace HelloApp.Controllers;

public class HomeController : Controller
{
    private readonly IConfiguration _configuration;

    public HomeController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet("/")]
    [HttpGet("/hello")]
    public IActionResult Index()
    {
        var message = _configuration["GREETING_MESSAGE"] ?? "Hello World!";
        return Content(message, "text/plain");
    }

    [HttpGet("/health")]
    public IActionResult Health()
    {
        return Ok("Healthy");
    }
}
