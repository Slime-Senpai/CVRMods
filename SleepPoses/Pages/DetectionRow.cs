using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Components;
using MelonLoader;
using Moe.Sli.SleepPoses.Core;
using Moe.Sli.SleepPoses.Game;
using UnityEngine;

namespace Moe.Sli.SleepPoses.Pages;

/// <summary>
/// Shows how the head is tilted right now
/// </summary>
public sealed class DetectionRow
{
    private const float UpdateInterval = 0.1f;

    private readonly ActionRow _row;
    private float _nextUpdate;

    public DetectionRow(Category category)
    {
        _row = category.Add(new ActionRow { Title = "Right Now", Pressable = false, Hidden = true });
    }

    public void SetVisible(bool visible)
    {
        if (visible)
            MelonEvents.OnUpdate.Subscribe(Update);
        else
            MelonEvents.OnUpdate.Unsubscribe(Update);
    }

    private void Update()
    {
        _row.Hidden = !SleepTracker.IsOn;

        if (!SleepTracker.IsOn || Time.unscaledTime < _nextUpdate)
            return;

        _nextUpdate = Time.unscaledTime + UpdateInterval;

        var detector = SleepTracker.Detector;
        _row.Text = Describe(detector);
        _row.TrailingText = detector.Next == detector.Current ? "" : $"{PoseLabels.GetName(detector.Next)} in {detector.TimeLeft:0.0} s";
    }

    private static string Describe(PoseDetector detector)
    {
        var tilt = detector.Tilt;

        // Rolling means nothing while the head is upright so we don't show it
        if (detector.Next == SleepPose.Upright)
            return $"Lean {tilt.Lean:0}°";

        return $"Lean {tilt.Lean:0}°, roll {Mathf.Abs(tilt.Roll):0}° to the {(tilt.Roll < 0f ? "left" : "right")}";
    }
}
