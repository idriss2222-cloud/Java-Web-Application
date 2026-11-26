using Microsoft.AspNetCore.Mvc;

namespace HelloWorld.Mvc.Controllers;

[Route("")]
public sealed class HomeController : Controller
{
    private const string Description = "Maven + Spring MVC + Jenkins + Docker Example";

    [HttpGet("")]
    public IActionResult Index() => View("Index", CreateViewModel(string.Empty));

    [HttpGet("hello/{name}")]
    public IActionResult Hello(string name) => View("Index", CreateViewModel(name));

    private static HomeViewModel CreateViewModel(string? name) =>
        new(string.IsNullOrEmpty(name) ? "Hello Docker" : $"Hello {name}", Description);
}

public sealed record HomeViewModel(string Title, string Description);
