using Umbraco.Community.SimpleTrees.Web.Models;

namespace Umbraco.Community.SimpleTrees.Tests;

public class SimpleTreeViewModelTests
{
    [Theory]
    [InlineData("null", true)]
    [InlineData("NULL", true)]
    [InlineData("Null", true)]
    [InlineData("item-1", false)]
    [InlineData("", false)]
    public void IsRoot_MatchesNullStringCaseInsensitively(string unique, bool expected)
    {
        var model = new SimpleTreeViewModel(unique, "my-root");

        Assert.Equal(expected, model.IsRoot);
    }

    [Theory]
    [InlineData("my-root", "~/Views/Trees/MyRoot.cshtml", "MyRoot")]
    [InlineData("nu-get-package-version-item", "~/Views/Trees/NuGetPackageVersionItem.cshtml", "NuGetPackageVersionItem")]
    public void ViewPathAndViewComponent_DeriveFromEntityTypeAlias(string entityType, string expectedPath, string expectedComponent)
    {
        var model = new SimpleTreeViewModel("item-1", entityType);

        Assert.Equal("item-1", model.Unique);
        Assert.Equal(entityType, model.EntityType);
        Assert.Equal(expectedPath, model.ViewPath);
        Assert.Equal(expectedComponent, model.ViewComponent);
    }
}
