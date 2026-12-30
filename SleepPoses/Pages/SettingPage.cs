using System;
using System.Collections.Generic;
using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Components;
using Moe.Sli.SleepPoses.Core;
using Moe.Sli.SleepPoses.Game;
using UnityEngine;

namespace Moe.Sli.SleepPoses.Pages;

/// <summary>
/// Configure an AAS (choose/change value, delete)
/// </summary>
public sealed class SettingPage
{
    private readonly Page _page = new(Main.ModName, "Setting");
    private readonly Category _values;
    private readonly Action<PoseEntry> _onRemoved;

    private PoseEntry _entry;

    public bool IsCurrent => QuickMenuAPI.CurrentPage == _page;

    public SettingPage(Action<PoseEntry> onRemoved)
    {
        _onRemoved = onRemoved;
        _page.AddHeaderButton("Remove", "Trash.png", "Remove this AAS from the pose").OnPress += Remove;
        _values = _page.AddCategory("Values", false);
        _page.OnVisibilityChanged += VisibilityChanged;
    }

    public void Open(SleepPose pose, PoseEntry entry, AvatarSetting setting)
    {
        _entry = entry;
        _page.MenuTitle = setting?.Name ?? entry.Setting;
        _page.MenuSubtitle = PoseLabels.GetName(pose);
        _values.ClearChildren();

        if (setting == null)
        {
            _values.AddTextBlock("Your avatar doesn't have this setting anymore.");
        }
        else
        {
            foreach (var value in setting.Values)
                AddValue(setting.GetName(value), value);
        }

        _page.OpenPage();
    }

    private void AddValue(string name, SettingValue value)
    {
        switch (value.Kind)
        {
            case SettingValueKind.Choice:
                AddOptions(value);
                break;
            case SettingValueKind.Slider:
                AddSlider(name, value);
                break;
            case SettingValueKind.Number:
                AddNumber(name, value);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(value), value.Kind, null);
        }
    }

    private void AddOptions(SettingValue value)
    {
        var rows = new List<ActionRow>();

        for (var i = 0; i < value.Options.Length; i++)
        {
            var option = i;
            var row = _values.Add(new ActionRow { Title = value.Options[i] });
            row.OnPress += () => Pick(value, option, rows);
            rows.Add(row);
        }

        ShowPicked(value, rows);
    }

    private void Pick(SettingValue value, int option, List<ActionRow> rows)
    {
        SetValue(value, option);
        ShowPicked(value, rows);
    }

    private void ShowPicked(SettingValue value, List<ActionRow> rows)
    {
        for (var i = 0; i < rows.Count; i++)
            rows[i].Selected = i == Mathf.RoundToInt(GetValue(value));
    }

    private void AddSlider(string name, SettingValue value)
    {
        var slider = _values.AddSlider(name, "", GetValue(value) * value.Scale, value.Min, value.Max, value.Decimals);
        slider.OnValueUpdated += shown => SetValue(value, shown / value.Scale);
    }

    private void AddNumber(string name, SettingValue value)
    {
        var row = _values.Add(new ActionRow { Title = name, TrailingText = value.Describe(GetValue(value)) });
        row.OnPress += () => QuickMenuAPI.OpenNumberInput(name, GetValue(value), number =>
        {
            SetValue(value, number);
            row.TrailingText = value.Describe(number);
        });
    }

    private float GetValue(SettingValue value) => _entry.Values.GetValueOrDefault(value.Parameter);

    private void SetValue(SettingValue value, float number)
    {
        _entry.Values[value.Parameter] = number;
        AvatarPoseStorage.MarkChanged();
    }

    private void Remove()
    {
        _onRemoved(_entry);
        QuickMenuAPI.GoBack();
    }

    private static void VisibilityChanged(bool visible, VisibilityChangeSource source)
    {
        if (!visible)
            AvatarPoseStorage.SaveChanges();
    }
}
