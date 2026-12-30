using System.Collections.Generic;
using System.Reflection;
using ABI_RC.Core.Savior;
using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.Home;
using ABI_RC.Systems.UI.UILib.UIObjects;
using dotmore.Collections.Generic;
using Moe.Sli.Shared;

namespace Moe.Sli.ChatBoxHistory;

public static class ChatBoxHistoryPage
{
    private const string PageName = "ChatBox History";
    private const int MaxMessages = 100;

    private static readonly List<ChatMessage> Messages = [];
    private static Category _messagesCategory;
    private static string _modIcon, _newestFirstIcon, _oldestFirstIcon;

    public static void InitUi()
    {
        _modIcon = PrepareIcon("ChatBoxHistory.svg");
        _newestFirstIcon = PrepareIcon("SortNewestFirst.svg");
        _oldestFirstIcon = PrepareIcon("SortOldestFirst.svg");
        QuickMenuAPI.AddFiles(Main.ModName, Assembly.GetExecutingAssembly(), "QuickMenu");
        QuickMenuAPI.WhenReady(BuildMenu);
    }

    private static string PrepareIcon(string fileName)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"Icons/{fileName}");

        return QuickMenuAPI.PrepareIcon(Main.ModName, fileName, stream);
    }

    private static void BuildMenu()
    {
        var page = new Page(Main.ModName, PageName);
        _ = new Tile(Main.ModName, PageName, SlimeCategory.AddSection("ChatBox"), PageName, _modIcon, "Opens the page for ChatBox History", page);

        page.MenuSubtitle = "Displays all ChatBox messages you have received this session";

        var settings = page.AddCategory("ChatBox History Settings");
        settings.AddButton("Clear History", "Trash.png", "Deletes every message on this page", ClearHistory);
        var order = settings.AddCycleButton(new OrderedDictionary<string, string>
        {
            { "Newest First", _newestFirstIcon },
            { "Oldest First", _oldestFirstIcon }
        }, "Order of the messages on the page", Main.SettingNewestFirst.Value ? 0 : 1);
        order.OnChange += OrderChanged;

        _messagesCategory = page.AddCategory("Messages", true, false);
        foreach (var message in Messages)
            _messagesCategory.Add(message);

        SortMessages();

        SetTwelveHour(MetaPort.Instance.settings.GetSettingsString("GeneralClockFormat") != "24");
        MetaPort.Instance.settings.settingStringChanged.AddListener(SettingStringChanged);
    }

    private static void SettingStringChanged(string name, string value)
    {
        if (name != "GeneralClockFormat")
            return;

        SetTwelveHour(value != "24");
    }

    private static void SetTwelveHour(bool twelveHour)
    {
        ChatMessage.TwelveHour = twelveHour;

        foreach (var message in Messages)
            message.RedrawTime();
    }

    public static void AddMessage(ChatMessage message)
    {
        Messages.Add(message);

        if (_messagesCategory != null)
        {
            _messagesCategory.Add(message);

            if (Main.SettingNewestFirst.Value)
                message.ChildIndex = 0;
        }

        if (Messages.Count > MaxMessages)
        {
            // Messages is stored oldest to newest, even when the newestFirst is true, so we always delete index 0
            Messages[0].Delete();
            Messages.RemoveAt(0);
        }
    }

    private static void ClearHistory()
    {
        foreach (var message in Messages)
            message.Delete();

        Messages.Clear();
    }

    private static void OrderChanged(int option)
    {
        Main.SettingNewestFirst.Value = option == 0;
        SortMessages();
    }

    private static void SortMessages()
    {
        for (var i = 0; i < Messages.Count; i++)
            Messages[i].ChildIndex = Main.SettingNewestFirst.Value ? Messages.Count - 1 - i : i;
    }

}
