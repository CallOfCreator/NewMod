using UnityEngine;

namespace NewMod.Components.ScreenEffects.Effects;

public class FrozenGlassEffect : ScreenEffect
{
    public static readonly int IntensityProperty = Shader.PropertyToID("_Intensity");
    public static readonly int EffectTimeProperty = Shader.PropertyToID("_EffectTime");
    public static readonly int WindStrengthProperty = Shader.PropertyToID("_WindStrength");
    public static readonly int WindSpeedProperty = Shader.PropertyToID("_WindSpeed");
    public static readonly int StormStrengthProperty = Shader.PropertyToID("_StormStrength");
    public static readonly int StormSpeedProperty = Shader.PropertyToID("_StormSpeed");
    public static readonly int SurgeStrengthProperty = Shader.PropertyToID("_SurgeStrength");

    public AbsoluteZero Source;
    public float ExposureDuration = 4f;
    public float RecoveryDuration = 1.4f;
    public float AudioVolume = 0.65f;
    public float AudioFadeDuration = 0.2f;
    public float Exposure;
    public float Intensity;
    public float AnimationTime;
    public GameObject AudioObject;
    public AudioSource WalkingAudio;
    public AudioSource StandingAudio;

    public override void Initialize()
    {
        CreateMaterial(NewModAsset.FrozenGlassShader.LoadAsset(), "_Intensity", "_EffectTime", "_WindStrength", "_WindSpeed");
        _mat.SetFloat(IntensityProperty, 0f);
        AudioObject = new GameObject(nameof(FrozenGlassEffect));
        AudioObject.transform.SetParent(Owner.transform, false);
        WalkingAudio = CreateAudio(NewModAsset.FrozenWalkingSound.LoadAsset());
        StandingAudio = CreateAudio(NewModAsset.FrozenStandingSound.LoadAsset());
    }

    public AudioSource CreateAudio(AudioClip clip)
    {
        var audio = AudioObject.AddComponent<AudioSource>();
        audio.playOnAwake = false;
        audio.loop = true;
        audio.spatialBlend = 0f;
        audio.outputAudioMixerGroup = SoundManager.Instance.SfxChannel;
        audio.clip = clip;
        audio.volume = 0f;
        audio.Play();
        return audio;
    }

    public override void OnHudUpdate()
    {
        var player = PlayerControl.LocalPlayer;
        var alive = !player.Data.IsDead && !player.Data.Disconnected;
        var exposed = !Source.Melting && alive &&
            !MeetingHud.Instance && !ExileController.Instance && Source.Amount > 0f &&
            (player.GetTruePosition() - (Vector2)Source.transform.position).sqrMagnitude <= Source.Radius * Source.Radius * Source.Amount;
        var duration = exposed ? ExposureDuration : RecoveryDuration;
        Exposure = Mathf.MoveTowards(Exposure, exposed ? 1f : 0f, Time.deltaTime / Mathf.Max(0.01f, duration));
        Intensity = Mathf.SmoothStep(0f, 1f, Exposure);
        AnimationTime += Time.deltaTime;

        var gust = 0.5f + 0.5f * Mathf.Sin(AnimationTime * 1.8f);
        var storm = Mathf.Lerp(0.18f, 0.9f, Intensity) * Mathf.Lerp(0.75f, 1f, gust);
        var windSpeed = Mathf.Lerp(0.8f, 2.4f, Intensity);
        _mat.SetFloat(IntensityProperty, Intensity);
        _mat.SetFloat(EffectTimeProperty, AnimationTime);
        _mat.SetFloat(WindStrengthProperty, storm);
        _mat.SetFloat(WindSpeedProperty, windSpeed * 0.8f);
        if (Source)
        {
            Source.IceMaterial.SetFloat(EffectTimeProperty, AnimationTime);
            Source.IceMaterial.SetFloat(StormStrengthProperty, storm);
            Source.IceMaterial.SetFloat(StormSpeedProperty, windSpeed);
            Source.IceMaterial.SetFloat(SurgeStrengthProperty, Mathf.Lerp(0.3f, 1f, Intensity));
        }

        var audible = alive && !player.inVent && !MeetingHud.Instance && !ExileController.Instance && Constants.ShouldPlaySfx();
        var walking = audible && player.CanMove && player.MyPhysics.GetVelocity().sqrMagnitude > 0.01f;
        var volume = audible ? Intensity * AudioVolume : 0f;
        var fade = Time.deltaTime / Mathf.Max(0.01f, AudioFadeDuration);
        WalkingAudio.volume = Mathf.MoveTowards(WalkingAudio.volume, walking ? volume : 0f, fade);
        StandingAudio.volume = Mathf.MoveTowards(StandingAudio.volume, walking ? 0f : volume, fade);

        if (!Source && Exposure <= 0f)
            Remove();
    }

    public override void Dispose()
    {
        if (AudioObject)
        {
            AudioObject.SetActive(false);
            Object.Destroy(AudioObject);
        }
        Source = null;
        base.Dispose();
    }
}
