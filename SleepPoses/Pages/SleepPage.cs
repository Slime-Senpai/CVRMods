using System.Collections.Generic;
using System.Globalization;
using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Components;
using MelonLoader;
using Moe.Sli.SleepPoses.Core;
using Moe.Sli.SleepPoses.Game;
using ZLinq;

namespace Moe.Sli.SleepPoses.Pages;

public sealed class SleepPage
{
    private static readonly SleepPose[] Poses = [SleepPose.LeftSide, SleepPose.RightSide, SleepPose.Back, SleepPose.Upright];

    private readonly PosePage _posePage = new();
    private readonly ActionRow _switch;
    private readonly DetectionRow _detection;
    private readonly Dictionary<SleepPose, ActionRow> _poseRows = new();

    public SleepPage(Page page)
    {
        var status = page.AddCategory("Status", false);
        _switch = status.Add(new ActionRow { Icon = SleepMenu.SleepIcon, Title = SleepMenu.PageName, Pressable = false });
        _switch.OnSwitchUpdated += SleepTracker.SetOn;

        var poses = page.AddCategory("Poses", canCollapse: false);

        foreach (var pose in Poses)
            _poseRows[pose] = AddPose(poses, pose);

        var detection = page.AddCategory("Detection", canCollapse: false);
        _detection = new DetectionRow(detection);
        AddSetting(detection, SleepSettings.Lean, 40f, 80f, 0, "0°");
        AddSetting(detection, SleepSettings.Roll, 40f, 85f, 0, "0°");
        AddSetting(detection, SleepSettings.HoldTime, 0.5f, 10f, 1, "0.0 s");

        page.OnVisibilityChanged += VisibilityChanged;
        SleepTracker.Changed += Update;
        AvatarPoseStorage.AvatarChanged += Update;
        Update();
    }

    private ActionRow AddPose(Category category, SleepPose pose)
    {
        var row = category.Add(new ActionRow { Icon = PoseLabels.GetIcon(pose), Title = PoseLabels.GetName(pose) });
        row.OnPress += () => _posePage.Open(pose);

        return row;
    }

    private static void AddSetting(Category category, MelonPreferences_Entry<float> setting, float min, float max, int decimals, string format)
    {
        var slider = category.AddSlider(setting.DisplayName, setting.Description, setting.Value, min, max, decimals, setting.DefaultValue, true);
        slider.ValueFormatter = value => value.ToString(format, CultureInfo.InvariantCulture);
        slider.OnValueUpdated += value => setting.Value = value;
    }

    private void VisibilityChanged(bool visible, VisibilityChangeSource source)
    {
        _detection.SetVisible(visible);

        if (visible)
            Update();
        else
            SleepSettings.Save();
    }

    private void Update()
    {
        _switch.HasSwitch = SleepTracker.CanBeOn;
        _switch.SwitchValue = SleepTracker.IsOn;
        _switch.Text = SleepTracker.CanBeOn ? SleepMenu.Description : "Only available in VR";

        var settings = AvatarParameters.GetSettings();

        foreach (var (pose, row) in _poseRows)
        {
            row.Selected = SleepTracker.IsOn && SleepTracker.Detector.Current == pose;
            row.Text = Describe(pose, settings);
        }
    }

    private static string Describe(SleepPose pose, List<AvatarSetting> settings)
    {
        if (AvatarPoseStorage.Current.GetEntries(pose).Count == 0)
            return "Not set up";

        return settings.AsValueEnumerable()
            .Select(setting => (setting, entry: AvatarPoseStorage.Current.GetEntry(pose, setting.Id)))
            .Where(found => found.entry != null)
            .Select(found => $"{found.setting.Name}: {found.setting.Describe(found.entry)}")
            .JoinToString(" · ");
    }
}
