using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AmongUs.GameOptions;
using MiraAPI.GameOptions;
using MiraAPI.Networking;
using MiraAPI.Roles;
using NewMod.Components;
using NewMod.Components.ScreenEffects;
using NewMod.Components.ScreenEffects.Effects;
using NewMod.Debugging;
using NewMod.Debugging.Tabs;
using NewMod.GeneralEvents;
using NewMod.Options.Roles;
using NewMod.Patches;
using NewMod.Roles.NeutralRoles;
using NewMod.Utilities;
using ReactUI.Core;
using ReactUI.Hooks;
using UnityEngine;
using static ReactUI.UI;

namespace NewMod.UI;

public static class NewModDebugPanel
{
    private static readonly Func<VNode> Root = Component(Render);

    private static int _componentId;
    private static int _screenWidth;
    private static int _screenHeight;
    private static float _nextRefresh;
    private static Page _page;
    private static byte _selectedPlayerId = byte.MaxValue;
    private static string _selectedRole = "Terminator";

    public static bool IsOpen { get; private set; }
    internal static bool CameraControlsOpen => IsOpen && _page == Page.Match;

    public static void Mount()
    {
        ReactUI.UI.Render(Root);
    }

    public static void SetOpen(bool open)
    {
        IsOpen = open;

        if (_componentId != 0)
            Scheduler.ScheduleRender(_componentId);
    }

    public static void OnUpdate()
    {
        if (_screenWidth != Screen.width || _screenHeight != Screen.height)
        {
            _screenWidth = Screen.width;
            _screenHeight = Screen.height;
            NewModDebugStyles.Register();

            if (_componentId != 0)
                Scheduler.ScheduleRender(_componentId);
        }

        if (!IsOpen || _componentId == 0 || Time.unscaledTime < _nextRefresh)
            return;

        _nextRefresh = Time.unscaledTime + 0.25f;
        Scheduler.ScheduleRender(_componentId);
    }

    private static VNode Render()
    {
        _componentId = HooksRuntime.Current.ComponentId;

        if (!IsOpen)
            return Div();

        return Div(
            ClassName("nm-debug-panel"),
            Header(),
            Div(ClassName("nm-debug-row"), Button("Capture current intro", RoleIntroCapture.CaptureCurrent, ClassName("nm-debug-tab")), Button("Capture all intros", RoleIntroCapture.CaptureAll, ClassName("nm-debug-tab"))),
            Text(RoleIntroCapture.Status, ClassName("nm-debug-muted")),
            Navigation(),
            ScrollView(ClassName("nm-debug-scroll"), PageContent()));
    }

    private static VNode Header()
    {
        return Div(
            ClassName("nm-debug-header"),
            Div(ClassName("nm-debug-brand"),
                Text("NEWMOD", ClassName("nm-debug-title")),
                Text("/ DEBUG", ClassName("nm-debug-title-muted"))),
            Button("×", () => SetOpen(false), ClassName("nm-debug-close")));
    }

    private static VNode Navigation()
    {
        return Div(ClassName("nm-debug-tabs"), Tab("PLAYER", Page.Player), Tab("MATCH", Page.Match), Tab("ENERGY", Page.EnergyThief), Tab("EVENTS", Page.Events), Tab("EFFECTS", Page.Effects), Tab("PATH", Page.Pathfinding));
    }

    private static VNode Tab(string label, Page page)
    {
        var style = _page == page ? "nm-debug-tab nm-debug-tab-active" : "nm-debug-tab";

        return Button(
            label,
            () =>
        {
            _page = page;
            Scheduler.ScheduleRender(_componentId);
        },
            ClassName(style));
    }

    private static VNode PageContent()
    {
        return _page switch
        {
            Page.Player => PlayerPage(),
            Page.Match => MatchPage(),
            Page.EnergyThief => EnergyThiefPage(),
            Page.Events => EventsPage(),
            Page.Effects => EffectsPage(),
            Page.Pathfinding => PathfindingPage(),
            _ => Div(),
        };
    }

    private static VNode PlayerPage()
    {
        var players = new List<PlayerControl>();

        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player.Data?.Role != null && !player.Data.Disconnected)
                players.Add(player);
        }

        if (players.Count == 0)
            return Section("TARGET", Text("No initialized players.", ClassName("nm-debug-muted")));

        var selectedPlayerIndex = players.FindIndex(player => player.PlayerId == _selectedPlayerId);
        if (selectedPlayerIndex < 0)
        {
            selectedPlayerIndex = 0;
            _selectedPlayerId = players[0].PlayerId;
        }
        var selectedPlayer = players[selectedPlayerIndex];
        var roles = CustomRoleManager.CustomMiraRoles.Where(role => role.GetType().Assembly == typeof(NewMod).Assembly).OrderBy(role => role.RoleName).ToArray();

        VNode roleSection;

        if (roles.Length == 0)
        {
            roleSection = Section("ASSIGN ROLE", Text("No registered NewMod roles.", ClassName("nm-debug-muted")));
        }
        else
        {
            var selectedRoleIndex = Array.FindIndex(roles, role => role.RoleName == _selectedRole);
            if (selectedRoleIndex < 0)
            {
                selectedRoleIndex = 0;
                _selectedRole = roles[0].RoleName;
            }

            roleSection = Section(
                "ASSIGN ROLE",
                Selector(
                _selectedRole,
                () =>
            {
                selectedRoleIndex = (selectedRoleIndex - 1 + roles.Length) % roles.Length;
                _selectedRole = roles[selectedRoleIndex].RoleName;
                Scheduler.ScheduleRender(_componentId);
            },
                () =>
            {
                selectedRoleIndex = (selectedRoleIndex + 1) % roles.Length;
                _selectedRole = roles[selectedRoleIndex].RoleName;
                Scheduler.ScheduleRender(_componentId);
            }),
                MutatingActions(("Assign role", () =>
            {
                var role = (RoleBehaviour)roles.First(candidate => candidate.RoleName == _selectedRole);
                selectedPlayer.RpcSetRole(role.Role);
            }, false)));
        }

        return Div(
            ClassName("nm-debug-stack"),
            Section("TARGET", Selector(
            $"{selectedPlayer.Data.PlayerName}  #{selectedPlayer.PlayerId}",
            () =>
        {
            selectedPlayerIndex = (selectedPlayerIndex - 1 + players.Count) % players.Count;
            _selectedPlayerId = players[selectedPlayerIndex].PlayerId;
            Scheduler.ScheduleRender(_componentId);
        },
            () =>
        {
            selectedPlayerIndex = (selectedPlayerIndex + 1) % players.Count;
            _selectedPlayerId = players[selectedPlayerIndex].PlayerId;
            Scheduler.ScheduleRender(_componentId);
        })),
            Section("POSITION", MutatingActions(("Go to target", () => PlayerControl.LocalPlayer.NetTransform.RpcSnapTo(selectedPlayer.GetTruePosition()), false),
                ("Bring target here", () => selectedPlayer.NetTransform.RpcSnapTo(PlayerControl.LocalPlayer.GetTruePosition()), false))),
            Section("STATE", MutatingActions(("Kill", () => selectedPlayer.RpcAdvancedCustomMurder(selectedPlayer, MeetingCheck.OutsideMeeting, true, true, resetKillTimer: false, teleportMurderer: false, showKillAnim: false, playKillSound: false), true),
                ("Revive", () => Utils.HandleRevive(PlayerControl.LocalPlayer, selectedPlayer.PlayerId, RoleTypes.Crewmate, selectedPlayer.GetTruePosition().x, selectedPlayer.GetTruePosition().y), false))),
            roleSection);
    }

    private static VNode MatchPage()
    {
        var zoom = DebugWindow.Instance.Zoom;
        var meeting = MeetingHud.Instance;
        var meetingSection = meeting ? Section("MEETING", MutatingActions(("Cast random vote", () => MatchTab.CastRandomVote(meeting), false),
                ("Close meeting", meeting.Close, true))) : Section("MEETING", Text("No active meeting.", ClassName("nm-debug-muted")));

        return Div(
            ClassName("nm-debug-stack"),
            Section("CAMERA · MOUSE WHEEL", Div(ClassName("nm-debug-row"), Slider(zoom, DebugWindow.Instance.ApplyZoom, DebugWindow.ZoomMin, DebugWindow.ZoomMax, ClassName("nm-debug-slider"), 0.1f, 14f, 24f, 5f, 5f),
                Text(zoom.ToString("0.0", CultureInfo.CurrentCulture), ClassName("nm-debug-value"))),
                MutatingActions(("Reset zoom", () => DebugWindow.Instance.ApplyZoom(3f), false))),
            Section("LOCAL ABILITIES", MutatingActions(("Reset kill cooldown", () => PlayerControl.LocalPlayer.SetKillTimer(0f), false),
                ("Reset button cooldowns", MatchTab.ResetButtonCooldowns, false),
                ("Set button uses to 3", () => MatchTab.SetButtonUses(3), false))),
            Section("INFLUENCER ICONS", Text($"{InfluencerIconsPatch.RoleIconIndices.Count} NewMod icons loaded", ClassName("nm-debug-value")),
                Text("Preview in the Influencer image menu.", ClassName("nm-debug-muted")),
                Text("Force NewMod icons", ClassName("nm-debug-label")),
                Toggle(InfluencerIconsPatch.ForceNewModIcons, InfluencerIconsPatch.SetForcedPreview, ClassName("nm-debug-toggle")),
                MutatingActions(("Refresh icons", InfluencerIconsPatch.RefreshIcons, false))),
            meetingSection,
            Section("SEASONS", Toggle(NewMod.ForceEnableAllSeasons.Value, value => NewMod.ForceEnableAllSeasons.Value = value, ClassName("nm-debug-toggle")),
                Text($"Force all seasons: {(NewMod.ForceEnableAllSeasons.Value ? "ON" : "OFF")}", ClassName("nm-debug-value"))));
    }

    private static VNode EventsPage()
    {
        return Div(ClassName("nm-debug-stack"),
            Section("CYCLE", MutatingActions(("Start", GeneralEventManager.StartCycle, false),
                ("Stop", GeneralEventManager.StopCycle, false),
                ("End current event", GeneralEventManager.ForceEnd, true))),
            Section("FORCE EVENT", MutatingActions(GeneralEventManager.RegisteredEvents.Select(generalEvent => (generalEvent.Title, (Action)(() => GeneralEventManager.ForceEvent(generalEvent.GetType())), false)).ToArray())));
    }

    private static VNode EnergyThiefPage()
    {
        if (!AmongUsClient.Instance.AmHost)
            return Section("ENERGY THIEF", Text("Host only.", ClassName("nm-debug-muted")));

        var thief = Utils.PlayerById(_selectedPlayerId);

        if (!thief || thief.Data.Role is not EnergyThief)
            return Section("ENERGY THIEF", Text("Select a player with the Energy Thief role.", ClassName("nm-debug-muted")));

        EnergyThief.Energy.TryGetValue(thief.PlayerId, out var energy);
        EnergyThief.Categories.TryGetValue(thief.PlayerId, out var categories);
        categories ??= [];

        var options = OptionGroupSingleton<EnergyThiefOptions>.Instance;
        var categoryText = categories.Count == 0 ? "None" : string.Join(" · ", categories);
        var nodeState = "Not located";
        if (EnergyThief.NodeOwnerId == thief.PlayerId)
            nodeState = EnergyThief.BreachActive ? $"Breaching · {Mathf.Max(0f, EnergyThief.BreachEndsAt - Time.time):0.0}s" : "Located";

        return Div(ClassName("nm-debug-stack"),
            Section("STATUS", Text($"{thief.Data.PlayerName}  #{thief.PlayerId}", ClassName("nm-debug-value")),
                Text($"Energy  {energy}/{(int)options.EnergyRequired}", ClassName("nm-debug-label")),
                Text($"Resonance  {categories.Count}/{(int)options.CategoriesRequired}", ClassName("nm-debug-label")),
                Text(categoryText, ClassName("nm-debug-muted")),
                Text($"Node  {nodeState}", ClassName("nm-debug-label"))),
            Section("CAPTURE", MutatingActions(("Capture aggression", () => EnergyTab.CaptureEnergy(thief, EnergyCategory.Aggression, false), false),
                ("Capture control", () => EnergyTab.CaptureEnergy(thief, EnergyCategory.Control, false), false),
                ("Capture intelligence", () => EnergyTab.CaptureEnergy(thief, EnergyCategory.Intelligence, false), false),
                ("Capture mobility", () => EnergyTab.CaptureEnergy(thief, EnergyCategory.Mobility, false), false),
                ("Capture protection", () => EnergyTab.CaptureEnergy(thief, EnergyCategory.Protection, false), false),
                ("Add raw energy", () => EnergyTab.CaptureEnergy(thief, EnergyCategory.Aggression, true), false),
                ("Complete requirements", () => EnergyTab.CompleteEnergyThiefRequirements(thief), false),
                ("Cancel siphon", () => EnergyThief.RpcConfirmCancelSiphon(PlayerControl.LocalPlayer, thief.PlayerId), false))),
            Section("POWER NODE", MutatingActions(
            ("Go to node", () =>
        {
            if (EnergyThief.NodeOwnerId == thief.PlayerId)
                thief.NetTransform.RpcSnapTo(EnergyThief.GetNodePosition() + Vector3.down * 0.5f);
        }, false),
            ("Start breach", () => EnergyThief.RpcRequestBreach(thief), false),
            ("Interrupt breach", () =>
        {
            if (EnergyThief.BreachActive && EnergyThief.NodeOwnerId == thief.PlayerId)
                EnergyThief.RpcResolveBreach(PlayerControl.LocalPlayer, thief.PlayerId, false);
        }, false),
            ("Complete breach", () =>
        {
            if (EnergyThief.BreachActive && EnergyThief.NodeOwnerId == thief.PlayerId)
                EnergyThief.RpcResolveBreach(PlayerControl.LocalPlayer, thief.PlayerId, true);
        }, true))));
    }

    public static VNode PathfindingPage()
    {
        if (!ShipStatus.Instance || !PlayerControl.LocalPlayer)
            return Section("PATHFINDING", Text("Start a match or Freeplay to test routes."));

        var preview = PathfindingPreview.Current;
        return Div(ClassName("nm-debug-stack"),
            Section("PATHFINDING", Text(preview ? preview.StartText : "Start: not set"),
                Text(preview ? preview.GoalText : "Goal: not set"),
                MutatingActions(("Mark start here", PathfindingPreview.MarkStart, false),
                ("Mark goal here", PathfindingPreview.MarkGoal, false),
                ("Find path", PathfindingPreview.FindPath, false),
                ("Send NPC", PathfindingPreview.SendNpc, false),
                ("Tour map and return", PathfindingPreview.TourMap, false),
                ("Stop NPC", PathfindingPreview.StopNpc, false),
                ("Inspect ladders / ziplines", PathfindingPreview.InspectTraversals, false),
                ("Copy traversal report", PathfindingPreview.CopyTraversalReport, false),
                ("Test nearest ladder", PathfindingPreview.TestNearestLadder, false),
                ("Test nearest zipline", PathfindingPreview.TestNearestZipline, false),
                ("Clear preview", PathfindingPreview.Clear, false)),
                Text(preview ? preview.StatusText : "Mark start and goal positions."),
                Text(preview ? preview.traversalReport : string.Empty),
                Text("Green: start | Pink: goal | Cyan: route")));
    }

    private static VNode EffectsPage()
    {
        var camera = Camera.main;
        var sections = new List<VNode>
        {
            Section("EFFECTS", MutatingActions(("Energy breach", EffectsTab.PlayEnergyThiefBreak, false),
                ("Glitch", EffectsTab.AddEffect<GlitchEffect>, false),
                ("Earthquake", EffectsTab.AddEffect<EarthquakeEffect>, false),
                ("Pulse hue", EffectsTab.AddEffect<SlowPulseHueEffect>, false),
                ("Distortion wave", EffectsTab.AddEffect<DistorationWaveEffect>, false),
                ("Shadow flux", EffectsTab.AddEffect<ShadowFluxEffect>, false),
                ("Negative reality", EffectsTab.AddEffect<NegativeRealityEffect>, false),
                ("Glitch V2", EffectsTab.AddEffect<ScrDesyncEffect>, false),
                ("Remove all", EffectsTab.RemoveEffects, true)))
        };
        sections.Add(Section("ABSOLUTE ZERO (LOCAL)", EffectSlider("Hold (seconds)", EffectsTab.FrozenDuration, value => EffectsTab.FrozenDuration = value, 1f, 20f),
                MutatingActions(("Freeze whole map", EffectsTab.PlayFrozenDominion, false),
                ("Melt", AbsoluteZero.MeltAll, false)),
                Text(EffectsTab.FrozenStatus)));
        var system = camera.GetComponent<ScreenEffectSystem>();
        if (system)
        {
            foreach (var effect in system.Effects)
            {
                if (!effect.Active || !effect._mat) continue;
                var controls = new List<VNode>();
                foreach (var property in effect.Properties)
                {
                    if (!property.Editable || property.Type != UnityEngine.Rendering.ShaderPropertyType.Range) continue;
                    controls.Add(EffectSlider(
                        property.Label,
                        effect._mat.GetFloat(property.Id),
                        value => effect._mat.SetFloat(property.Id, value),
                        property.Range.x,
                        property.Range.y));
                }
                if (controls.Count > 0) sections.Add(Section(effect.GetType().Name, controls.ToArray()));
            }
        }
        return Div(ClassName("nm-debug-stack"), sections);
    }

    private static VNode Section(string title, params VNode[] content)
    {
        var children = new List<VNode> { Text(title, ClassName("nm-debug-section-title")) };
        children.AddRange(content);
        return Div(ClassName("nm-debug-section"), children);
    }

    private static VNode Selector(string value, Action previous, Action next)
    {
        return Div(
            ClassName("nm-debug-selector"),
            Button("‹", previous, ClassName("nm-debug-selector-button")),
            Text(value, ClassName("nm-debug-selector-value")),
            Button("›", next, ClassName("nm-debug-selector-button")));
    }

    private static VNode MutatingActions(params (string Label, Action Action, bool Danger)[] actions)
    {
        return Div(ClassName("nm-debug-row-wrap"), actions.Select(action => Button(action.Label, action.Action, ClassName(action.Danger ? "nm-debug-button nm-debug-button-danger" : "nm-debug-button"))));
    }

    private static VNode EffectSlider(string label, float value, Action<float> onChange, float minimum, float maximum)
    {
        return Div(
            ClassName("nm-debug-row"),
            Text(label, ClassName("nm-debug-label")),
            Slider(value, onChange, minimum, maximum, ClassName("nm-debug-slider"), 0f, 14f, 24f, 5f, 5f),
            Text(value.ToString("0.00", CultureInfo.CurrentCulture), ClassName("nm-debug-value")));
    }

    private enum Page
    {
        Player,
        Match,
        EnergyThief,
        Events,
        Effects,
        Pathfinding,
    }
}
