using Umbraco.Community.SimpleTrees.Core.Models;
using Umbraco.Community.SimpleTrees.Web.Models;

namespace Umbraco.Community.SimpleTrees.Tests;

public class SimpleEntityActionTests
{
    [Fact]
    public void Alias_IsKebabCasedTypeName()
    {
        Assert.Equal("sample-url-action", new SampleUrlAction().Alias);
        Assert.Equal("sample-execute-action", new SampleExecuteAction().Alias);
    }

    [Fact]
    public void GetEntityTypes_ResolvesAllConfiguredActionSourcesAndDeduplicates()
    {
        var context = TestFactory.Context(new SampleEntityType(), new OtherEntityType());
        var ordersTree = new OrdersTree(context);
        var invoicesTree = new InvoicesTree(context);
        var action = new SampleExecuteAction();

        var result = action.GetEntityTypes(
            [ordersTree, invoicesTree],
            [new SampleEntityType(), new OtherEntityType()]);

        Assert.Equal(
            ["custom-entity", "orders-root", "invoices-item", "sample-item"],
            result);
    }

    [Fact]
    public void GetEntityTypes_WhenLookupsAreEmpty_ReturnsOnlyExplicitEntityTypes()
    {
        var action = new SampleExecuteAction();

        var result = action.GetEntityTypes([], []);

        Assert.Equal(["custom-entity", "orders-root"], result);
    }

    [Fact]
    public void GetEntityTypes_IgnoresUnknownConfiguredTreeAndEntityTypes()
    {
        var context = TestFactory.Context(new OtherEntityType());
        var action = new SampleUrlAction();

        var result = action.GetEntityTypes([new InvoicesTree(context)], [new OtherEntityType()]);

        Assert.Empty(result);
    }

    [Fact]
    public async Task UrlAction_ReturnsConfiguredUri()
    {
        var action = new SampleUrlAction();

        var result = await action.GetUrlAsync("item-1", "orders-item");

        Assert.Equal("https://example.test/orders-item/item-1", result.ToString());
    }

    [Fact]
    public async Task ExecuteAction_ReturnsSuccessResponse()
    {
        var action = new SampleExecuteAction();

        var result = await action.ExecuteAsync("item-1", "orders-item");

        Assert.True(result.IsSuccess);
        Assert.Equal("Done", result.Title);
        Assert.Equal("item-1", result.Message);
    }

    [Fact]
    public void ExecuteResponse_Error_SetsFailureDefaults()
    {
        var result = SimpleEntityActionExecuteResponse.Error("Failed", "Reason");

        Assert.False(result.IsSuccess);
        Assert.Equal("Failed", result.Title);
        Assert.Equal("Reason", result.Message);
    }
}
