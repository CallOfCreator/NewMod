using System.Globalization;
using MiraAPI.Hud;
using NewMod.Patches;
using NewMod.Utilities;
using UnityEngine;

namespace NewMod.Debugging.Tabs;

public class MatchTab : IDebugTab
{
    public string Name => "MATCH";
    public bool ShouldShow => ShipStatus.Instance != null && PlayerControl.LocalPlayer;

    public void BuildGUI()
    {
        var zoom = DebugWindow.Instance.Zoom;
        var meeting = MeetingHud.Instance;

        GUILayout.Label("CAMERA");

        GUILayout.BeginHorizontal();

        var nextZoom = GUILayout.HorizontalSlider(zoom, DebugWindow.ZoomMin, DebugWindow.ZoomMax);
        GUILayout.Label(nextZoom.ToString("0.0", CultureInfo.CurrentCulture));

        GUILayout.EndHorizontal();

        if (nextZoom != zoom) DebugWindow.Instance.ApplyZoom(nextZoom);

        if (GUILayout.Button("Reset zoom")) DebugWindow.Instance.ApplyZoom(DebugWindow.ZoomDefault);

        GUILayout.Label("INFLUENCER ICONS");
        GUILayout.Label($"{InfluencerIconsPatch.RoleIconIndices.Count} NewMod icons loaded");
        GUILayout.Label("Preview in the Influencer image menu.");
        var forceIcons = GUILayout.Toggle(InfluencerIconsPatch.ForceNewModIcons, "Force NewMod icons");
        if (forceIcons != InfluencerIconsPatch.ForceNewModIcons)
            InfluencerIconsPatch.SetForcedPreview(forceIcons);
        if (GUILayout.Button("Refresh icons")) InfluencerIconsPatch.RefreshIcons();

        GUILayout.Label("LOCAL ABILITIES");

        if (GUILayout.Button("Reset Kill Cooldown")) PlayerControl.LocalPlayer.SetKillTimer(0f);
        if (GUILayout.Button("Reset Button Cooldowns")) ResetButtonCooldowns();
        if (GUILayout.Button("Set Button Uses to 3")) SetButtonUses(3);

        if (meeting)
        {
            if (GUILayout.Button("Cast Random Vote")) CastRandomVote(meeting);
            if (GUILayout.Button("Close Meeting")) meeting.Close();
        }
        else
        {
            GUILayout.Label("No active meeting");
        }

        if (GUILayout.Button($"Force all seasons: {(NewMod.ForceEnableAllSeasons.Value ? "ON" : "OFF")}"))
            NewMod.ForceEnableAllSeasons.Value = !NewMod.ForceEnableAllSeasons.Value;
    }

    public static void ResetButtonCooldowns()
    {
        foreach (var button in CustomButtonManager.Buttons)
            button.ResetCooldownAndOrEffect();
    }

    public static void SetButtonUses(int uses)
    {
        foreach (var button in CustomButtonManager.Buttons)
            button.SetUses(uses);
    }

    public static void CastRandomVote(MeetingHud meeting)
    {
        var target = Utils.GetRandomPlayer(player => !player.Data.IsDead && !player.Data.Disconnected);
        if (target)
            meeting.CmdCastVote(PlayerControl.LocalPlayer.PlayerId, target.PlayerId);
    }
}
