using System.Collections.Generic;
using Newtonsoft.Json;
using ZLinq;

namespace Moe.Sli.SleepPoses.Core;

public sealed class AvatarPoses
{
    public Dictionary<SleepPose, List<PoseEntry>> Poses { get; set; } = new();

    [JsonIgnore]
    public bool IsEmpty => Poses.Values.AsValueEnumerable().All(entries => entries.Count == 0);

    public IReadOnlyList<PoseEntry> GetEntries(SleepPose pose) => Poses.TryGetValue(pose, out var entries) ? entries : [];

    public PoseEntry GetEntry(SleepPose pose, string setting) => GetEntries(pose).AsValueEnumerable().FirstOrDefault(entry => entry.Setting == setting);

    public List<SleepPose> GetPosesWith(string setting) => Poses.Keys.AsValueEnumerable().Where(pose => GetEntry(pose, setting) != null).ToList();

    public void Add(SleepPose pose, PoseEntry entry)
    {
        if (!Poses.TryGetValue(pose, out var entries))
            Poses[pose] = entries = [];

        entries.Add(entry);
    }

    public void Remove(SleepPose pose, PoseEntry entry)
    {
        if (Poses.TryGetValue(pose, out var entries))
            entries.Remove(entry);
    }

    public void Clear(SleepPose pose) => Poses.Remove(pose);
}
