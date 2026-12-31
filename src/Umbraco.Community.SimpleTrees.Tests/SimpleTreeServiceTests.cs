using Umbraco.Cms.Core.Models;
using Umbraco.Community.SimpleTrees.Core;
using Umbraco.Community.SimpleTrees.Core.Models;

namespace Umbraco.Community.SimpleTrees.Tests;

public class SimpleTreeServiceTests
{
    [Fact]
    public async Task GetTreeRootAsync_WhenTreeDoesNotExist_ThrowsArgumentException()
    {
        var service = new SimpleTreeService(TestFactory.Trees());

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.GetTreeRootAsync("Missing", 0, 10, false));

        Assert.Equal("treeAlias", exception.ParamName);
        Assert.Contains("Missing", exception.Message);
    }

    [Fact]
    public async Task GetTreeChildrenAsync_WhenTreeDoesNotExist_ThrowsArgumentException()
    {
        var service = new SimpleTreeService(TestFactory.Trees());

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.GetTreeChildrenAsync("Missing", "orders-root", "parent", 0, 10, false));

        Assert.Equal("treeAlias", exception.ParamName);
    }

    [Fact]
    public async Task GetTreeRootAsync_DefaultsMissingEntityTypesAndPassesPagingArguments()
    {
        var context = TestFactory.Context();
        int? capturedSkip = null;
        int? capturedTake = null;
        bool? capturedFoldersOnly = null;
        var items = new List<ISimpleTreeItem>
        {
            TestFactory.Item("Blank", "u1", "", "icon-user"),
            TestFactory.Item("Explicit", "u2", "custom-root", "icon-star")
        };
        var tree = new StubTree(context, "Stub", (skip, take, foldersOnly) =>
        {
            capturedSkip = skip;
            capturedTake = take;
            capturedFoldersOnly = foldersOnly;
            return new PagedModel<ISimpleTreeItem>(7, items);
        });
        var service = new SimpleTreeService(TestFactory.Trees(tree));

        var result = await service.GetTreeRootAsync("stub", 2, 10, true);
        var resultItems = result.Items.ToList();

        Assert.Equal(7, result.Total);
        Assert.Equal(2, resultItems.Count);
        Assert.Equal("stub-root", resultItems[0].EntityType);
        Assert.Equal("custom-root", resultItems[1].EntityType);
        Assert.Equal("icon-user", resultItems[0].Icon);
        Assert.Equal(2, capturedSkip);
        Assert.Equal(10, capturedTake);
        Assert.True(capturedFoldersOnly);
    }

    [Fact]
    public async Task GetTreeChildrenAsync_DefaultsMissingEntityTypesAndPassesArguments()
    {
        var context = TestFactory.Context();
        string? capturedEntityType = null;
        string? capturedParentUnique = null;
        int? capturedSkip = null;
        int? capturedTake = null;
        bool? capturedFoldersOnly = null;
        var items = new List<ISimpleTreeItem>
        {
            TestFactory.Item("Blank", "c1", ""),
            TestFactory.Item("Explicit", "c2", "special-item")
        };
        var tree = new StubTree(
            context,
            "Stub",
            (_, _, _) => new PagedModel<ISimpleTreeItem>(0, []),
            (entityType, parentUnique, skip, take, foldersOnly) =>
            {
                capturedEntityType = entityType;
                capturedParentUnique = parentUnique;
                capturedSkip = skip;
                capturedTake = take;
                capturedFoldersOnly = foldersOnly;
                return new PagedModel<ISimpleTreeItem>(11, items);
            });
        var service = new SimpleTreeService(TestFactory.Trees(tree));

        var result = await service.GetTreeChildrenAsync("Stub", "orders-root", "parent-1", 5, 20, true);
        var resultItems = result.Items.ToList();

        Assert.Equal(11, result.Total);
        Assert.Equal("stub-item", resultItems[0].EntityType);
        Assert.Equal("special-item", resultItems[1].EntityType);
        Assert.Equal("orders-root", capturedEntityType);
        Assert.Equal("parent-1", capturedParentUnique);
        Assert.Equal(5, capturedSkip);
        Assert.Equal(20, capturedTake);
        Assert.True(capturedFoldersOnly);
    }

    [Fact]
    public void GetAllAndGetByAlias_ReturnsConfiguredTrees()
    {
        var context = TestFactory.Context();
        var orders = new OrdersTree(context);
        var invoices = new InvoicesTree(context);
        var service = new SimpleTreeService(TestFactory.Trees(orders, invoices));

        Assert.Equal(2, service.GetAll().Count());
        Assert.Same(orders, service.GetByAlias("orders"));
        Assert.Same(invoices, service.GetByAlias("INVOICES"));
        Assert.Null(service.GetByAlias("missing"));
    }
}
