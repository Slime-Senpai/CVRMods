using System.Reflection;
using MelonLoader;
using Moe.Sli.BeerCounter.Game;
using Moe.Sli.BeerCounter.QuickMenu;
using Main = Moe.Sli.BeerCounter.Main;

[assembly: MelonGame("ChilloutVR", "ChilloutVR")]
[assembly: MelonInfo(typeof(Main), Main.ModName, "1.0.0", "Slimoe (Slime-Senpai)")]
[assembly: MelonAuthorColor(255, 20, 120, 255)]
[assembly: MelonColor(255, 245, 180, 60)]
[assembly: AssemblyVersion("1.0.0")]
[assembly: AssemblyFileVersion("1.0.0")]

namespace Moe.Sli.BeerCounter;

public class Main : MelonMod
{
    public const string ModName = "BeerCounter";

    public override void OnInitializeMelon()
    {
        BeerSettings.Load();
        BeerProp.Listen();
        BeerMenuPage.Start();
    }

    public override void OnUpdate() => BeerProp.Update();
}
