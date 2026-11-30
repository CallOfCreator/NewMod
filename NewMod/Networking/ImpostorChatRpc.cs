using System.Text.RegularExpressions;
using Hazel;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using NewMod.Options;
using NewMod.Patches;
using NewMod.Utilities;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using Reactor.Utilities;

namespace NewMod.Networking;

[RegisterCustomRpc((uint)CustomRPC.ImpostorChat)]
public class ImpostorChatRpc(NewMod plugin, uint id) : PlayerCustomRpc<NewMod, string>(plugin, id)
{
    public override RpcLocalHandling LocalHandling => RpcLocalHandling.None;

    public override void Write(MessageWriter writer, string data)
    {
        writer.Write(data);
    }

    public override string Read(MessageReader reader)
    {
        return reader.ReadString();
    }

    public override void Handle(PlayerControl source, string data)
    {
        if (!CanChat(source) || !IsEligible(PlayerControl.LocalPlayer) || string.IsNullOrWhiteSpace(data) || data.Length > 100)
            return;

        var text = Regex.Replace(data, "<.*?>", string.Empty).Trim();
        if (text.Length == 0)
            return;

        ImpostorChatAppearance.AddPrivateMessage(source, text);

        if (!source.AmOwner && !ImpostorChatPatch.ImpostorChatActive)
            Coroutines.Start(CoroutinesHelper.CoNotify(MiraLocaleManager.Get("NewMod.Chat.AllyMessage")));
    }

    public static bool CanChat(PlayerControl player)
    {
        return MeetingHud.Instance && OptionGroupSingleton<GeneralOption>.Instance.EnableImpostorChat && IsEligible(player);
    }

    public static bool IsEligible(PlayerControl player)
    {
        return player && player.Data && player.Data.Role && !player.notRealPlayer && !player.Data.IsDead && !player.Data.Disconnected && player.Data.Role.IsImpostor;
    }
}
