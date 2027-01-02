using System.Reflection;
using ABI_RC.Systems.UI.UILib;

namespace Moe.Sli.BeerCounter.QuickMenu;

public static class BeerIcons
{
    public static string Beer { get; private set; }
    public static string BeerWithEye { get; private set; }
    public static string Add { get; private set; }
    public static string Remove { get; private set; }

    public static void Load()
    {
        Beer = Prepare("Beer.svg");
        BeerWithEye = Prepare("BeerWithEye.svg");
        Add = Prepare("Add.svg");
        Remove = Prepare("Remove.svg");
    }

    private static string Prepare(string fileName)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"Icons/{fileName}");

        return QuickMenuAPI.PrepareIcon(Main.ModName, fileName, stream);
    }
}
