using System.Reflection;
using MelonLoader;
using MelonLoader.Logging;
using Moe.Sli.SleepPoses.Game;
using Moe.Sli.SleepPoses.Pages;
using Main = Moe.Sli.SleepPoses.Main;

[assembly: MelonGame("ChilloutVR", "ChilloutVR")]
[assembly: MelonInfo(typeof(Main), Main.ModName, "1.0.0", "Slimoe (Slime-Senpai)")]
[assembly: MelonAuthorColor(255, 20, 120, 255)]
[assembly: MelonColor(255, 55, 60, 170)]
[assembly: AssemblyVersion("1.0.0")]
[assembly: AssemblyFileVersion("1.0.0")]

namespace Moe.Sli.SleepPoses;

public class Main : MelonMod
{
    public const string ModName = "SleepPoses";

    public static readonly MelonLogger.Instance Logger = new(ModName, ColorARGB.FromArgb(255, 55, 60, 170));

    public override void OnInitializeMelon()
    {
        SleepSettings.Load();
        AvatarPoseStorage.Start();
        SleepTracker.Start();
        SleepMenu.Start();
    }

    public override void OnApplicationQuit() => AvatarPoseStorage.SaveChanges();
}
