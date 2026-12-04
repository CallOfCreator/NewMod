using MiraAPI.Modifiers;
using NewMod.Modifiers.S1;
using NewMod.Utilities;
using UnityEngine;

namespace NewMod.Components.ScreenEffects.Effects;

public class WraithHuntEffect : ScreenEffect
{
    public float NearDistance = 1.25f;
    public float FarDistance = 6f;
    public float FadeSpeed = 3f;
    public float Intensity;

    public override void Initialize()
    {
        CreateMaterial(NewModAsset.WraithHuntShader.LoadAsset(), "_Intensity");
        _mat.SetFloat(Shader.PropertyToID("_Intensity"), 0f);
    }

    public override void OnHudUpdate()
    {
        var player = PlayerControl.LocalPlayer;
        if (!player || player.Data.IsDead || player.Data.Disconnected || MeetingHud.Instance || ExileController.Instance || player.HasModifier<InVoid>())
        {
            Remove();
            return;
        }

        var nearestDistance = float.PositiveInfinity;
        var position = player.GetTruePosition();
        foreach (var npc in WraithCallerUtilities.ActiveNpcs.Values)
        {
            if (!npc || !npc.isActive || npc.Target != player || !npc.Owner || npc.Owner.Data.IsDead || npc.Owner.Data.Disconnected)
                continue;

            nearestDistance = Mathf.Min(nearestDistance, Vector2.Distance(position, npc.Visual.transform.position));
        }

        if (float.IsPositiveInfinity(nearestDistance))
        {
            Remove();
            return;
        }

        var targetIntensity = 1f - Mathf.InverseLerp(NearDistance, FarDistance, nearestDistance);
        Intensity = Mathf.MoveTowards(Intensity, targetIntensity, FadeSpeed * Time.deltaTime);
        _mat.SetFloat(Shader.PropertyToID("_Intensity"), Intensity);
    }
}
