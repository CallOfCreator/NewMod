using HarmonyLib;
using NewMod.Components.ScreenEffects;
using NewMod.Components.ScreenEffects.Effects;
using UnityEngine;

namespace NewMod.Patches;

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.PlayStepSound))]
public static class FrozenFootstepPatch
{
    [HarmonyPrefix]
    public static bool Prefix(PlayerControl __instance)
    {
        if (__instance != PlayerControl.LocalPlayer)
            return true;
        var effect = Camera.main.GetScreenEffect<FrozenGlassEffect>();
        return effect.WalkingAudio.volume <= 0.01f;
    }
}
