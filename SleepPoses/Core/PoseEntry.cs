using System.Collections.Generic;

namespace Moe.Sli.SleepPoses.Core;

/// <summary>
/// What a pose sets a single avatar setting to
/// </summary>
public sealed class PoseEntry
{
    public string Setting { get; set; } = "";

    /// <summary>
    /// Values by animator parameter
    /// </summary>
    public Dictionary<string, float> Values { get; set; } = new();
}
