using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.PluginLoading;
using MiraAPI.Utilities;

namespace NewMod.Options.Roles.S1;

[MiraIgnore]
public class DeadwireOptions : AbstractOptionGroup<global::NewMod.Roles.ImpostorRoles.S1.Deadwire>
{
    public override string GroupName => MiraLocaleManager.Get("NewMod.Options.Group.Deadwire");

    [ModdedNumberOption("NewMod.Options.Deadwire.DeadlockCooldown", 25f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float DeadlockCooldown { get; set; } = 35f;

    [ModdedNumberOption("NewMod.Options.Deadwire.DeadlockDuration", 6f, 15f, 1f, MiraNumberSuffixes.Seconds)]
    public float DeadlockDuration { get; set; } = 10f;

    [ModdedNumberOption("NewMod.Options.Deadwire.DeadlockUses", 1, 3, 1, "#", "#")]
    public int DeadlockUses { get; set; } = 2;

    [ModdedNumberOption("NewMod.Options.Deadwire.DeadlockRange", 0.75f, 2.5f, 0.25f, MiraNumberSuffixes.Distance)]
    public float DeadlockRange { get; set; } = 1.5f;

    [ModdedNumberOption("NewMod.Options.Deadwire.OverrideCooldown", 3f, 15f, 1f, MiraNumberSuffixes.Seconds)]
    public float OverrideCooldown { get; set; } = 5f;

    [ModdedNumberOption("NewMod.Options.Deadwire.KillCooldownReduction", 1f, 15f, 1f, MiraNumberSuffixes.Seconds)]
    public float KillCooldownReduction { get; set; } = 8f;

    [ModdedNumberOption("NewMod.Options.Deadwire.MinimumKillDelay", 2f, 10f, 1f, MiraNumberSuffixes.Seconds)]
    public float MinimumKillDelay { get; set; } = 3f;

    [ModdedNumberOption("NewMod.Options.Deadwire.TrackingDuration", 3f, 12f, 1f, MiraNumberSuffixes.Seconds)]
    public float TrackingDuration { get; set; } = 6f;

    [ModdedNumberOption("NewMod.Options.Deadwire.BlinkDistance", 1f, 4f, 0.25f, MiraNumberSuffixes.Distance)]
    public float BlinkDistance { get; set; } = 2.5f;

    [ModdedNumberOption("NewMod.Options.Deadwire.JamDuration", 3f, 12f, 1f, MiraNumberSuffixes.Seconds)]
    public float JamDuration { get; set; } = 6f;

    [ModdedNumberOption("NewMod.Options.Deadwire.BarrierDuration", 3f, 12f, 1f, MiraNumberSuffixes.Seconds)]
    public float BarrierDuration { get; set; } = 6f;
}
