using ABI.CCK.Components;
using UnityEngine;

namespace Moe.Sli.BeerCounter.Game;

public class SyncedNumber
{
    private readonly CVRSpawnable _prop;
    private readonly int _index;

    private int? _shownValue;

    public int Value
    {
        get => (int)_prop.GetValue(_index);
        set
        {
            if (!Mathf.Approximately(_prop.GetValue(_index), value))
                _prop.SetValue(_index, value);

            _shownValue = value;
        }
    }

    public bool Changed => _shownValue != null && Value != _shownValue;

    private SyncedNumber(CVRSpawnable prop, int index)
    {
        _prop = prop;
        _index = index;
    }

    public static SyncedNumber FromProp(CVRSpawnable prop, string name)
    {
        var index = prop.syncValues.FindIndex(value => value.name == name);

        return index < 0 ? null : new SyncedNumber(prop, index);
    }
}
