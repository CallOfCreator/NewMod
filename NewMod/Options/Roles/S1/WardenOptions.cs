using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.PluginLoading;
using MiraAPI.Utilities;
using NewMod.Roles.CrewmateRoles.S1;

namespace NewMod.Options.Roles.S1;

[MiraIgnore]
public class WardenOptions : AbstractOptionGroup<WardenRole>
{
    public override string GroupName => MiraLocaleManager.Get("NewMod.Options.Group.Warden");

    [ModdedNumberOption("NewMod.Options.Warden.SealCooldown", 10f, 60f, suffixType: MiraNumberSuffixes.Seconds)]
    public float SealCooldown { get; set; } = 30f;

    [ModdedNumberOption("NewMod.Options.Warden.SealDuration", 5f, 15f, suffixType: MiraNumberSuffixes.Seconds)]
    public float SealDuration { get; set; } = 8f;

    [ModdedNumberOption("NewMod.Options.Warden.ResidualMarkDuration", 5f, 30f, suffixType: MiraNumberSuffixes.Seconds)]
    public float ResidualMarkDuration { get; set; } = 15f;
}
