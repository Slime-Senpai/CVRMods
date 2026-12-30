using System.Reflection;
using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.Home;

namespace Moe.Sli.Shared;

internal static class SlimeCategory
{
    private const string ModName = "SlimesMods";
    private const string IconName = "Bird.svg";

    public static TileSection AddSection(string name)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"Icons/{IconName}");
        var category = new TileCategory(ModName, "Slime's Mods", QuickMenuAPI.PrepareIcon(ModName, IconName, stream));

        return category.AddSection(name);
    }
}
