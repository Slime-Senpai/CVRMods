using System.Reflection;
using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.Home;
using ABI_RC.Systems.UI.UILib.UIObjects;
using Moe.Sli.SleepPoses.Game;
using Moe.Sli.Shared;

namespace Moe.Sli.SleepPoses.Pages;

public static class SleepMenu
{
    public const string PageName = "Sleep Poses";
    public const string SleepIcon = "coui://uiresources/Common/gfx/afk_enabled.svg";
    public const string Description = "Change your AAS automatically when you lie on your back and sides. Useful for laying down animations";

    private const string PageOnlyVariant = "Page Only";

    private static string _onIcon;
    private static string _offIcon;

    public static void Start() => QuickMenuAPI.WhenReady(BuildMenu);

    private static void BuildMenu()
    {
        _onIcon = PrepareIcon("Asleep.svg");
        _offIcon = PrepareIcon("Awake.svg");

        var page = new Page(Main.ModName, PageName);
        _ = new SleepPage(page);
        var section = SlimeCategory.AddSection(PageName);
        _ = new Tile(Main.ModName, "Switch", section, PageName, BuildSwitch);
        var setup = new Tile(Main.ModName, "Setup", section, "Sleep Poses Page", tile => BuildSetup(tile, page)) { FirstVariantName = "Page and Toggle" };
        setup.AddVariant(PageOnlyVariant, 1, 1);
    }

    private static string PrepareIcon(string fileName)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"Icons/{fileName}");

        return QuickMenuAPI.PrepareIcon(Main.ModName, fileName, stream);
    }

    private static void BuildSwitch(TileInstance tile)
    {
        var button = tile.AddButton(PageName, SleepIcon, Description, PressSwitch);

        void ShowState()
        {
            button.Active = SleepTracker.IsOn;
            button.Disabled = !SleepTracker.CanBeOn;
        }

        ShowState();
        SleepTracker.Changed += ShowState;
        tile.OnRemoved += () => SleepTracker.Changed -= ShowState;
    }

    private static void BuildSetup(TileInstance tile, Page page)
    {
        var button = tile.AddButton(PageName, _onIcon, "Sleep Poses Page");
        button.LinkedPage = page;

        if (tile.Variant.Name == PageOnlyVariant)
            return;

        button.Tooltip = "Sleep Poses Page. Double click to toggle posing";
        button.WaitForDoublePress = true;
        button.OnDoublePress += PressSwitch;

        void ShowState() => button.Icon = SleepTracker.IsOn ? _onIcon : _offIcon;

        ShowState();
        SleepTracker.Changed += ShowState;
        tile.OnRemoved += () => SleepTracker.Changed -= ShowState;
    }

    private static void PressSwitch()
    {
        SleepTracker.SetOn(!SleepTracker.IsOn);

        if (SleepTracker.IsOn && AvatarPoseStorage.Current.IsEmpty)
            QuickMenuAPI.ShowAlertToast("This avatar has no sleep poses yet.");
    }
}
