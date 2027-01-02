using jcdcdev.Umbraco.Core.Web.Models.Manifests;
using Umbraco.Cms.Core.Models;
using Umbraco.Community.SimpleTrees.Core;
using Umbraco.Community.SimpleTrees.Core.Composing;
using Umbraco.Community.SimpleTrees.Core.Manifest;
using Umbraco.Community.SimpleTrees.Core.Models;

namespace Umbraco.Community.SimpleTrees.Tests;

public class PackageManifestReaderTests
{
    [Fact]
    public async Task ReadPackageManifestsAsync_ReturnsMenusTreesWorkspacesTreeItemAndEntryPoint()
    {
        var reader = CreateReader();
        var manifests = (await reader.ReadPackageManifestsAsync()).ToList();

        var manifest = Assert.Single(manifests);
        Assert.Equal(Constants.PackageName, manifest.Name);
        Assert.False(manifest.AllowPublicAccess);
        Assert.True(manifest.AllowTelemetry);
        Assert.False(string.IsNullOrWhiteSpace(manifest.Version));

        var menu = Assert.Single(manifest.Extensions.OfType<MenuManifest>());
        Assert.Equal("SampleMenu", menu.Alias);
        Assert.Equal("Sample Menu", menu.Name);

        var sidebar = Assert.Single(manifest.Extensions.OfType<SectionSidebarAppManifest>());
        Assert.Equal("SampleMenuSectionSidebarApp", sidebar.Alias);
        Assert.Equal("menu", sidebar.Kind);
        Assert.Equal("Sample Menu", sidebar.Name);
        Assert.Equal("SampleMenu", sidebar.Meta.Menu);
        Assert.Equal("Sample Menu", sidebar.Meta.Label);
        Assert.Empty(sidebar.Meta.Sections);
        var condition = Assert.Single(sidebar.Conditions);
        Assert.Equal(jcdcdev.Umbraco.Core.Constants.Conditions.SectionAlias, condition.Alias);
        Assert.Equal(new object[] { "Umb.Section.Media", "Umb.Section.Members" }, condition.OneOf);

        var trees = manifest.Extensions.OfType<TreeManifest>().ToList();
        Assert.Equal(2, trees.Count);
        var ordersTree = Assert.Single(trees, x => x.Alias == "Orders");
        Assert.Equal("default", ordersTree.Kind);
        Assert.Equal("Orders", ordersTree.Name);
        Assert.Equal("SimpleTrees.Repository", ordersTree.Meta.RepositoryAlias);
        Assert.Equal("orders-root", ordersTree.Meta.RootEntityType);
        Assert.Equal("orders-item", ordersTree.Meta.EntityType);

        var menuItems = manifest.Extensions.OfType<MenuItemTreeKindManifest>().ToList();
        Assert.Equal(2, menuItems.Count);
        var ordersMenuItem = Assert.Single(menuItems, x => x.Alias == "OrdersMenuItem");
        Assert.Equal("tree", ordersMenuItem.Kind);
        Assert.Equal("Orders Menu Item", ordersMenuItem.Name);
        Assert.Equal(0, ordersMenuItem.Weight);
        Assert.Equal("Orders", ordersMenuItem.Meta.Label);
        Assert.Equal("Orders", ordersMenuItem.Meta.TreeAlias);
        Assert.Equal([jcdcdev.Umbraco.Core.Constants.Menus.Content], ordersMenuItem.Meta.Menus);

        var workspaces = manifest.Extensions.OfType<WorkspaceManifest>().ToList();
        Assert.Equal(
            ["invoices-item", "invoices-root", "orders-item", "orders-root", "other-item", "sample-item"],
            workspaces.Select(x => x.Meta.EntityType).OrderBy(x => x).ToArray());
        Assert.All(workspaces, workspace =>
        {
            Assert.Equal("routable", workspace.Kind);
            Assert.Equal("Simple Trees Workspace", workspace.Name);
            Assert.Equal("/App_Plugins/SimpleTrees/dist/simple-trees-workspace.context.js", workspace.Js);
            Assert.StartsWith("SimpleTrees.Workspace", workspace.Alias);
        });

        var treeItem = Assert.Single(manifest.Extensions.OfType<TreeItemManifest>());
        Assert.Equal("SimpleTrees.Tree.Item", treeItem.Alias);
        Assert.Equal("Simple Tree Item", treeItem.Name);
        Assert.Equal("default", treeItem.Kind);
        Assert.Equal(
            ["invoices-item", "invoices-root", "orders-item", "orders-root", "other-item", "sample-item"],
            treeItem.ForEntityTypes.OrderBy(x => x).ToArray());

        var entryPoint = Assert.Single(manifest.Extensions.OfType<BackofficeEntryPointManifest>());
        Assert.Equal("simple-trees.entrypoint", entryPoint.Alias);
        Assert.Equal("simple-trees.entrypoint", entryPoint.Name);
        Assert.Equal("/App_Plugins/SimpleTrees/dist/index.js", entryPoint.Js);
    }

    [Fact]
    public async Task ReadPackageManifestsAsync_ReturnsEntityActionManifestsWithResolvedEntityTypes()
    {
        var reader = CreateReader();
        var manifest = Assert.Single(await reader.ReadPackageManifestsAsync());

        var executeAction = Assert.Single(manifest.Extensions.OfType<EntityExecuteActionManifest>());
        Assert.Equal("sample-execute-action", executeAction.Alias);
        Assert.Equal("Run Sample", executeAction.Name);
        Assert.Equal("entityExecuteAction", executeAction.Type);
        Assert.Equal(7, executeAction.Weight);
        Assert.Equal("icon-run", executeAction.Meta.Icon);
        Assert.Equal("Run Sample", executeAction.Meta.Label);
        Assert.Equal(
            ["custom-entity", "invoices-item", "orders-root", "sample-item"],
            executeAction.ForEntityTypes.OrderBy(x => x).ToArray());

        var urlAction = Assert.Single(manifest.Extensions.OfType<EntityUrlActionManifest>());
        Assert.Equal("sample-url-action", urlAction.Alias);
        Assert.Equal("Open Sample", urlAction.Name);
        Assert.Equal("entityUrlAction", urlAction.Type);
        Assert.Equal(1, urlAction.Weight);
        Assert.Equal("icon-link", urlAction.Meta.Icon);
        Assert.Equal("Open Sample", urlAction.Meta.Label);
        Assert.Equal(["orders-item"], urlAction.ForEntityTypes);
    }

    private static PackageManifestReader CreateReader()
    {
        var context = TestFactory.Context(new SampleEntityType(), new OtherEntityType());
        var ordersTree = new OrdersTree(context);
        var invoicesTree = new InvoicesTree(context);
        ISimpleEntityType[] entityTypes = [new SampleEntityType(), new OtherEntityType()];

        return new PackageManifestReader(
            new SimpleTreeService(TestFactory.Trees(ordersTree, invoicesTree)),
            TestFactory.EntityTypes(entityTypes),
            TestFactory.Menus(new SampleMenu()),
            TestFactory.ExecuteActions(new SampleExecuteAction(weight: 5)),
            TestFactory.UrlActions(new SampleUrlAction()));
    }
}
