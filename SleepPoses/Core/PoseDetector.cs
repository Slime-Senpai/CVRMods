using UnityEngine;

namespace Moe.Sli.SleepPoses.Core;

public sealed class PoseDetector
{
    private const float Hysteresis = 0.6f;

    // Someone who lies down straight onto a side has no pose to leave, so this is halfway between the two limits
    private const float UprightPart = (1f + Hysteresis) / 2f;

    // From here on the face points at the floor
    private const float FaceDownRoll = 120f;

    private const float MaxStep = 0.1f;

    public SleepPose Current { get; private set; }

    /// <summary>
    /// The pose that replaces <see cref="Current"/> once it was held long enough, the same as Current when nothing is changing
    /// </summary>
    public SleepPose Next { get; private set; }

    /// <summary>
    /// Seconds until <see cref="Next"/> becomes the current pose
    /// </summary>
    public float TimeLeft { get; private set; }

    public HeadTilt Tilt { get; private set; } = new(Vector3.up);

    public void Reset() => Current = Next = SleepPose.Upright;

    /// <returns>True if Current changed</returns>
    public bool Update(Vector3 ceiling, float deltaTime, DetectionLimits limits)
    {
        Tilt = new HeadTilt(ceiling);

        var pose = GetPose(limits);

        if (pose != Next)
        {
            Next = pose;
            TimeLeft = limits.HoldTime;
        }

        if (Next == Current)
            return false;

        // Hitching should not count as holding a pose, so we cap this
        TimeLeft -= Mathf.Min(deltaTime, MaxStep);

        if (TimeLeft > 0f)
            return false;

        Current = Next;

        return true;
    }

    private SleepPose GetPose(DetectionLimits limits)
    {
        var minLean = Current == SleepPose.Upright ? limits.Lean : limits.Lean * Hysteresis;

        if (Tilt.Lean < minLean)
            return SleepPose.Upright;

        var roll = Mathf.Abs(Tilt.Roll);

        if (roll > FaceDownRoll)
            return Current;

        if (roll < GetMinSideRoll(limits))
            return SleepPose.Back;

        return Tilt.Roll < 0f ? SleepPose.LeftSide : SleepPose.RightSide;
    }

    private float GetMinSideRoll(DetectionLimits limits) => Current switch
    {
        SleepPose.Back => limits.Roll,
        SleepPose.Upright => limits.Roll * UprightPart,
        _ => limits.Roll * Hysteresis
    };
}
