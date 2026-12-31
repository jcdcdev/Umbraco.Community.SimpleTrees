using Umbraco.Cms.Core.Models;
using Umbraco.Community.SimpleTrees.Core.Composing.Collections;
using Umbraco.Community.SimpleTrees.Core.Models;
using Umbraco.Community.SimpleTrees.Web.Models;

namespace Umbraco.Community.SimpleTrees.Tests;

internal sealed class SampleEntityType : SimpleEntityType
{
    public override string Icon => "icon-sample";
}

internal sealed class OtherEntityType : SimpleEntityType
{
    public override string Icon => "icon-other";
}

internal class OrdersTree(ISimpleTreeContext context) : SimpleTree(context)
{
    public override string Name => "Orders";

    public ISimpleTreeItem CreateItemForTest(
        string name,
        string unique,
        string parentUnique,
        string icon = "icon-item",
        bool isFolder = false,
        bool hasChildren = false,
        string? parentEntityType = null) =>
        CreateItem(name, unique, parentUnique, icon, isFolder, hasChildren, parentEntityType);

    public ISimpleTreeItem CreateEntityItemForTest<T>(
        string name,
        string unique,
        string parentUnique,
        bool isFolder = false,
        bool hasChildren = false,
        string? parentEntityType = null) where T : ISimpleEntityType =>
        CreateItem<T>(name, unique, parentUnique, isFolder, hasChildren, parentEntityType);

    public ISimpleTreeItem CreateRootItemForTest(
        string name,
        string unique,
        string icon = "icon-folder",
        bool isFolder = false,
        bool hasChildren = false) =>
        CreateRootItem(name, unique, icon, isFolder, hasChildren);

    public PagedModel<ISimpleTreeItem> EmptyResultForTest() => EmptyResult();

    public override Task<PagedModel<ISimpleTreeItem>> GetTreeRootAsync(int skip, int take, bool foldersOnly) =>
        Task.FromResult(EmptyResultForTest());

    public override Task<PagedModel<ISimpleTreeItem>> GetTreeChildrenAsync(string entityType, string parentUnique, int skip, int take, bool foldersOnly) =>
        Task.FromResult(EmptyResultForTest());
}

internal sealed class InvoicesTree(ISimpleTreeContext context) : OrdersTree(context)
{
    public override string Name => "Invoices";
}

internal sealed class StubTree(
    ISimpleTreeContext context,
    string name,
    Func<int, int, bool, PagedModel<ISimpleTreeItem>> roots,
    Func<string, string, int, int, bool, PagedModel<ISimpleTreeItem>>? children = null) : SimpleTree(context)
{
    public override string Name => name;

    public override Task<PagedModel<ISimpleTreeItem>> GetTreeRootAsync(int skip, int take, bool foldersOnly) =>
        Task.FromResult(roots(skip, take, foldersOnly));

    public override Task<PagedModel<ISimpleTreeItem>> GetTreeChildrenAsync(string entityType, string parentUnique, int skip, int take, bool foldersOnly) =>
        Task.FromResult(children?.Invoke(entityType, parentUnique, skip, take, foldersOnly) ?? new PagedModel<ISimpleTreeItem>(0, []));
}

internal sealed class SampleMenu : SimpleMenu
{
    public override string Name => "Sample Menu";
    public override string[] Sections => ["Umb.Section.Media", "Umb.Section.Members"];
}

internal sealed class SampleExecuteAction(int weight = 0) : SimpleEntityExecuteAction
{
    public override string Icon => "icon-run";
    public override string Name => "Run Sample";
    public override int Weight => weight;
    public override Type[] ForTreeRoots => [typeof(OrdersTree)];
    public override Type[] ForTreeItems => [typeof(InvoicesTree)];
    public override Type[] ForSimpleEntityTypes => [typeof(SampleEntityType)];
    public override string[] ForEntityTypes => ["custom-entity", "orders-root"];
    public override Task<SimpleEntityActionExecuteResponse> ExecuteAsync(string unique, string entityType) =>
        Task.FromResult(SimpleEntityActionExecuteResponse.Success("Done", unique));
}

internal sealed class SampleUrlAction : SimpleEntityUrlAction
{
    public override string Icon => "icon-link";
    public override string Name => "Open Sample";
    public override Type[] ForTreeItems => [typeof(OrdersTree)];
    public override Task<Uri> GetUrlAsync(string unique, string entityType) =>
        Task.FromResult(new Uri($"https://example.test/{entityType}/{unique}"));
}

internal static class TestFactory
{
    public static SimpleEntityTypeCollection EntityTypes(params ISimpleEntityType[] types) =>
        new(() => types);

    public static SimpleTreeContext Context(params ISimpleEntityType[] types) =>
        new(EntityTypes(types.Length == 0 ? [new SampleEntityType(), new OtherEntityType()] : types));

    public static SimpleTreeCollection Trees(params ISimpleTree[] trees) =>
        new(() => trees);

    public static SimpleMenuCollection Menus(params ISimpleMenu[] menus) =>
        new(() => menus);

    public static SimpleEntityExecuteActionCollection ExecuteActions(params ISimpleEntityExecuteAction[] actions) =>
        new(() => actions);

    public static SimpleEntityUrlActionCollection UrlActions(params ISimpleEntityUrlAction[] actions) =>
        new(() => actions);

    public static ISimpleTreeItem Item(
        string name,
        string unique,
        string entityType = "",
        string icon = "icon-document",
        bool isFolder = false,
        bool hasChildren = false,
        ISimpleTreeItemParent? parent = null) =>
        new SimpleTreeItem(name, unique, entityType, icon)
        {
            IsFolder = isFolder,
            HasChildren = hasChildren,
            Parent = parent
        };
}
