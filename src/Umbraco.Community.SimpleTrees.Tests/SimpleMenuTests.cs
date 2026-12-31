using Umbraco.Community.SimpleTrees.Core.Models;

namespace Umbraco.Community.SimpleTrees.Tests;

public class SimpleMenuTests
{
    [Fact]
    public void AliasAndConditions_UseTypeNameAndConfiguredSections()
    {
        var menu = new SampleMenu();

        var condition = Assert.Single(menu.Conditions);

        Assert.Equal("SampleMenu", menu.Alias);
        Assert.Equal("Sample Menu", menu.Name);
        Assert.Equal(["Umb.Section.Media", "Umb.Section.Members"], menu.Sections);
        Assert.Equal(jcdcdev.Umbraco.Core.Constants.Conditions.SectionAlias, condition.Alias);
        Assert.Equal(menu.Sections, condition.OneOf!.Cast<string>().ToArray());
    }

    [Fact]
    public void DefaultSections_UsesContentSection()
    {
        var menu = new DefaultMenu();

        var condition = Assert.Single(menu.Conditions);

        Assert.Equal([jcdcdev.Umbraco.Core.Constants.Sections.Content], menu.Sections);
        Assert.Equal(menu.Sections, condition.OneOf!.Cast<string>().ToArray());
    }

    private sealed class DefaultMenu : SimpleMenu
    {
        public override string Name => "Default Menu";
    }
}
