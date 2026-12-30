using UnityEngine;

namespace Moe.Sli.SleepPoses.Core;

public readonly struct HeadTilt(Vector3 ceiling)
{
    public float Lean { get; } = Mathf.Acos(Mathf.Clamp(ceiling.y, -1f, 1f)) * Mathf.Rad2Deg;

    /// <summary>
    /// 0 is the ceiling, -90 is to the left, 90 is to the right and 180 is the floor
    /// </summary>
    public float Roll { get; } = Mathf.Atan2(-ceiling.x, ceiling.z) * Mathf.Rad2Deg;
}
