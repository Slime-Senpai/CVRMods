using System.Collections.Generic;
using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Components;
using Moe.Sli.SleepPoses.Core;
using Moe.Sli.SleepPoses.Game;
using ZLinq;

namespace Moe.Sli.SleepPoses.Pages;

/// <summary>
/// Choose which avatar settings a pose changes
/// </summary>
public sealed class PosePage
{
    private readonly Page _page = new(Main.ModName, "Pose");
    private readonly AddSettingPage _addPage;
    private readonly SettingPage _settingPage;
    private readonly Category _actions;
    private readonly Button _addButton;
    private readonly Button _clearButton;
    private readonly Category _entries;
    private readonly Category _suggestions;

    private SleepPose _pose;

    private static AvatarPoses Poses => AvatarPoseStorage.Current;

    public PosePage()
    {
        _addPage = new AddSettingPage(AddSetting);
        _settingPage = new SettingPage(Remove);

        _actions = _page.AddCategory("Actions", false);
        _addButton = _actions.AddButton("Add Setting", "Toggle.png", "Add an AAS to this pose", OpenAddPage);
        _addButton.ButtonColour = ButtonColour.Accent;
        _clearButton = _actions.AddButton("Clear", "Trash.png", "Remove everything from this pose", ConfirmClear);
        _clearButton.ButtonColour = ButtonColour.Danger;

        _entries = _page.AddCategory("Changes", canCollapse: false);
        _suggestions = _page.AddCategory("Suggestions", canCollapse: false);

        _page.OnVisibilityChanged += VisibilityChanged;
        AvatarPoseStorage.AvatarChanged += AvatarChanged;
    }

    public void Open(SleepPose pose)
    {
        _pose = pose;
        _page.MenuTitle = PoseLabels.GetName(pose);
        _page.OpenPage();
    }

    private void VisibilityChanged(bool visible, VisibilityChangeSource source)
    {
        if (visible)
            Rebuild();
        else
            AvatarPoseStorage.SaveChanges();
    }

    private void AvatarChanged()
    {
        if (_addPage.IsCurrent || _settingPage.IsCurrent)
            QuickMenuAPI.GoBack();
        else if (_page.IsThisPageOpen)
            Rebuild();
    }

    private void Rebuild()
    {
        var settings = AvatarParameters.GetSettings();

        _actions.Hidden = settings.Count == 0;
        _addButton.Hidden = GetMissing(settings).Count == 0;
        _clearButton.Hidden = Poses.GetEntries(_pose).Count == 0;
        BuildEntries(settings);
        BuildSuggestions(settings);
    }

    private void BuildEntries(List<AvatarSetting> settings)
    {
        _entries.ClearChildren();

        foreach (var setting in settings)
        {
            var entry = Poses.GetEntry(_pose, setting.Id);

            if (entry != null)
                AddEntry(entry, setting, new ActionRow { Title = setting.Name, TrailingText = setting.Describe(entry) });
        }

        foreach (var entry in Poses.GetEntries(_pose).AsValueEnumerable().Where(entry => settings.AsValueEnumerable().All(setting => setting.Id != entry.Setting)))
            AddEntry(entry, null, new ActionRow { Title = entry.Setting, Text = "Not on this avatar anymore" });

        if (settings.Count == 0)
            _entries.AddTextBlock("This avatar has no advanced settings.");
        else if (Poses.GetEntries(_pose).Count == 0)
            _entries.AddTextBlock("This pose doesn't change anything yet.");
    }

    private void AddEntry(PoseEntry entry, AvatarSetting setting, ActionRow row)
    {
        row.OnPress += () => _settingPage.Open(_pose, entry, setting);
        _entries.Add(row);
    }

    private void BuildSuggestions(List<AvatarSetting> settings)
    {
        _suggestions.ClearChildren();

        var suggestions = GetSuggestions(settings);
        _suggestions.Hidden = suggestions.Count == 0;

        foreach (var setting in suggestions)
        {
            var usedBy = Poses.GetPosesWith(setting.Id).AsValueEnumerable().Select(PoseLabels.GetName).JoinToString(", ");
            var row = _suggestions.Add(new ActionRow
            {
                Title = setting.Name,
                Text = $"Also in {usedBy}",
                TrailingText = setting.Describe(setting.Capture()),
                Tooltip = "Add this setting to the pose"
            });
            row.OnPress += () => AddSetting(setting);
        }
    }

    /// <returns>Settings that this pose doesn't change</returns>
    private List<AvatarSetting> GetMissing(List<AvatarSetting> settings) =>
        settings.AsValueEnumerable().Where(setting => Poses.GetEntry(_pose, setting.Id) == null).ToList();

    /// <returns>Missing settings that other poses use</returns>
    private List<AvatarSetting> GetSuggestions(List<AvatarSetting> settings) =>
        GetMissing(settings).AsValueEnumerable().Where(setting => Poses.GetPosesWith(setting.Id).Count > 0).ToList();

    private void AddSetting(AvatarSetting setting)
    {
        var entry = setting.Capture();
        Poses.Add(_pose, entry);
        AvatarPoseStorage.MarkChanged();
        _settingPage.Open(_pose, entry, setting);
    }

    private void Remove(PoseEntry entry)
    {
        Poses.Remove(_pose, entry);
        AvatarPoseStorage.MarkChanged();
    }

    private void OpenAddPage() => _addPage.Open(GetMissing(AvatarParameters.GetSettings()));

    private void ConfirmClear()
    {
        var poses = Poses;
        QuickMenuAPI.ShowConfirm("Clear Pose", "Do you want to clear this pose?", () => Clear(poses));
    }

    private void Clear(AvatarPoses poses)
    {
        if (poses != Poses)
            return;

        poses.Clear(_pose);
        AvatarPoseStorage.MarkChanged();
        AvatarPoseStorage.SaveChanges();
        Rebuild();
    }
}
