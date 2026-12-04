using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;

namespace NewMod.Options;

public class GeneralOption : AbstractOptionGroup
{
    public override string GroupName => "NewMod Group";

    [ModdedToggleOption("Allows dead players to open cams anywhere")]
    public bool AllowCams { get; set; } = false;

    [ModdedNumberOption("Total Neutrals", 0f, 10)]
    public float TotalNeutrals { get; set; } = 1f;

    [ModdedToggleOption("Keep Crew Majority")]
    public bool KeepCrewMajority { get; set; } = true;

    [ModdedToggleOption("Prefer Variety")]
    public bool PreferVariety { get; set; } = true;

    [ModdedToggleOption("Dead players can see roles in meetings")]
    public bool ShouldDeadPlayersSeeRoles { get; set; } = true;

    [ModdedToggleOption("Impostor Chat During Meetings")]
    public bool EnableImpostorChat { get; set; } = true;

    [ModdedToggleOption("Anonymous Names in Meetings")]
    public bool EnableAnonymousNamesInMeetings { get; set; } = false;
}
