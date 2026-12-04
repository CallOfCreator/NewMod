using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.PluginLoading;
using MiraAPI.Utilities;
using NewMod.Roles.NeutralRoles.S1;

namespace NewMod.Options.Roles.S1;

[MiraIgnore]
public sealed class BountyOptions : AbstractOptionGroup<Bounty>
{
    [ModdedNumberOption("NewMod.Options.Bounty.HeadStart", 1f, 6f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float HeadStart { get; set; } = 3f;

    [ModdedNumberOption("NewMod.Options.Bounty.TrackingInterval", 2f, 10f, 1f, MiraNumberSuffixes.Seconds)]
    public float TrackingInterval { get; set; } = 4f;

    [ModdedNumberOption("NewMod.Options.Bounty.ContactGrace", 2f, 15f, 1f, MiraNumberSuffixes.Seconds)]
    public float ContactGrace { get; set; } = 2f;

    public override string GroupName => MiraLocaleManager.Get("NewMod.Options.Group.Bounty");

    [ModdedNumberOption("NewMod.Options.Bounty.CashOutCooldown", 10f, 30f, 5f, MiraNumberSuffixes.Seconds)]
    public float CashOutCooldown { get; set; } = 15f;

    [ModdedNumberOption("NewMod.Options.Bounty.CashOutRange", 0.75f, 2.5f, 0.25f, MiraNumberSuffixes.Distance)]
    public float CashOutRange { get; set; } = 1f;

    [ModdedNumberOption("NewMod.Options.Bounty.EscortRange", 1f, 4f, 0.25f, MiraNumberSuffixes.Distance)]
    public float EscortRange { get; set; } = 2f;

    [ModdedNumberOption("NewMod.Options.Bounty.EscortDuration", 10f, 45f, 5f, MiraNumberSuffixes.Seconds)]
    public float EscortDuration { get; set; } = 25f;

    [ModdedNumberOption("NewMod.Options.Bounty.CollectionDuration", 5f, 20f, 1f, MiraNumberSuffixes.Seconds)]
    public float CollectionDuration { get; set; } = 10f;
}
