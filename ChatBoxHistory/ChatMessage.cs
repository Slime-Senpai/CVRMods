using System;
using System.Globalization;
using ABI_RC.Systems.UI.UILib.Runtime;
using ABI_RC.Systems.UI.UILib.UIObjects;
using UnityEngine;

namespace Moe.Sli.ChatBoxHistory;

public sealed class ChatMessage(string name, DateTime time, float distance, string text, Color colour) : UIElement(Component)
{
    private static readonly UIComponent Component = new(Main.ModName, "chat-message", "chat-message/chat-message.js", "chat-message/chat-message.css");

    public static bool TwelveHour { get; set; }

    public void RedrawTime() => Redraw();

    protected override void WriteState(UIState state) => state
        .Add("name", name)
        .Add("time", time.ToString(TwelveHour ? "h:mm:ss tt" : "HH:mm:ss", CultureInfo.InvariantCulture))
        .Add("distance", distance)
        .Add("text", text)
        .Add("colour", colour);
}
