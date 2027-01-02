using Umbraco.Community.SimpleTrees.Core.Models;

namespace Umbraco.Community.SimpleTrees.Tests;

public class SimpleTreeTests
{
    [Fact]
    public void Metadata_DerivesAliasAndDefaultEntityTypesFromTypeName()
    {
        var tree = new OrdersTree(TestFactory.Context());

        Assert.Equal("Orders", tree.Alias);
        Assert.Equal("Orders", tree.Name);
        Assert.Equal("Orders", tree.Label);
        Assert.Equal("orders-item", tree.DefaultEntityType);
        Assert.Equal("orders-root", tree.DefaultRootEntityType);
        Assert.Equal(0, tree.Weight);
        Assert.Equal([jcdcdev.Umbraco.Core.Constants.Menus.Content], tree.Menus);
    }

    [Theory]
    [InlineData("Orders", true)]
    [InlineData("orders", true)]
    [InlineData("ORDERS", true)]
    [InlineData("OrdersTree", false)]
    [InlineData("", false)]
    public void HasAlias_MatchesCaseInsensitively(string alias, bool expected)
    {
        var tree = new OrdersTree(TestFactory.Context());

        Assert.Equal(expected, tree.HasAlias(alias));
    }

    [Fact]
    public void CreateRootItem_CreatesRootItemWithExpectedDefaults()
    {
        var tree = new OrdersTree(TestFactory.Context());

        var item = tree.CreateRootItemForTest("Root", "root-1");

        Assert.Equal("Root", item.Name);
        Assert.Equal("root-1", item.Unique);
        Assert.Equal("orders-root", item.EntityType);
        Assert.Equal("icon-folder", item.Icon);
        Assert.False(item.IsFolder);
        Assert.False(item.HasChildren);
        Assert.Null(item.Parent);
    }

    [Fact]
    public void CreateRootItem_AppliesOptionalFlags()
    {
        var tree = new OrdersTree(TestFactory.Context());

        var item = tree.CreateRootItemForTest("Root", "root-1", "icon-star", isFolder: true, hasChildren: true);

        Assert.Equal("icon-star", item.Icon);
        Assert.True(item.IsFolder);
        Assert.True(item.HasChildren);
    }

    [Fact]
    public void CreateItem_UsesDefaultEntityTypeAndDefaultRootParent()
    {
        var tree = new OrdersTree(TestFactory.Context());

        var item = tree.CreateItemForTest("Item", "item-1", "parent-1");

        Assert.Equal("orders-item", item.EntityType);
        Assert.Equal("icon-item", item.Icon);
        Assert.Equal("parent-1", item.Parent?.Unique);
        Assert.Equal("orders-root", item.Parent?.EntityType);
    }

    [Fact]
    public void CreateItem_AppliesExplicitFlagsIconAndParentEntityType()
    {
        var tree = new OrdersTree(TestFactory.Context());

        var item = tree.CreateItemForTest(
            "Item",
            "item-1",
            "parent-1",
            "icon-star",
            isFolder: true,
            hasChildren: true,
            parentEntityType: "custom-root");

        Assert.Equal("icon-star", item.Icon);
        Assert.True(item.IsFolder);
        Assert.True(item.HasChildren);
        Assert.Equal("parent-1", item.Parent?.Unique);
        Assert.Equal("custom-root", item.Parent?.EntityType);
    }

    [Fact]
    public void CreateItemGeneric_UsesRegisteredEntityTypeAliasAndIcon()
    {
        var tree = new OrdersTree(TestFactory.Context(new SampleEntityType(), new OtherEntityType()));

        var item = tree.CreateEntityItemForTest<SampleEntityType>("Item", "item-1", "parent-1", true, true, "parent-type");

        Assert.Equal("sample-item", item.EntityType);
        Assert.Equal("icon-sample", item.Icon);
        Assert.True(item.IsFolder);
        Assert.True(item.HasChildren);
        Assert.Equal("parent-1", item.Parent?.Unique);
        Assert.Equal("parent-type", item.Parent?.EntityType);
    }

    [Fact]
    public void CreateItemGeneric_WhenEntityTypeIsNotRegistered_ThrowsArgumentException()
    {
        var tree = new OrdersTree(TestFactory.Context(new SampleEntityType()));

        var exception = Assert.Throws<ArgumentException>(() =>
            tree.CreateEntityItemForTest<OtherEntityType>("Item", "item-1", "parent-1"));

        Assert.Equal("T", exception.ParamName);
        Assert.Contains(nameof(OtherEntityType), exception.Message);
    }

    [Fact]
    public void EmptyResult_ReturnsEmptyPagedModel()
    {
        var tree = new OrdersTree(TestFactory.Context());

        var result = tree.EmptyResultForTest();

        Assert.Equal(0, result.Total);
        Assert.Empty(result.Items);
    }
}
