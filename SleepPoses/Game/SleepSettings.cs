using MelonLoader;
using Moe.Sli.SleepPoses.Core;

namespace Moe.Sli.SleepPoses.Game;

public static class SleepSettings
{
    private static MelonPreferences_Category _category;

    public static MelonPreferences_Entry<float> Lean { get; private set; }
    public static MelonPreferences_Entry<float> Roll { get; private set; }
    public static MelonPreferences_Entry<float> HoldTime { get; private set; }

    public static DetectionLimits Limits => new(Lean.Value, Roll.Value, HoldTime.Value);

    public static void Load()
    {
        _category = MelonPreferences.CreateCategory(Main.ModName, "Sleep Poses");
        Lean = _category.CreateEntry("Lean", 50f, "Lean to Lie Down", "How far your head has to lean before you count as laying down.");
        Roll = _category.CreateEntry("Roll", 60f, "Roll to a Side", "How far you have to roll from your back to count as laying on a side.");
        HoldTime = _category.CreateEntry("HoldTime", 2f, "Hold Time", "How long you have to stay in a new pose before your avatar changes");
    }

    public static void Save() => _category.SaveToFile(false);
}
