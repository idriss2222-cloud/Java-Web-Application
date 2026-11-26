using HelloWorld.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HelloWorld.Mvc.Tests;

public sealed class HomeControllerTests
{
    [Fact]
    public void Index_ReturnsDefaultTitleAndDescription()
    {
        var result = Assert.IsType<ViewResult>(new HomeController().Index());
        var model = Assert.IsType<HomeViewModel>(result.Model);

        Assert.Equal("Index", result.ViewName);
        Assert.Equal("Hello Docker", model.Title);
        Assert.Equal("Maven + Spring MVC + Jenkins + Docker Example", model.Description);
    }

    [Theory]
    [InlineData("Ada", "Hello Ada")]
    [InlineData("Ada.Lovelace", "Hello Ada.Lovelace")]
    public void Hello_ReturnsPersonalizedTitleAndDescription(string name, string expectedTitle)
    {
        var result = Assert.IsType<ViewResult>(new HomeController().Hello(name));
        var model = Assert.IsType<HomeViewModel>(result.Model);

        Assert.Equal("Index", result.ViewName);
        Assert.Equal(expectedTitle, model.Title);
        Assert.Equal("Maven + Spring MVC + Jenkins + Docker Example", model.Description);
    }

    [Fact]
    public void Routes_PreserveRootAndHelloEndpoints()
    {
        var routes = typeof(HomeController).GetCustomAttributes(typeof(RouteAttribute), inherit: true)
            .Cast<RouteAttribute>().Select(attribute => attribute.Template);
        var rootRoute = Assert.Single(routes);
        Assert.Equal(string.Empty, rootRoute);
        Assert.Equal(string.Empty, Assert.Single(typeof(HomeController).GetMethod(nameof(HomeController.Index))!
            .GetCustomAttributes(typeof(HttpGetAttribute), inherit: true).Cast<HttpGetAttribute>()).Template);
        Assert.Equal("hello/{name}", Assert.Single(typeof(HomeController).GetMethod(nameof(HomeController.Hello))!
            .GetCustomAttributes(typeof(HttpGetAttribute), inherit: true).Cast<HttpGetAttribute>()).Template);
    }
}
