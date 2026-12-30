using System.Globalization;
using UnityEngine;

namespace Moe.Sli.SleepPoses.Game;

public enum SettingValueKind
{
    Choice,
    Slider,
    Number
}

/// <summary>
/// One value of a single avatar setting stored in a single animator parameter
/// </summary>
public sealed class SettingValue
{
    public string Parameter { get; }
    public SettingValueKind Kind { get; }

    public string Axis { get; }

    public string[] Options { get; private set; } = [];

    public float Min { get; private set; }

    public float Max { get; private set; }

    public float Scale { get; private set; } = 1f;

    public int Decimals => Mathf.Abs(Max - Min) > 10f ? 0 : 2;

    private SettingValue(SettingValueKind kind, string parameter, string axis)
    {
        Kind = kind;
        Parameter = parameter;
        Axis = axis;
    }

    public static SettingValue Choice(string parameter, string[] options) => new(SettingValueKind.Choice, parameter, "") { Options = options };

    public static SettingValue Slider(string parameter, string axis, float min, float max, float scale = 1f) =>
        new(SettingValueKind.Slider, parameter, axis) { Min = min, Max = max, Scale = scale };

    public static SettingValue Number(string parameter, string axis) => new(SettingValueKind.Number, parameter, axis);

    public string Describe(float value) => Kind switch
    {
        SettingValueKind.Choice => DescribeOption(Mathf.RoundToInt(value)),
        SettingValueKind.Slider => (value * Scale).ToString("F" + Decimals, CultureInfo.InvariantCulture),
        _ => value.ToString("0.####", CultureInfo.InvariantCulture)
    };

    private string DescribeOption(int option) => option >= 0 && option < Options.Length ? Options[option] : option.ToString(CultureInfo.InvariantCulture);
}
