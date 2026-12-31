using System.Reflection;
using MelonLoader;
using Main = Moe.Sli.FuckHoloKyle.Main;

[assembly: MelonGame("ChilloutVR", "ChilloutVR")]
[assembly: MelonInfo(typeof(Main), Main.ModName, "1.0.0", "Slimoe (Slime-Senpai)")]
[assembly: MelonAuthorColor(255, 20, 120, 255)]
[assembly: MelonColor(255, 230, 60, 60)]
[assembly: AssemblyVersion("1.0.0")]
[assembly: AssemblyFileVersion("1.0.0")]

namespace Moe.Sli.FuckHoloKyle;

public class Main : MelonMod
{
    public const string ModName = "FuckHoloKyle";
}
