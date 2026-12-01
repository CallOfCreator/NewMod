using UnityEngine;

namespace NewMod.Components.ScreenEffects.Effects;

public class TyrantIntimidateEffect : ScreenEffect
{
    public float FadeInSpeed = 5f;
    public float FadeOutSpeed = 3.333333f;
    public float Intensity;

    public override void Initialize()
    {
        CreateMaterial(NewModAsset.TyrantIntimidateShader.LoadAsset(), "_Intensity");
        _mat.SetFloat(Shader.PropertyToID("_Strength"), 0.5f);
        _mat.SetFloat(Shader.PropertyToID("_Intensity"), 0f);
    }

    public override void OnHudUpdate()
    {
        var player = PlayerControl.LocalPlayer;
        if (!player || player.Data.IsDead || player.Data.Disconnected || MeetingHud.Instance || ExileController.Instance)
        {
            Remove();
            return;
        }

        var affected = FearPulseArea.AffectedPlayers.Contains(player.PlayerId);
        Intensity = Mathf.MoveTowards(Intensity, affected ? 1f : 0f, (affected ? FadeInSpeed : FadeOutSpeed) * Time.deltaTime);
        _mat.SetFloat(Shader.PropertyToID("_Intensity"), Intensity);

        if (!affected && Intensity <= 0f)
            Remove();
    }
}
