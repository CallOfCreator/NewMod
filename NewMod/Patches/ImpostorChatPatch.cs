using System;
using System.Text.RegularExpressions;
using HarmonyLib;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Translation;
using NewMod.Networking;
using Reactor.Networking.Rpc;

namespace NewMod.Patches;

[HarmonyPatch]
public static class ImpostorChatPatch
{
    public static bool ImpostorChatActive;

    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcSendChat))]
    [HarmonyPrefix]
    public static bool SendChat(PlayerControl __instance, string chatText, ref bool __result)
    {
        var text = Regex.Replace(chatText, "<.*?>", string.Empty).Trim();
        var input = text.AsSpan();
        var separator = 0;
        while (separator < input.Length && !char.IsWhiteSpace(input[separator]))
            separator++;

        var command = input[..separator];
        var selectImpostors = command.Equals("/imp", StringComparison.OrdinalIgnoreCase);
        var selectPublic = command.Equals("/all", StringComparison.OrdinalIgnoreCase);
        if (!selectImpostors && !selectPublic && !ImpostorChatActive)
            return true;

        __result = false;
        if (!__instance.AmOwner)
            return false;

        var chat = HudManager.Instance.Chat;
        if (selectImpostors || selectPublic)
        {
            if (separator != input.Length)
            {
                chat.AddChatWarning(MiraLocaleManager.Get("NewMod.Chat.SwitchUsage"));
                return false;
            }

            if (selectImpostors && !ImpostorChatRpc.CanChat(__instance))
            {
                chat.AddChatWarning(MiraLocaleManager.Get("NewMod.Chat.Unavailable"));
                return false;
            }

            ImpostorChatActive = selectImpostors;
            ImpostorChatAppearance.SetPrivateMode(selectImpostors);
            chat.AddChatWarning(MiraLocaleManager.Get(selectImpostors ? "NewMod.Chat.ImpostorSelected" : "NewMod.Chat.PublicSelected"));
            return false;
        }

        if (!ImpostorChatRpc.CanChat(__instance))
        {
            chat.AddChatWarning(MiraLocaleManager.Get("NewMod.Chat.Unavailable"));
            return false;
        }

        if (text.Length is 0 or > 100)
            return false;

        var rpc = Rpc<ImpostorChatRpc>.Instance;
        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (!player.AmOwner && player.OwnerId >= 0 && ImpostorChatRpc.IsEligible(player))
                rpc.SendTo(__instance, player.OwnerId, text);
        }

        rpc.Handle(__instance, text);
        __result = true;
        return false;
    }

    [HarmonyPatch(typeof(ChatController), nameof(ChatController.SendQuickChat))]
    [HarmonyPrefix]
    public static bool SendQuickChat(ChatController __instance)
    {
        if (!ImpostorChatActive)
            return true;

        __instance.AddChatWarning(MiraLocaleManager.Get("NewMod.Chat.PrivateQuickChat"));
        return false;
    }

    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent evt)
    {
        ImpostorChatActive = false;
        ImpostorChatAppearance.SetPrivateMode(false);
    }

    [RegisterEvent]
    public static void OnMeetingEnd(EndMeetingEvent evt)
    {
        ImpostorChatActive = false;
        ImpostorChatAppearance.SetPrivateMode(false);
    }

    [RegisterEvent]
    public static void OnGameEnd(GameEndEvent evt)
    {
        ImpostorChatActive = false;
        ImpostorChatAppearance.SetPrivateMode(false);
    }
}
