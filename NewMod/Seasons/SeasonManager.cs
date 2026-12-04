using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MiraAPI.GameModes;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.PluginLoading;
using NewMod.GeneralEvents;
using DateTime = Il2CppSystem.DateTime;

namespace NewMod.Seasons;

public enum SeasonState
{
    Upcoming,
    Active,
    Ended,
}

public static class SeasonManager
{
    private static readonly HashSet<Type> RegisteredSeasonContent = [];

    public static readonly List<ISeason> ActiveSeasons =
    [
        new S1()
    ];

    public static IReadOnlyList<ISeason> StartedSeasons =>
        NewMod.ForceEnableAllSeasons?.Value == true
            ? [.. ActiveSeasons]
            :
            [
                .. ActiveSeasons.Where(season => EffectiveNow >= season.SeasonStartDate.ToUniversalTime())
            ];

    public static IReadOnlyList<ISeason> CurrentActiveSeasons =>
        NewMod.ForceEnableAllSeasons?.Value == true
            ? [.. ActiveSeasons]
            :
            [
                .. ActiveSeasons.Where(season => EffectiveNow >= season.SeasonStartDate.ToUniversalTime() && EffectiveNow <= season.SeasonEndDate.ToUniversalTime())
            ];

    public static IReadOnlyList<ISeason> ContentSeasons =>
        NewMod.ForceEnableAllSeasons?.Value == true
            ? [.. ActiveSeasons]
            :
            [
                .. ActiveSeasons.Where(season => EffectiveNow >= season.SeasonStartDate.ToUniversalTime() && (!season.ContentExpires || EffectiveNow <= season.SeasonEndDate.ToUniversalTime()))
            ];

    public static IReadOnlyList<Type> AvailableAchievementTabTypes =>
    [
        .. ContentSeasons.SelectMany(season => season.GetSeasonAchievementTabTypes()).Distinct()
    ];

    private static DateTime EffectiveNow => AmongUsDateTime.UtcNow;

    public static SeasonState GetState(ISeason season)
    {
        if (NewMod.ForceEnableAllSeasons?.Value == true)
            return SeasonState.Active;

        var now = EffectiveNow;

        if (now < season.SeasonStartDate.ToUniversalTime())
            return SeasonState.Upcoming;

        if (now > season.SeasonEndDate.ToUniversalTime())
            return SeasonState.Ended;

        return SeasonState.Active;
    }

    public static void InitializeSeasons(MainMenuManager menuManager)
    {
        foreach (var season in ContentSeasons)
            RegisterSeasonGeneralEvents(season);

        foreach (var season in ContentSeasons)
            season.HandleMainMenu(menuManager);
    }

    private static void RegisterSeasonGeneralEvents(ISeason season)
    {
        foreach (var type in season.GetSeasonGETypes())
            GeneralEventManager.RegisterEvent(type);
    }

    public static void InjectSeasonContent()
    {
        var pluginInfo = MiraPluginManager.GetPluginByGuid(NewMod.Id);

        if (pluginInfo == null)
            return;

        var managerType = typeof(MiraPluginManager);

        var instance = managerType.GetProperty("Instance", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)?.GetValue(null);

        var roleQueueProperty = managerType.GetProperty("QueuedRoleRegistrations", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        if (roleQueueProperty?.GetValue(instance) is not Dictionary<MiraPluginInfo, List<Type>> roleQueue) return;

        if (!roleQueue.TryGetValue(pluginInfo, out var roles))
        {
            roles = [];
            roleQueue[pluginInfo] = roles;
        }

        var contextType = AccessTools.Inner(managerType, "RegistrationContext");
        var context = Activator.CreateInstance(contextType, pluginInfo, pluginInfo.MiraPlugin, NewMod.Instance, roles);
        var registerModifier = AccessTools.Method(typeof(ModifierManager), "RegisterModifier");
        var registerOptions = AccessTools.Method(typeof(ModdedOptionsManager), "RegisterGroup");
        var registerButton = AccessTools.Method(typeof(CustomButtonManager), "RegisterButton");
        var registerGameMode = AccessTools.Method(typeof(CustomGameModeManager), "RegisterGameMode");

        foreach (var season in ContentSeasons)
        {
            foreach (var type in season.GetSeasonRoleTypes())
            {
                if (roles.Contains(type))
                    continue;

                roles.Add(type);

                NewModEventHandler.RegisterEvents(type);
            }

            foreach (var type in season.GetSeasonModifierTypes())
            {
                if (!RegisteredSeasonContent.Add(type)) continue;

                registerModifier.Invoke(null, [type, context]);
                NewModEventHandler.RegisterEvents(type);
            }

            foreach (var type in season.GetSeasonOptionTypes())
            {
                if (!RegisteredSeasonContent.Add(type)) continue;

                registerOptions.Invoke(null, [type, context]);
            }

            foreach (var type in season.GetSeasonButtonTypes())
            {
                if (!RegisteredSeasonContent.Add(type)) continue;

                registerButton.Invoke(null, [type, context]);
            }

            foreach (var type in season.GetSeasonGamemodeTypes())
            {
                if (!RegisteredSeasonContent.Add(type)) continue;

                registerGameMode.Invoke(null, [type, context]);
            }
        }

        AccessTools.Method(typeof(MiraPluginInfo), "SavePublicCollections").Invoke(pluginInfo, null);
    }
}
