using ABI_RC.Systems.UI.UILib.Home;
using ABI_RC.Systems.UI.UILib.UIObjects;
using Moe.Sli.BeerCounter.Game;
using Moe.Sli.Shared;
using UnityEngine;

namespace Moe.Sli.BeerCounter.QuickMenu;

public static class BeerTiles
{
    private const string PageAndToggleVariant = "Page and Toggle";
    private const string PageAndCheersVariant = "Page and Cheers";

    private static readonly Color BeerColour = new Color32(200, 120, 15, 255);

    public static void Build(Page page)
    {
        var section = SlimeCategory.AddSection("Beer");
        _ = new Tile(Main.ModName, "Cheers", section, "Cheers", BuildCheers);
        var beer = new Tile(Main.ModName, "Beer", section, "Beer", tile => BuildBeer(tile, page)) { FirstVariantName = "Page Only" };
        beer.AddVariant(PageAndToggleVariant, 1, 1);
        beer.AddVariant(PageAndCheersVariant, 1, 1);
    }

    private static void BuildCheers(TileInstance tile)
    {
        var button = tile.AddButton("Cheers!", BeerIcons.Beer, "Adds 1", () => CheersCounter.Cheers++);
        ShowCheers(tile, button);
    }

    private static void BuildBeer(TileInstance tile, Page page)
    {
        var button = tile.AddButton("Beer", BeerIcons.Beer, "Opens the Beer Counter Page");
        button.LinkedPage = page;

        switch (tile.Variant.Name)
        {
            case PageAndToggleVariant:
                button.Tooltip = "Opens the Beer Counter Page. Double click to toggle the beer";
                button.WaitForDoublePress = true;
                button.OnDoublePress += BeerProp.Toggle;
                ShowBeer(tile, button);
                break;
            case PageAndCheersVariant:
                button.Tooltip = "Opens the Beer Counter Page. Double click to add 1";
                button.WaitForDoublePress = true;
                button.OnDoublePress += () => CheersCounter.Cheers++;
                ShowCheers(tile, button);
                break;
        }
    }

    private static void ShowCheers(TileInstance tile, TileButton button)
    {
        button.BadgeColour = BeerColour;

        void UpdateBadge() => button.Badge = CheersCounter.Cheers.ToString();

        UpdateBadge();
        CheersCounter.Changed += UpdateBadge;
        tile.OnRemoved += () => CheersCounter.Changed -= UpdateBadge;
    }

    private static void ShowBeer(TileInstance tile, TileButton button)
    {
        void ShowState() => button.Icon = BeerProp.IsSpawned ? BeerIcons.BeerWithEye : BeerIcons.Beer;

        ShowState();
        BeerProp.Changed += ShowState;
        tile.OnRemoved += () => BeerProp.Changed -= ShowState;
    }
}
