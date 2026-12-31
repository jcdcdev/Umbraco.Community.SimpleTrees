using Umbraco.Community.SimpleTrees.Core.Models;

namespace Umbraco.Community.SimpleTrees.Tests;

public class SimpleEntityTypeTests
{
    [Fact]
    public void AliasAndName_DeriveFromTypeNameRemovingEntityTypeSuffix()
    {
        var entityType = new SampleEntityType();

        Assert.Equal("sample-item", entityType.Alias);
        Assert.Equal("Sample", entityType.Name);
        Assert.Equal("icon-sample", entityType.Icon);
    }

    [Fact]
    public void StaticHelpers_ReturnNameAndAliasForGenericType()
    {
        Assert.Equal("Sample", SimpleEntityType.GetName<SampleEntityType>());
        Assert.Equal("sample-item", SimpleEntityType.GetAlias<SampleEntityType>());
    }

    [Theory]
    [InlineData("my-root", "MyRoot")]
    [InlineData("orders-item", "OrdersItem")]
    [InlineData("nu-get-package-version-item", "NuGetPackageVersionItem")]
    [InlineData("single", "Single")]
    public void GetViewNameFromAlias_ConvertsKebabCaseToPascalCase(string alias, string expected)
    {
        Assert.Equal(expected, SimpleEntityType.GetViewNameFromAlias(alias));
    }
}
