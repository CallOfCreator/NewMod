using HarmonyLib;
using MiraAPI.Translation;
using TMPro;
using UnityEngine;

namespace NewMod.Patches;

[HarmonyPatch]
public static class ImpostorChatAppearance
{
    public static ChatController StyledChat;
    public static TextMeshPro Header;
    public static Color OriginalBackground;
    public static bool RenderingPrivateMessage;

    public static void SetPrivateMode(bool active)
    {
        if (!HudManager.Instance || !HudManager.Instance.Chat)
            return;

        var chat = HudManager.Instance.Chat;
        if (StyledChat != chat)
        {
            if (!active)
                return;

            StyledChat = chat;
            OriginalBackground = chat.backgroundImage.color;
            Header = Object.Instantiate(chat.sendRateMessageText, chat.sendRateMessageText.transform.parent);
            Header.name = "ImpostorChannelHeader";
            Header.enableWordWrapping = false;
            Header.enableAutoSizing = true;
            Header.fontSizeMax = chat.sendRateMessageText.fontSize;
            Header.fontSizeMin = Header.fontSizeMax * 0.65f;
            Header.color = Palette.ImpostorRed;
        }

        chat.backgroundImage.color = active ? new Color32(67, 20, 31, 245) : OriginalBackground;
        Header.text = MiraLocaleManager.Get("NewMod.Chat.Header");
        Header.gameObject.SetActive(active && !chat.sendRateMessageText.isActiveAndEnabled);
    }

    [HarmonyPatch(typeof(ChatController), nameof(ChatController.Update))]
    [HarmonyPostfix]
    public static void UpdateHeaderVisibility(ChatController __instance)
    {
        if (StyledChat != __instance || !Header)
            return;

        var visible = ImpostorChatPatch.ImpostorChatActive && !__instance.sendRateMessageText.isActiveAndEnabled;
        if (Header.gameObject.activeSelf != visible)
            Header.gameObject.SetActive(visible);
    }

    public static void AddPrivateMessage(PlayerControl source, string text)
    {
        var previous = RenderingPrivateMessage;
        RenderingPrivateMessage = true;
        try
        {
            HudManager.Instance.Chat.AddChat(source, text);
        }
        finally
        {
            RenderingPrivateMessage = previous;
        }
    }

    [HarmonyPatch(typeof(ChatBubble), nameof(ChatBubble.SetText))]
    [HarmonyPrefix]
    public static void StylePrivateBubble(ChatBubble __instance)
    {
        if (!RenderingPrivateMessage)
            return;

        __instance.Background.color = new Color32(244, 203, 208, 255);
        __instance.TextArea.color = new Color32(48, 13, 19, 255);
        __instance.NameText.color = new Color32(129, 24, 43, 255);
    }
}
