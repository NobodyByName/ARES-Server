using Ares.Structs.Game.UI;

namespace Ares.Structs.Tests.Game;

public sealed class UiWidgetsBatchOneCatalogTests
{
    [Fact]
    public void Entries_MatchExtractedCountsAndCommonSchema()
    {
        IReadOnlyList<UiWidgetsBatchOneEntry> entries = UiWidgetsBatchOneCatalog.Entries;
        Assert.Equal(11, entries.Count);
        Assert.Equal(11, entries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.All(entries, e =>
        {
            Assert.StartsWith("/Game/Pioneer/UI/Widgets/Button/StyleSheetBundles/", e.PackagePath, StringComparison.Ordinal);
            Assert.Equal("ScriptImport:2da1ca0eaf7eb35f", e.ExportClass);
            Assert.NotNull(e.DefaultStyle);
            Assert.NotNull(e.HoveredStyle);
            Assert.NotNull(e.DisabledStyle);
        });
        Assert.Equal(5, entries.Count(e => e.AssetName.StartsWith("DA_UIStyleBundle_", StringComparison.Ordinal)));
        Assert.Equal(6, entries.Count(e => e.AssetName.StartsWith("DA_UI_ButtonStyle_", StringComparison.Ordinal)));
    }

    [Fact]
    public void Entries_PreserveKeyOverridesAndNullAbsentStates()
    {
        IReadOnlyList<UiWidgetsBatchOneEntry> entries = UiWidgetsBatchOneCatalog.Entries;

        UiWidgetsBatchOneEntry primary = Assert.Single(entries, e => e.AssetName == "DA_UIStyleBundle_PrimaryButton");
        Assert.Equal(38, primary.SerialSize);
        Assert.Null(primary.SelectedStyle);
        Assert.Null(primary.SelectedHoverStyle);
        Assert.Null(primary.SelectedDisabledStyle);
        Assert.Equal(26, primary.DefaultStyle!.BackplateColor);

        UiWidgetsBatchOneEntry social = Assert.Single(entries, e => e.AssetName == "DA_UIStyleBundle_SocialToggleDiscriminatorButton");
        Assert.Equal(155, social.SerialSize);
        Assert.Equal("/Game/Pioneer/UI/Assets/Social/T_UI_Icon_hidden.T_UI_Icon_hidden", social.DefaultStyle!.IconOverridePath);
        Assert.Equal("/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_Tracking_Active.T_UI_Icon_Tracking_Active", social.SelectedStyle!.IconOverridePath);
        Assert.False(social.DisabledStyle!.IsIconVisible);

        UiWidgetsBatchOneEntry darkPrimary = Assert.Single(entries, e => e.AssetName == "DA_UI_ButtonStyle_DarkBackground_Primary");
        Assert.Equal(128, darkPrimary.SerialSize);
        Assert.Equal("/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_Button-State_Enabled.T_UI_Icon_Button-State_Enabled", darkPrimary.SelectedStyle!.IconOverridePath);
    }
}
