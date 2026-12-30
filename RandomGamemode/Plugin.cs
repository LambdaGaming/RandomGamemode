using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;

namespace RandomGamemode;

public class RandomGamemode : Plugin<Config>
{
	public override string Name => "Random Gamemode";
	public override string Description => "Configurable chance of activating a special gamemode when the round starts.";
	public override string Author { get; } = "OPGman";
	public override Version Version => new( 3, 0, 0 );
	public override Version RequiredApiVersion { get; } = new Version( LabApiProperties.CompiledVersion );

	public static RandomGamemode Instance = null!;
	public EventHandlers Events { get; } = new();

	internal static List<Gamemode> EnabledList = [];
	internal static Gamemode NextGamemode = Gamemode.Invalid;

	internal static string GetGamemodeName( Gamemode gm )
	{
		return gm switch
		{
			Gamemode.Dodgeball => "Dodgeball",
			Gamemode.PeanutRaid => "Peanut Raid",
			Gamemode.BlueScreenOfDeath => "Blue Screen of Death",
			Gamemode.NightOfTheLivingNerd => "Night of the Living Nerd",
			Gamemode.Randomizer => "Randomizer",
			Gamemode.AnnoyingMimicry => "Annoying Mimicry",
			Gamemode.LockedIn => "Locked In",
			Gamemode.Infection => "Infection",
			Gamemode.LivingLikeLarry => "Living Like Larry",
			Gamemode.TroubleInLightContainment => "Trouble in Light Containment",
			_ => "Invalid Gamemode",
		};
	}

	public override void Enable()
	{
		Instance = this;
		CustomHandlersManager.RegisterEventsHandler( Events );

		// This ensures that the chances of a gamemode being selected are still the same, even if some are disabled
		if ( Config.DodgeBallEnabled )
			EnabledList.Add( Gamemode.Dodgeball );
		if ( Config.PeanutRaidEnabled )
			EnabledList.Add( Gamemode.PeanutRaid );
		if ( Config.BlueScreenOfDeathEnabled )
			EnabledList.Add( Gamemode.BlueScreenOfDeath );
		if ( Config.LivingNerdEnabled )
			EnabledList.Add( Gamemode.NightOfTheLivingNerd );
		if ( Config.RandomizerEnabled )
			EnabledList.Add( Gamemode.Randomizer );
		if ( Config.AnnoyingMimicryEnabled )
			EnabledList.Add( Gamemode.AnnoyingMimicry );
		if ( Config.LockedInEnabled )
			EnabledList.Add( Gamemode.LockedIn );
		if ( Config.InfectionEnabled )
			EnabledList.Add( Gamemode.Infection );
		if ( Config.LivingLikeLarryEnabled )
			EnabledList.Add( Gamemode.LivingLikeLarry );
		if ( Config.TroubleInLightContainmentEnabled )
			EnabledList.Add( Gamemode.TroubleInLightContainment );
	}

	public override void Disable()
	{
		Instance = null!;
		CustomHandlersManager.UnregisterEventsHandler( Events );
	}
}
