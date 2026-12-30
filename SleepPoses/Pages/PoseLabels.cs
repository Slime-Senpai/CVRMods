using System;
using Moe.Sli.SleepPoses.Core;

namespace Moe.Sli.SleepPoses.Pages;

public static class PoseLabels
{
    public static string GetName(SleepPose pose) => pose switch
    {
        SleepPose.LeftSide => "Left Side",
        SleepPose.RightSide => "Right Side",
        SleepPose.Back => "Back",
        SleepPose.Upright => "Upright",
        _ => throw new ArgumentOutOfRangeException(nameof(pose), pose, null)
    };

    public static string GetIcon(SleepPose pose) => pose switch
    {
        // I should maybe fix those icons... >:(
        SleepPose.LeftSide => "ArrowLeft.png",
        SleepPose.RightSide => "ArrowRight.png",
        SleepPose.Back => "coui://uiresources/GameUI/UILib/Images/ArrowUp.png",
        SleepPose.Upright => "coui://uiresources/Common/gfx/recalibrate.svg",
        _ => throw new ArgumentOutOfRangeException(nameof(pose), pose, null)
    };
}
