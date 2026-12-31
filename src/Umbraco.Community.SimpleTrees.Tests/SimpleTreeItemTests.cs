using Umbraco.Community.SimpleTrees.Core.Models;

namespace Umbraco.Community.SimpleTrees.Tests;

public class SimpleTreeItemTests
{
    [Fact]
    public void Create_SetsPropertiesAndDefaults()
    {
        var parent = SimpleTreeItemParent.Create("parent-1", "orders-root");

        var item = SimpleTreeItem.Create("Name", "unique-1", "orders-item", parent: parent);

        Assert.Equal("Name", item.Name);
        Assert.Equal("unique-1", item.Unique);
        Assert.Equal("orders-item", item.EntityType);
        Assert.Equal("icon-document", item.Icon);
        Assert.False(item.IsFolder);
        Assert.False(item.HasChildren);
        Assert.Same(parent, item.Parent);
    }

    [Fact]
    public void CreateWithFlags_SetsFlagsIconAndParent()
    {
        var parent = SimpleTreeItemParent.Create("parent-1", "orders-root");

        var item = SimpleTreeItem.Create("Name", "unique-1", "orders-item", "icon-folder", true, true, parent);

        Assert.Equal("icon-folder", item.Icon);
        Assert.True(item.IsFolder);
        Assert.True(item.HasChildren);
        Assert.Same(parent, item.Parent);
    }

    [Fact]
    public void ParentCreate_SetsUniqueAndEntityType()
    {
        var parent = SimpleTreeItemParent.Create("parent-1", "orders-root");

        Assert.NotNull(parent);
        Assert.Equal("parent-1", parent!.Unique);
        Assert.Equal("orders-root", parent.EntityType);
    }
}
