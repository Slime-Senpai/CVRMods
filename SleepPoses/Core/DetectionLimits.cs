namespace Moe.Sli.SleepPoses.Core;

/// <param name="lean">How far the head has to lean to count as laying, in degrees</param>
/// <param name="roll">How far to roll from the back to count as laying on a side, in degrees</param>
/// <param name="holdTime">How many seconds a new pose has to be held</param>
public readonly struct DetectionLimits(float lean, float roll, float holdTime)
{
    public float Lean { get; } = lean;
    public float Roll { get; } = roll;
    public float HoldTime { get; } = holdTime;
}
