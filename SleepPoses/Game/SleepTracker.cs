using System;
using ABI_RC.Core.Player;
using ABI_RC.Core.Savior;
using ABI_RC.Systems.GameEventSystem;
using MelonLoader;
using Moe.Sli.SleepPoses.Core;
using UnityEngine;
using ZLinq;

namespace Moe.Sli.SleepPoses.Game;

public static class SleepTracker
{
    public static event Action Changed;

    public static bool IsOn { get; private set; }
    public static bool CanBeOn => MetaPort.Instance.isUsingVr;
    public static PoseDetector Detector { get; } = new();

    public static void Start()
    {
        AvatarPoseStorage.AvatarChanged += AvatarChanged;
        CVRGameEventSystem.VRModeSwitch.OnPostSwitch.AddListener(VRModeSwitched);
    }

    public static void SetOn(bool on)
    {
        if (on == IsOn || (on && !CanBeOn))
            return;

        var wasLying = Detector.Current != SleepPose.Upright;
        IsOn = on;
        Detector.Reset();

        if (on)
            MelonEvents.OnUpdate.Subscribe(Update);
        else
            MelonEvents.OnUpdate.Unsubscribe(Update);

        if (wasLying)
            ApplyPose();

        Changed?.Invoke();
    }

    private static void Update()
    {
        // The play space is always level with the real floor, no matter how the player or their view is rotated in the world
        var playSpace = PlayerSetup.Instance.vrCameraRig.transform;
        var headset = PlayerSetup.Instance.vrCam.transform;
        var ceiling = headset.InverseTransformDirection(playSpace.up);

        if (!Detector.Update(ceiling, Time.unscaledDeltaTime, SleepSettings.Limits))
            return;

        ApplyPose();
        Changed?.Invoke();
    }

    private static void ApplyPose()
    {
        foreach (var (parameter, value) in AvatarPoseStorage.Current.GetEntries(Detector.Current).AsValueEnumerable().SelectMany(entry => entry.Values))
            AvatarParameters.Set(parameter, value);
    }

    private static void AvatarChanged()
    {
        if (IsOn && Detector.Current != SleepPose.Upright)
            ApplyPose();
    }

    private static void VRModeSwitched(bool usingVr)
    {
        if (!usingVr)
            SetOn(false);

        Changed?.Invoke();
    }
}
