using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Components;
using Moe.Sli.BeerCounter.Game;

namespace Moe.Sli.BeerCounter.QuickMenu;

public static class BeerMenuPage
{
    private static ActionRow _count;
    private static Button _addOneButton;
    private static Button _removeOneButton;
    private static Button _resetButton;
    private static Button _toggleButton;
    private static SliderFloat _sipsSlider;

    public static void Start() => QuickMenuAPI.WhenReady(Build);

    private static void Build()
    {
        BeerIcons.Load();

        var page = new Page(Main.ModName, "Beer");
        page.OnVisibilityChanged += OnVisibilityChanged;
        BeerTiles.Build(page);

        var count = page.AddCategory("Cheers Count");
        _count = count.Add(new ActionRow { Icon = BeerIcons.Beer, Pressable = false });
        _toggleButton = count.AddButton("", "", "Shows your count to everyone. Grab it once and it follows you", BeerProp.Toggle);
        _addOneButton = count.AddButton("Add 1", BeerIcons.Add, "Cheers! You can also click your beer", () => CheersCounter.Cheers++);
        _removeOneButton = count.AddButton("Remove 1", BeerIcons.Remove, "Takes 1 back", () => CheersCounter.Cheers--);
        _resetButton = count.AddButton("Reset", "reset", "Sets your count back to 0", () => CheersCounter.Cheers = 0);

        var settings = page.AddCategory("Settings");
        _sipsSlider = settings.AddSlider("Sips per Beer", "How many sips until the glass is empty and you get a new one", BeerSettings.SipsPerBeer.Value, 1, 30, 0);
        _sipsSlider.OnValueUpdated += SetSipsPerBeer;

        CheersCounter.Changed += ShowCheers;
        BeerSettings.SipsPerBeer.OnEntryValueChanged.Subscribe(OnSipsPerBeerChanged);
        BeerProp.Changed += UpdateToggle;
        ShowCheers();
        UpdateToggle();
    }

    private static void SetSipsPerBeer(float sips) => BeerSettings.SipsPerBeer.Value = (int)sips;

    private static void OnSipsPerBeerChanged(int oldSips, int sips)
    {
        _sipsSlider.SetSliderValue(sips);
        ShowCheers();
    }

    private static void OnVisibilityChanged(bool isVisible, VisibilityChangeSource source)
    {
        if (!isVisible)
            BeerSettings.Save();
    }

    private static void ShowCheers()
    {
        var cheers = CheersCounter.Cheers;

        _count.Title = cheers == 1 ? "1 Cheer" : $"{cheers} Cheers";
        _count.Text = CheersCounter.FinishedBeers > 0 ? $"{CheersCounter.Sips} + {CheersCounter.FinishedBeers}×{BeerSettings.SipsPerBeer.Value}" : "";

        _addOneButton.Disabled = cheers == CheersCounter.MaxCheers;
        _removeOneButton.Disabled = cheers == 0;
        _resetButton.Disabled = cheers == 0;
    }

    private static void UpdateToggle()
    {
        if (BeerProp.IsSpawned)
        {
            _toggleButton.ButtonText = "Remove Beer";
            _toggleButton.ButtonIcon = BeerIcons.BeerWithEye;
            _toggleButton.ButtonColour = ButtonColour.Accent;
        }
        else
        {
            _toggleButton.ButtonText = "Get Beer";
            _toggleButton.ButtonIcon = BeerIcons.Beer;
            _toggleButton.ButtonColour = ButtonColour.Default;
        }
    }
}
