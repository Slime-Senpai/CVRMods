using System;
using System.Collections.Generic;
using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Components;
using Moe.Sli.SleepPoses.Game;

namespace Moe.Sli.SleepPoses.Pages;

/// <summary>
/// Page to add AAS to the pose
/// </summary>
public sealed class AddSettingPage
{
    private readonly Page _page = new(Main.ModName, "Add Setting");
    private readonly Category _settings;
    private readonly Action<AvatarSetting> _onPicked;

    public bool IsCurrent => QuickMenuAPI.CurrentPage == _page;

    public AddSettingPage(Action<AvatarSetting> onPicked)
    {
        _onPicked = onPicked;
        _settings = _page.AddCategory("Settings", false);
    }

    public void Open(IEnumerable<AvatarSetting> settings)
    {
        _settings.ClearChildren();

        foreach (var setting in settings)
        {
            var row = _settings.Add(new ActionRow { Title = setting.Name, TrailingText = setting.Describe(setting.Capture()) });
            row.OnPress += () => Pick(setting);
        }

        _page.OpenPage();
    }

    private void Pick(AvatarSetting setting)
    {
        QuickMenuAPI.GoBack();
        _onPicked(setting);
    }
}
