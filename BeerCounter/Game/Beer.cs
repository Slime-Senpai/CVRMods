using ABI.CCK.Components;

namespace Moe.Sli.BeerCounter.Game;

public class Beer
{
    private readonly CVRSpawnable _prop;
    private readonly SyncedNumber _cheers;
    private readonly SyncedNumber _sipsPerBeer;

    private bool _isStarted;

    private Beer(CVRSpawnable prop, SyncedNumber cheers, SyncedNumber sipsPerBeer)
    {
        _prop = prop;
        _cheers = cheers;
        _sipsPerBeer = sipsPerBeer;
    }

    public static Beer FromProp(CVRSpawnable prop)
    {
        var cheers = SyncedNumber.FromProp(prop, "Cheers");
        var sipsPerBeer = SyncedNumber.FromProp(prop, "SipsPerBeer");

        if (cheers == null || sipsPerBeer == null)
            return null;

        return new Beer(prop, cheers, sipsPerBeer);
    }

    public void Update()
    {
        if (!_prop || !_prop.isActiveAndEnabled)
            return;

        // The game can still reset the numbers in the frame after it switched the prop on, so we wait a frame
        if (!_isStarted)
        {
            _isStarted = true;

            return;
        }

        if (_cheers.Changed)
            CheersCounter.Cheers = _cheers.Value;

        if (_sipsPerBeer.Changed)
            BeerSettings.SipsPerBeer.Value = _sipsPerBeer.Value;

        _cheers.Value = CheersCounter.Cheers;
        _sipsPerBeer.Value = BeerSettings.SipsPerBeer.Value;
    }
}
