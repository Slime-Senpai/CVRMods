using MelonLoader;
using MelonLoader.Preferences;

namespace Moe.Sli.BeerCounter.Game;

public static class BeerSettings
{
    private static MelonPreferences_Category _category;

    public static MelonPreferences_Entry<int> SipsPerBeer { get; private set; }

    public static MelonPreferences_Entry<string> PropId { get; private set; }

    public static void Load()
    {
        _category = MelonPreferences.CreateCategory(Main.ModName, "Beer Counter");
        SipsPerBeer = _category.CreateEntry("SipsPerBeer", 10, "Sips per Beer", "How many sips until the glass is empty", validator: new ValueRange<int>(1, int.MaxValue));
        PropId = _category.CreateEntry("PropId", "00f5c625-8604-4882-bdce-789717b2e478", "Beer Prop Id", "Id of the uploaded beer to bring out", dont_save_default: true);
    }

    public static void Save() => _category.SaveToFile(false);
}
