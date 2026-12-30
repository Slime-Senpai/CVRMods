using System;
using System.IO;
using ABI_RC.Core.Savior;
using ABI_RC.Systems.GameEventSystem;
using ABI.CCK.Components;
using MelonLoader.Utils;
using Moe.Sli.SleepPoses.Core;
using Newtonsoft.Json;

namespace Moe.Sli.SleepPoses.Game;

/// <summary>
/// Keeps the poses of every avatar in its own file
/// </summary>
public static class AvatarPoseStorage
{
    private static readonly string Folder = Path.Combine(MelonEnvironment.UserDataDirectory, Main.ModName);

    private static string _avatarId;
    private static bool _hasChanges;

    public static event Action AvatarChanged;

    public static AvatarPoses Current { get; private set; } = new();

    public static void Start()
    {
        Directory.CreateDirectory(Folder);
        CVRGameEventSystem.Avatar.OnLocalAvatarLoad.AddListener(AvatarLoaded);
    }

    public static void MarkChanged() => _hasChanges = true;

    public static void SaveChanges()
    {
        if (!_hasChanges)
            return;

        _hasChanges = false;
        var path = GetPath(_avatarId);

        if (Current.IsEmpty)
            File.Delete(path);
        else
            File.WriteAllText(path, JsonConvert.SerializeObject(Current, Formatting.Indented));
    }

    private static void AvatarLoaded(CVRAvatar avatar)
    {
        SaveChanges();
        _avatarId = MetaPort.Instance.currentAvatarGuid;
        Current = Load(GetPath(_avatarId));
        AvatarChanged?.Invoke();
    }

    private static AvatarPoses Load(string path)
    {
        if (!File.Exists(path))
            return new AvatarPoses();

        try
        {
            return JsonConvert.DeserializeObject<AvatarPoses>(File.ReadAllText(path)) ?? new AvatarPoses();
        }
        catch (JsonException exception)
        {
            Main.Logger.Error($"Deleting {path}, it is broken", exception);
            File.Delete(path);

            return new AvatarPoses();
        }
    }

    private static string GetPath(string avatarId) => Path.Combine(Folder, $"{avatarId}.json");
}
