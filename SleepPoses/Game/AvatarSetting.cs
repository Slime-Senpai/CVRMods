using System.Collections.Generic;
using ABI.CCK.Scripts;
using Moe.Sli.SleepPoses.Core;
using UnityEngine;
using ZLinq;

namespace Moe.Sli.SleepPoses.Game;

/// <summary>
/// An entry of the Advanced Avatar Settings
/// </summary>
public sealed class AvatarSetting
{
    public string Id { get; }
    public string Name { get; }
    public IReadOnlyList<SettingValue> Values { get; }

    private AvatarSetting(CVRAdvancedSettingsUi setting, params SettingValue[] values)
    {
        Id = setting.parameterName;
        Name = setting.name;
        Values = values;
    }

    public static AvatarSetting Create(CVRAdvancedSettingsUi setting)
    {
        var parameter = setting.parameterName;

        return setting.type switch
        {
            "toggle" => new AvatarSetting(setting, SettingValue.Choice(parameter, ["Off", "On"])),
            "dropdown" => new AvatarSetting(setting, SettingValue.Choice(parameter, setting.optionList ?? [])),
            "slider" => new AvatarSetting(setting, SettingValue.Slider(parameter, "", 0f, 100f, 100f)),
            "colorpicker" => new AvatarSetting(setting,
                SettingValue.Slider($"{parameter}-r", "Red", 0f, 255f, 255f),
                SettingValue.Slider($"{parameter}-g", "Green", 0f, 255f, 255f),
                SettingValue.Slider($"{parameter}-b", "Blue", 0f, 255f, 255f)),
            "joystick2d" => new AvatarSetting(setting,
                SettingValue.Slider($"{parameter}-x", "X", setting.minValueX, setting.maxValueX),
                SettingValue.Slider($"{parameter}-y", "Y", setting.minValueY, setting.maxValueY)),
            "joystick3d" => new AvatarSetting(setting,
                SettingValue.Slider($"{parameter}-x", "X", setting.minValueX, setting.maxValueX),
                SettingValue.Slider($"{parameter}-y", "Y", setting.minValueY, setting.maxValueY),
                // The game stores this axis as a fraction of its maximum
                SettingValue.Slider($"{parameter}-z", "Z", setting.minValueZ, setting.maxValueZ, Mathf.Approximately(setting.maxValueZ, 0f) ? 1f : setting.maxValueZ)),
            "inputsingle" => new AvatarSetting(setting, SettingValue.Number(parameter, "")),
            "inputvector2" => new AvatarSetting(setting,
                SettingValue.Number($"{parameter}-x", "X"),
                SettingValue.Number($"{parameter}-y", "Y")),
            "inputvector3" => new AvatarSetting(setting,
                SettingValue.Number($"{parameter}-x", "X"),
                SettingValue.Number($"{parameter}-y", "Y"),
                SettingValue.Number($"{parameter}-z", "Z")),
            _ => null
        };
    }

    public string GetName(SettingValue value) => value.Axis == "" ? Name : value.Axis;

    public PoseEntry Capture()
    {
        var entry = new PoseEntry { Setting = Id };

        foreach (var value in Values)
            entry.Values[value.Parameter] = AvatarParameters.Get(value.Parameter);

        return entry;
    }

    public string Describe(PoseEntry entry) =>
        Values.AsValueEnumerable().Select(value => value.Describe(entry.Values.GetValueOrDefault(value.Parameter))).JoinToString(", ");
}
