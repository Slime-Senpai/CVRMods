using System.Collections.Generic;
using ABI_RC.Core.Player;
using UnityEngine;
using ZLinq;

namespace Moe.Sli.SleepPoses.Game;

/// <summary>
/// Handles the Advanced Avatar Settings of the current Avatar
/// </summary>
public static class AvatarParameters
{
    public static List<AvatarSetting> GetSettings() => PlayerSetup.Instance.getCurrentAvatarSettings()
        .AsValueEnumerable()
        .Select(AvatarSetting.Create)
        .Where(setting => setting != null && setting.Values.AsValueEnumerable().All(value => CanChange(value.Parameter)))
        .ToList();

    public static float Get(string parameter) => PlayerSetup.Instance.GetAnimatorParam(parameter);

    /// <summary>
    /// Changes a parameter if the avatar has it and it isn't at that value yet
    /// </summary>
    public static void Set(string parameter, float value)
    {
        if (CanChange(parameter) && !Mathf.Approximately(Get(parameter), value))
            PlayerSetup.Instance.ChangeAnimatorParam(parameter, value);
    }

    private static bool CanChange(string parameter) =>
        PlayerSetup.Instance.AnimatorManager.Parameters.TryGetValue(parameter, out var found) && !found.IsReadOnly;
}
