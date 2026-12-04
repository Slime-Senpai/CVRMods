using System;
using System.Reflection;
using ABI_RC.Core.Player;
using ABI_RC.Systems.ChatBox;
using ABI_RC.Systems.PlayerColors;
using MelonLoader;
using MelonLoader.Logging;
using UnityEngine;
using Main = Moe.Sli.ChatBoxHistory.Main;

[assembly: MelonGame("ChilloutVR", "ChilloutVR")]
[assembly: MelonInfo(typeof(Main), Main.ModName, "1.0.0", "Slimoe (Slime-Senpai)")]
[assembly: MelonAuthorColor(255, 20, 120, 256)]
[assembly: MelonColor(255, 126, 32, 220)]
[assembly: AssemblyVersion("1.0.0")]
[assembly: AssemblyFileVersion("1.0.0")]

namespace Moe.Sli.ChatBoxHistory;

public class Main : MelonMod
{
    public const string ModName = "ChatBoxHistory";

    private const float MinimumLuminance = 0.22f;
    private static readonly MelonLogger.Instance Logger = new("ChatBoxHistory", ColorARGB.FromArgb(255, 126, 32, 220));
    public static MelonPreferences_Entry<bool> SettingNewestFirst;


    public override void OnInitializeMelon()
    {
        MelonPreferences.CreateCategory(ModName, "ChatBox History");
        SettingNewestFirst = MelonPreferences.CreateEntry(ModName, nameof(SettingNewestFirst),
            true, "Show newest messages at the top of the history page");
        ChatBoxHistoryPage.InitUi();
        ChatBoxAPI.OnMessageReceived += HandleMessage;
    }

    private static void HandleMessage(ChatBoxAPI.ChatBoxMessage msg)
    {
        try
        {
            if (!msg.DisplayOnHistory)
                return;

            var playerFound = CVRPlayerManager.Instance.TryGetPlayerBase(msg.SenderGuid, out var player);
            var username = playerFound ? player.PlayerUsername : "Unknown";
            var distance = playerFound && !player.IsLocalPlayer
                ? Vector3.Distance(PlayerSetup.Instance.GetPlayerPosition(), player.GetPlayerWorldRootPosition())
                : -1f;

            var colour = GetBrightColor(PlayerColorsManager.GetPlayerColors(msg.SenderGuid).EmissionColor);
            ChatBoxHistoryPage.AddMessage(new ChatMessage(username, DateTime.Now, distance, msg.Message.Replace("\r", ""), colour));
        }
        catch (Exception e)
        {
            Logger.Error("Error handling ChatBox Message", e);
        }
    }

    /// <summary>
    /// Brightens the color until it's readable on a dark background.
    /// Doesn't do anything if the color is good enough as is
    /// </summary>
    private static Color GetBrightColor(Color colour)
    {
        var linear = colour.linear;
        var luminance = 0.2126f * linear.r + 0.7152f * linear.g + 0.0722f * linear.b;

        if (luminance >= MinimumLuminance)
            return colour;

        var amount = (MinimumLuminance - luminance) / (1f - luminance);

        return Color.Lerp(linear, Color.white, amount).gamma;
    }
}
