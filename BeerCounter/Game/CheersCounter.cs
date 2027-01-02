using System;
using UnityEngine;

namespace Moe.Sli.BeerCounter.Game;

public static class CheersCounter
{
    public const int MaxCheers = 999;

    private static int _cheers;

    public static int Cheers
    {
        get => _cheers;
        set
        {
            _cheers = Mathf.Clamp(value, 0, MaxCheers);
            Changed?.Invoke();
        }
    }

    public static int FinishedBeers => Cheers / BeerSettings.SipsPerBeer.Value;

    public static int Sips => Cheers % BeerSettings.SipsPerBeer.Value;

    public static event Action Changed;
}
