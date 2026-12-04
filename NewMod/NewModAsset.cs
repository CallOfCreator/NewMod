using MiraAPI.Utilities.Assets;
using Reactor.Utilities;
using TMPro;
using UnityEngine;

namespace NewMod;

public static class NewModAsset
{
    public static AssetBundle Bundle = AssetBundleManager.Load("newmod");

    // Fonts
    public static LoadableAsset<TMP_FontAsset> BrookFont { get; } = new LoadableBundleAsset<TMP_FontAsset>("Brook-FREE SDF", Bundle);

    // Miscellaneous
    public static LoadableAsset<Sprite> Arrow { get; } = new LoadableBundleAsset<Sprite>("arrow.png", Bundle);
    public static LoadableResourceAsset NewModLogo { get; } = new("NewMod.Resources.NewModLogo.png", typeof(NewMod).Assembly);
    public static LoadableAsset<Sprite> MainMenuBackground { get; } = new LoadableBundleAsset<Sprite>("nm_bg_mainmenu.png", Bundle);
    public static LoadableAsset<Sprite> DiscordNormal { get; } = new LoadableBundleAsset<Sprite>("DiscordNormal.png", Bundle);
    public static LoadableAsset<Sprite> DiscordHover { get; } = new LoadableBundleAsset<Sprite>("DiscordHover.png", Bundle);
    public static LoadableAsset<Sprite> DiscordPressed { get; } = new LoadableBundleAsset<Sprite>("DiscordPressed.png", Bundle);
    public static LoadableAsset<Sprite> WebsiteNormal { get; } = new LoadableBundleAsset<Sprite>("WebsiteNormal.png", Bundle);
    public static LoadableAsset<Sprite> WebsiteHover { get; } = new LoadableBundleAsset<Sprite>("WebsiteHover.png", Bundle);
    public static LoadableAsset<Sprite> WebsitePressed { get; } = new LoadableBundleAsset<Sprite>("WebsitePressed.png", Bundle);
    public static LoadableAsset<Sprite> NMIcon { get; } = new LoadableBundleAsset<Sprite>("nm", Bundle);
    public static LoadableAsset<Sprite> CustomCursor { get; } = new LoadableBundleAsset<Sprite>("cursor.png", Bundle);
    public static LoadableAsset<GameObject> Toast { get; } = new LoadableBundleAsset<GameObject>("Toast", Bundle);
    public static LoadableAsset<GameObject> SlashTray { get; } = new LoadableBundleAsset<GameObject>("SlashTray", Bundle);
    public static LoadableAsset<Sprite> ConfirmIconHover { get; } = new LoadableBundleAsset<Sprite>("confirmOutline", Bundle);
    public static LoadableAsset<Sprite> DenyIconHover { get; } = new LoadableBundleAsset<Sprite>("deniedOutline", Bundle);
    public static LoadableResourceAsset ResidualTrace { get; } = new("NewMod.Resources.residualTrace.png", typeof(NewMod).Assembly);
    public static LoadableAsset<Sprite> PowerNodeActive { get; } = new LoadableBundleAsset<Sprite>("active.png", Bundle);
    public static LoadableAsset<Sprite> PowerNodeOvercharged { get; } = new LoadableBundleAsset<Sprite>("overcharged.png", Bundle);

    public static LoadableAsset<Sprite> Crown { get; } = new LoadableBundleAsset<Sprite>("Crown.png", Bundle);
    public static LoadableAsset<Sprite> ViolenceFragment { get; } = new LoadableBundleAsset<Sprite>("ViolenceFragment.png", Bundle);
    public static LoadableAsset<Sprite> AbilityFragment { get; } = new LoadableBundleAsset<Sprite>("AbilityFragment.png", Bundle);
    public static LoadableAsset<Sprite> FateFragment { get; } = new LoadableBundleAsset<Sprite>("FateFragment.png", Bundle);

    // Button icons
    public static LoadableResourceAsset ShowScreenshotButton { get; } = new("NewMod.Resources.showscreenshot.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset DoomAwakeningButton { get; } = new("NewMod.Resources.doomawakening.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset NecromancerButton { get; } = new("NewMod.Resources.Revive2.png", typeof(NewMod).Assembly);
    public static LoadableAsset<Sprite> InjectButton { get; } = new LoadableBundleAsset<Sprite>("Inject.png", Bundle);
    public static LoadableAsset<Sprite> CleanseButton { get; } = new LoadableBundleAsset<Sprite>("Cleanse.png", Bundle);
    public static LoadableAsset<Sprite> InjectAdrenaline { get; } = new LoadableBundleAsset<Sprite>("injectAdrenaline.png", Bundle);
    public static LoadableAsset<Sprite> InjectSedative { get; } = new LoadableBundleAsset<Sprite>("injectSedative.png", Bundle);
    public static LoadableAsset<Sprite> SubmitResearch { get; } = new LoadableBundleAsset<Sprite>("SubmitResearch.png", Bundle);
    public static LoadableAsset<Sprite> Prank { get; } = new LoadableBundleAsset<Sprite>("Prank.png", Bundle);
    public static LoadableResourceAsset DeadBodySprite { get; } = new("NewMod.Resources.deadbody.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset Camera { get; } = new("NewMod.Resources.cam.png", typeof(NewMod).Assembly);
    public static LoadableAsset<Sprite> CameraOff { get; } = new LoadableBundleAsset<Sprite>("cam_off.png", Bundle);

    public static LoadableAsset<Sprite> ArbitratorLeverage { get; } = new LoadableBundleAsset<Sprite>("ArbitratorLeverage.png", Bundle);
    public static LoadableAsset<Sprite> CashOut { get; } = new LoadableBundleAsset<Sprite>("BountyCashOut.png", Bundle);
    public static LoadableAsset<Sprite> Siphon { get; } = new LoadableBundleAsset<Sprite>("EnergyThiefSiphon.png", Bundle);
    public static LoadableAsset<Sprite> DeployShadow { get; } = new LoadableBundleAsset<Sprite>("ShadeDeployShadow.png", Bundle);
    public static LoadableAsset<Sprite> UsurperClaim { get; } = new LoadableBundleAsset<Sprite>("UsurperClaim.png", Bundle);
    public static LoadableAsset<Sprite> CollectTraceButton { get; } = new LoadableBundleAsset<Sprite>("CollectTrace.png", Bundle);
    public static LoadableAsset<Sprite> HarvestButton { get; } = new LoadableBundleAsset<Sprite>("Harvest.png", Bundle);
    public static LoadableAsset<Sprite> ManifestButton { get; } = new LoadableBundleAsset<Sprite>("Manifest.png", Bundle);
    public static LoadableAsset<Sprite> StickyIcon { get; } = new LoadableBundleAsset<Sprite>("stickyIcon.png", Bundle);
    public static LoadableAsset<Sprite> MomentumIcon { get; } = new LoadableBundleAsset<Sprite>("momentumIcon.png", Bundle);
    public static LoadableAsset<Sprite> MarkedIcon { get; } = new LoadableBundleAsset<Sprite>("markedIcon.png", Bundle);
    public static LoadableAsset<Sprite> LazyIcon { get; } = new LoadableBundleAsset<Sprite>("lazyIcon.png", Bundle);
    public static LoadableAsset<Sprite> ExplosiveIcon { get; } = new LoadableBundleAsset<Sprite>("ExplosiveIcon.png", Bundle);
    public static LoadableAsset<Sprite> DrowsyIcon { get; } = new LoadableBundleAsset<Sprite>("drowsyIcon.png", Bundle);

    public static LoadableAsset<Sprite> SendWraith { get; } = new LoadableBundleAsset<Sprite>("WraithCallerWraith.png", Bundle);
    public static LoadableAsset<Sprite> TerminateButton { get; } = new LoadableBundleAsset<Sprite>("TerminatorTerminate.png", Bundle);
    public static LoadableAsset<Sprite> CameraEnabled { get; } = new LoadableBundleAsset<Sprite>("cam_enabled.png", Bundle);
    public static LoadableAsset<Sprite> CameraEnabledOutline { get; } = new LoadableBundleAsset<Sprite>("cam_enabled.png", Bundle);
    public static LoadableAsset<Sprite> CameraDisabled { get; } = new LoadableBundleAsset<Sprite>("cam_disabled.png", Bundle);
    public static LoadableAsset<Sprite> CameraDisabledOutline { get; } = new LoadableBundleAsset<Sprite>("cam_disabled.png", Bundle);
    public static LoadableAsset<Sprite> TyrantAlliance { get; } = new LoadableBundleAsset<Sprite>("tyrantAlliance.png", Bundle);
    public static LoadableAsset<Sprite> TyrantRejectAlliance { get; } = new LoadableBundleAsset<Sprite>("tyrantRejectAlliance.png", Bundle);
    public static LoadableAsset<Sprite> TyrantIntimidate { get; } = new LoadableBundleAsset<Sprite>("tyrantIntimidate.png", Bundle);
    public static LoadableAsset<Sprite> StrikeButton { get; } = new LoadableBundleAsset<Sprite>("PulsebladeSlash.png", Bundle);
    public static LoadableAsset<Sprite> Shield { get; } = new LoadableBundleAsset<Sprite>("Shield.png", Bundle);
    public static LoadableAsset<Sprite> ArcButton { get; } = new LoadableBundleAsset<Sprite>("Arc.png", Bundle);
    public static LoadableResourceAsset VerifyButton { get; } = new("NewMod.Resources.verifier.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset VanillaKillButton { get; } = new("NewMod.Resources.killbutton.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset EnterVoid { get; } = new("NewMod.Resources.EnterVoid.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset WardenSeal { get; } = new("NewMod.Resources.Seal.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset WardenInvestigate { get; } = new("NewMod.Resources.investigate.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset AccuseButton { get; } = new("NewMod.Resources.Accuse.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset DefendButton { get; } = new("NewMod.Resources.Defend.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset ReflectButton { get; } = new("NewMod.Resources.RoleIcons.Reflect.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset DeadlockButton { get; } = new("NewMod.Resources.deadlock.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset OverrideButton { get; } = new("NewMod.Resources.override.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset AnchorButton { get; } = new("NewMod.Resources.anchor.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset WanderButton { get; } = new("NewMod.Resources.wander.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset GroundAbilityButton { get; } = new("NewMod.Resources.GroundAbility.png", typeof(NewMod).Assembly);

    // Energy category icons
    public static LoadableAsset<Sprite> AggressionEnergyIcon { get; } = new LoadableBundleAsset<Sprite>("aggression.png", Bundle);
    public static LoadableAsset<Sprite> ControlEnergyIcon { get; } = new LoadableBundleAsset<Sprite>("control.png", Bundle);
    public static LoadableAsset<Sprite> IntelligenceEnergyIcon { get; } = new LoadableBundleAsset<Sprite>("intelligence.png", Bundle);
    public static LoadableAsset<Sprite> MobilityEnergyIcon { get; } = new LoadableBundleAsset<Sprite>("mobility.png", Bundle);
    public static LoadableAsset<Sprite> ProtectionEnergyIcon { get; } = new LoadableBundleAsset<Sprite>("protection.png", Bundle);

    // SFX
    public static LoadableAsset<AudioClip> ReviveSound { get; } = new LoadableBundleAsset<AudioClip>("revive.wav", Bundle);
    public static LoadableAsset<AudioClip> DoomAwakeningSound { get; } = new LoadableBundleAsset<AudioClip>("gloomy_aura.wav", Bundle);
    public static LoadableAsset<AudioClip> DoomAwakeningEndSound { get; } = new LoadableBundleAsset<AudioClip>("evil_laugh.wav", Bundle);
    public static LoadableAsset<AudioClip> FeignDeathSound { get; } = new LoadableBundleAsset<AudioClip>("feign_death.wav", Bundle);
    public static LoadableAsset<AudioClip> VisionarySound { get; } = new LoadableBundleAsset<AudioClip>("visionary_sound.wav", Bundle);
    public static LoadableAsset<AudioClip> StrikeSound { get; } = new LoadableBundleAsset<AudioClip>("strike_sound.wav", Bundle);
    public static LoadableAsset<AudioClip> FearSound { get; } = new LoadableBundleAsset<AudioClip>("fear_sound.wav", Bundle);
    public static LoadableAsset<AudioClip> HeartbeatSound { get; } = new LoadableBundleAsset<AudioClip>("heartbeat_sound.wav", Bundle);
    public static LoadableAsset<AudioClip> GEEnterSound { get; } = new LoadableBundleAsset<AudioClip>("ge_enter.wav", Bundle);
    public static LoadableAsset<AudioClip> GEExitSound { get; } = new LoadableBundleAsset<AudioClip>("ge_exit.wav", Bundle);
    public static LoadableAsset<AudioClip> EnterVoidSFX { get; } = new LoadableBundleAsset<AudioClip>("entervoid.wav", Bundle);

    public static LoadableAsset<AudioClip> FrozenWalkingSound { get; } = new LoadableBundleAsset<AudioClip>("walking-sfx.wav", Bundle);
    public static LoadableAsset<AudioClip> FrozenStandingSound { get; } = new LoadableBundleAsset<AudioClip>("standing.wav", Bundle);

    // Role Icons
    public static LoadableResourceAsset StrikeIcon { get; } = new("NewMod.Resources.RoleIcons.StrikeIcon.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset ReflectIcon { get; } = new("NewMod.Resources.RoleIcons.Reflect.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset TerminatorIcon { get; } = new("NewMod.Resources.RoleIcons.Terminate.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset InjectIcon { get; } = new("NewMod.Resources.RoleIcons.InjectIcon.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset CrownIcon { get; } = new("NewMod.Resources.RoleIcons.CrownIcon.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset WraithIcon { get; } = new("NewMod.Resources.RoleIcons.WraithIcon.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset ShieldIcon { get; } = new("NewMod.Resources.RoleIcons.ShieldIcon.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset RadarIcon { get; } = new("NewMod.Resources.RoleIcons.RadarIcon.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset SlashIcon { get; } = new("NewMod.Resources.RoleIcons.SlashIcon.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset DeployZoneIcon { get; } = new("NewMod.Resources.RoleIcons.DeployzoneIcon.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset ReviveIcon { get; } = new("NewMod.Resources.RoleIcons.ReviveIcon.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset VerifyIcon { get; } = new("NewMod.Resources.RoleIcons.VerifyIcon.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset VoidwalkerIcon { get; } = new("NewMod.Resources.RoleIcons.VoidwalkerIcon.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset WardenIcon { get; } = new("NewMod.Resources.RoleIcons.WardenRoleIcon.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset EnergyThiefIcon { get; } = new("NewMod.Resources.GridBreachAbilityIcon.png", typeof(NewMod).Assembly);

    // Notif Icons
    public static LoadableResourceAsset SpeedDebuff { get; } = new("NewMod.Resources.NotifIcons.speed_debuff.png", typeof(NewMod).Assembly);
    public static LoadableResourceAsset Freeze { get; } = new("NewMod.Resources.NotifIcons.freeze.png", typeof(NewMod).Assembly);

    // Shaders
    public static LoadableAsset<Shader> GlitchShader { get; } = new LoadableBundleAsset<Shader>("GlitchFullScreen.shader", Bundle);
    public static LoadableAsset<Shader> GlitchScreenV2 { get; } = new LoadableBundleAsset<Shader>("GlitchFullScreenV2.shader", Bundle);
    public static LoadableAsset<Shader> EarthquakeShader { get; } = new LoadableBundleAsset<Shader>("EarthquakeFullScreen.shader", Bundle);
    public static LoadableAsset<Shader> SlowPulseHueShader { get; } = new LoadableBundleAsset<Shader>("SlowPulseHue.shader", Bundle);
    public static LoadableAsset<Shader> DistorationWaveShader { get; } = new LoadableBundleAsset<Shader>("DistorationWave.shader", Bundle);
    public static LoadableAsset<Shader> ShadowFluxShader { get; } = new LoadableBundleAsset<Shader>("ShadowFlux.shader", Bundle);
    public static LoadableAsset<Shader> CrismonVortexShader { get; } = new LoadableBundleAsset<Shader>("CrismonVortexV3.shader", Bundle);
    public static LoadableAsset<Shader> VoidwalkerTransitionVoid { get; } = new LoadableBundleAsset<Shader>("VoidwalkerTransition.shader", Bundle);
    public static LoadableAsset<Shader> VoidwalkerVoidShader { get; } = new LoadableBundleAsset<Shader>("VoidwalkerVoid.shader", Bundle);
    public static LoadableAsset<Shader> NegativeRealityShader { get; } = new LoadableBundleAsset<Shader>("NegativeReality.shader", Bundle);
    public static LoadableAsset<Shader> NightTimeShader { get; } = new LoadableBundleAsset<Shader>("NightTime.shader", Bundle);
    public static LoadableAsset<Shader> EnergyThiefBreak { get; } = new LoadableBundleAsset<Shader>("EnergyThiefBreak.shader", Bundle);
    public static LoadableAsset<Shader> WraithHuntShader { get; } = new LoadableBundleAsset<Shader>("WraithHaunt.shader", Bundle);
    public static LoadableAsset<Shader> FrozenGlassShader { get; } = new LoadableBundleAsset<Shader>("FrozenGlass.shader", Bundle);
    public static LoadableAsset<Shader> FrozenDominionShader { get; } = new LoadableBundleAsset<Shader>("FrozenDominion.shader", Bundle);
    public static LoadableAsset<Shader> TyrantIntimidateShader { get; } = new LoadableBundleAsset<Shader>("TyrantIntimidate.shader", Bundle);

    // Textures
    public static LoadableAsset<Texture2D> NoiseTex { get; } = new LoadableBundleAsset<Texture2D>("noise.png", Bundle);
    public static LoadableAsset<Texture2D> CrismonTexture { get; } = new LoadableBundleAsset<Texture2D>("turbulence8.png", Bundle);

    // General Events
    public static LoadableAsset<GameObject> GeneralEventHud { get; } = new LoadableBundleAsset<GameObject>("GeneralEvent", Bundle);
    public static LoadableAsset<Sprite> CrismonIcon { get; } = new LoadableBundleAsset<Sprite>("crismon_ge_icon.png", Bundle);
    public static LoadableAsset<Sprite> NegativeRealityIcon { get; } = new LoadableBundleAsset<Sprite>("negativeicon.png", Bundle);
    public static LoadableAsset<Sprite> IdentityCrisisIcon { get; } = new LoadableBundleAsset<Sprite>("identitycrisis.png", Bundle);
    public static LoadableAsset<Sprite> RoleScrambleIcon { get; } = new LoadableBundleAsset<Sprite>("rolescramble.png", Bundle);
    public static LoadableAsset<Sprite> SystemOverrideIcon { get; } = new LoadableBundleAsset<Sprite>("systemoverride.png", Bundle);
    public static LoadableAsset<Sprite> AbilityExchangeIcon { get; } = new LoadableBundleAsset<Sprite>("abilityexchange.png", Bundle);
    public static LoadableAsset<Sprite> NoMansLandIcon { get; } = new LoadableBundleAsset<Sprite>("nomansland.png", Bundle);
    public static LoadableAsset<Sprite> ScrDesyncIcon { get; } = new LoadableBundleAsset<Sprite>("scrdesyncicon.png", Bundle);

    // Cosmetics
    public static LoadableAsset<Sprite> OG_NewModHat { get; } = new LoadableBundleAsset<Sprite>("og_newmod.png", Bundle);
    public static LoadableAsset<Sprite> MintIceCreamHat { get; } = new LoadableBundleAsset<Sprite>("minticecream.png", Bundle);
    public static LoadableAsset<Sprite> StrawberryIceCreamHat { get; } = new LoadableBundleAsset<Sprite>("strawberryicecream.png", Bundle);
    public static LoadableAsset<Sprite> PizzaHat { get; } = new LoadableBundleAsset<Sprite>("pizza.png", Bundle);
    public static LoadableAsset<Sprite> SqueezeCapHat { get; } = new LoadableBundleAsset<Sprite>("squeezecap.png", Bundle);
    public static LoadableAsset<Sprite> ZrosHat { get; } = new LoadableBundleAsset<Sprite>("zros.png", Bundle);
    public static LoadableAsset<Sprite> IGotanIdeaHat { get; } = new LoadableBundleAsset<Sprite>("igotanidea.png", Bundle);
    public static LoadableAsset<Sprite> CottonMemoriesVisor { get; } = new LoadableBundleAsset<Sprite>("cottonmemories.png", Bundle);
    public static LoadableAsset<Sprite> MaliciousLook { get; } = new LoadableBundleAsset<Sprite>("maliciouslook.png", Bundle);
    public static LoadableAsset<Sprite> GlitchedRealityHat { get; } = new LoadableBundleAsset<Sprite>("glitchedreality.png", Bundle);
    public static LoadableAsset<Sprite> SunnyNameplate { get; } = new LoadableBundleAsset<Sprite>("sunnynameplate.png", Bundle);
    public static LoadableAsset<Sprite> NMraveNameplate { get; } = new LoadableBundleAsset<Sprite>("nmrave.png", Bundle);
    public static LoadableAsset<Sprite> AirshipNameplate { get; } = new LoadableBundleAsset<Sprite>("theairshipship.png", Bundle);
    public static LoadableAsset<Sprite> PolusPlanetNameplate { get; } = new LoadableBundleAsset<Sprite>("theplanetofplus.png", Bundle);
    public static LoadableAsset<Sprite> DanceAndFireNameplate { get; } = new LoadableBundleAsset<Sprite>("DanceAndFire.png", Bundle);
    public static LoadableAsset<Sprite> DoWorryVisor { get; } = new LoadableBundleAsset<Sprite>("DoWorry.png", Bundle);
    public static LoadableAsset<Sprite> CosmicVisor { get; } = new LoadableBundleAsset<Sprite>("CosmicVisor.png", Bundle);
    public static LoadableAsset<Sprite> FoggedUpVisor { get; } = new LoadableBundleAsset<Sprite>("foggedup.png", Bundle);
    public static LoadableAsset<Sprite> CosmicNebulaNameplate { get; } = new LoadableBundleAsset<Sprite>("cosmicnebula.png", Bundle);

    // Minigames
    public static LoadableAsset<GameObject> VerifyMinigame { get; } = new LoadableBundleAsset<GameObject>("VerifyMinigame", Bundle);
    public static LoadableAsset<GameObject> WraithCallerMinigame { get; } = new LoadableBundleAsset<GameObject>("WraithCallerMinigame", Bundle);
    public static LoadableAsset<GameObject> PhotoPanelMinigame { get; } = new LoadableBundleAsset<GameObject>("PhotoPanelMinigame", Bundle);

    // GameModes
    public static LoadableAsset<Sprite> WraithSiegeFlag { get; } = new LoadableBundleAsset<Sprite>("flag.png", Bundle);
    public static LoadableAsset<Sprite> WraithSiegeTicket { get; } = new LoadableBundleAsset<Sprite>("ticket.png", Bundle);
    public static LoadableAsset<Sprite> WraithSiegeWraith { get; } = new LoadableBundleAsset<Sprite>("wraith.png", Bundle);
    public static LoadableResourceAsset WraithSiegeBanish { get; } = new("NewMod.Resources.banish.png", typeof(NewMod).Assembly);
}
