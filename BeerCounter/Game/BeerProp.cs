using System;
using System.Collections.Generic;
using ABI_RC.Core.Player;
using ABI_RC.Core.PropManagement;
using ABI_RC.Systems.GameEventSystem;

namespace Moe.Sli.BeerCounter.Game;

public static class BeerProp
{
    private static readonly Dictionary<PropSoul, Beer> Beers = [];

    public static bool IsSpawned => Beers.Count > 0;

    public static event Action Changed;

    public static void Listen()
    {
        CVRGameEventSystem.Spawnable.OnPropSpawned.AddListener(OnPropSpawned);
        CVRGameEventSystem.Spawnable.OnPropDestroyed.AddListener(OnPropDestroyed);
    }

    public static void Toggle()
    {
        if (IsSpawned)
            DeleteProp();
        else
            DropProp();
    }

    public static void Update()
    {
        foreach (var beer in Beers.Values)
            beer?.Update();
    }

    private static void DropProp() => PlayerSetup.Instance.DropProp(BeerSettings.PropId.Value);

    private static void DeleteProp()
    {
        foreach (var soul in new List<PropSoul>(Beers.Keys))
            PropUserActions.DeleteProp(soul);
    }

    private static bool IsBeerSpawnedByMe(PropSoul soul) => soul.ObjectId == BeerSettings.PropId.Value && soul.IsSpawnedByMe;

    private static void OnPropSpawned(string spawner, PropSoul soul)
    {
        if (!IsBeerSpawnedByMe(soul))
            return;

        Beers[soul] = Beer.FromProp(soul.Spawnable);
        Changed?.Invoke();
    }

    private static void OnPropDestroyed(string spawner, PropSoul soul)
    {
        if (Beers.Remove(soul))
            Changed?.Invoke();
    }
}
