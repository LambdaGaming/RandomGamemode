using CustomPlayerEffects;
using Interactables.Interobjects.DoorUtils;
using InventorySystem.Items;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.Scp079Events;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Enums;
using LabApi.Features.Extensions;
using LabApi.Features.Wrappers;
using MapGeneration;
using MEC;
using PlayerRoles;
using Respawning;
using Respawning.Waves;
using UnityEngine;
using static RandomGamemode.RandomGamemode;

namespace RandomGamemode;

enum Gamemode
{
	Invalid,
	Dodgeball,
	PeanutRaid,
	BlueScreenOfDeath,
	NightOfTheLivingNerd,
	Randomizer,
	AnnoyingMimicry,
	LockedIn,
	Infection,
	LivingLikeLarry,
	TroubleInLightContainment
}

public class EventHandlers : CustomEventsHandler
{
	private Gamemode CurrentGamemode;
	private bool resetFriendlyFire;

	private void StartGamemode( Gamemode gm )
	{
		CurrentGamemode = gm;
		switch ( gm )
		{
			case Gamemode.Dodgeball: Timing.RunCoroutine( DodgeBall() ); break;
			case Gamemode.PeanutRaid: Timing.RunCoroutine( PeanutRaid() ); break;
			case Gamemode.BlueScreenOfDeath: Timing.RunCoroutine( BlueScreenOfDeath() ); break;
			case Gamemode.NightOfTheLivingNerd: Timing.RunCoroutine( NightOfTheLivingNerd() ); break;
			case Gamemode.Randomizer: Timing.RunCoroutine( Randomizer() ); break;
			case Gamemode.AnnoyingMimicry: Timing.RunCoroutine( AnnoyingMimicry() ); break;
			case Gamemode.LockedIn: Timing.RunCoroutine( LockedIn() ); break;
			case Gamemode.Infection: Timing.RunCoroutine( Infection() ); break;
			case Gamemode.LivingLikeLarry: Timing.RunCoroutine( LivingLikeLarry() ); break;
			case Gamemode.TroubleInLightContainment: Timing.RunCoroutine( TroubleInLightContainment() ); break;
		}
		Server.SendBroadcast( string.Format( Instance.Config.StartText, RandomGamemode.GetGamemodeName( CurrentGamemode ) ), 6 );
	}

	private IEnumerator<float> DelayedRoundEnd( float delay )
	{
		yield return Timing.WaitForSeconds( delay );
		Round.End( true );
	}

	private void PauseRespawnWaves( bool paused )
	{
		foreach ( SpawnableWaveBase wave in WaveManager.Waves )
		{
			if ( wave is TimeBasedWave timedWave )
				timedWave.Timer.IsForcefullyPaused = paused;
		}
	}

	private void AddPlayerPermission( Player ply, PlayerPermissions perm )
	{
		ply.ReferenceHub.serverRoles.Permissions |= ( ulong ) perm;
	}

	private void RemovePlayerPermission( Player ply, PlayerPermissions perm )
	{
		ply.ReferenceHub.serverRoles.Permissions &= ~( ( ulong ) perm );
	}

#region Gamemodes
	public IEnumerator<float> DodgeBall()
	{
		resetFriendlyFire = Server.FriendlyFire;
		Server.FriendlyFire = true;
		yield return Timing.WaitForSeconds( 3f );

		foreach ( Player ply in Player.List )
		{
			if ( ply.IsSCP )
				ply.SetRole( RoleTypeId.FacilityGuard );

			yield return Timing.WaitForSeconds( 0.5f );
			ply.ClearInventory();

			for ( int i = 0; i < 7; i++ )
				ply.AddItem( ItemType.SCP018 );

			RoleTypeId.NtfCaptain.TryGetRandomSpawnPoint( out Vector3 pos, out float ang );
			ply.Position = pos;
			AddPlayerPermission( ply, PlayerPermissions.FriendlyFireDetectorImmunity );
		}
		yield return Timing.WaitForSeconds( 5f );
		Server.SendBroadcast( Instance.Config.DodgeBallText, 15 );
		PauseRespawnWaves( true );
	}

	public IEnumerator<float> PeanutRaid()
	{
		yield return Timing.WaitForSeconds( 3f );
		foreach ( Player ply in Player.List )
		{
			if ( ply.IsSCP )
			{
				ply.SetRole( RoleTypeId.ClassD );
				yield return Timing.WaitForSeconds( 0.5f );
				ply.Scale *= 0.25f;
			}
			else
			{
				ply.SetRole( RoleTypeId.Scp173 );
			}
		}
		yield return Timing.WaitForSeconds( 5f );
		Server.SendBroadcast( Instance.Config.PeanutRaidText, 15 );
		PauseRespawnWaves( true );
	}

	public IEnumerator<float> BlueScreenOfDeath()
	{
		yield return Timing.WaitForSeconds( 3f );
		List<Player> scps = [];
		foreach ( Player ply in Player.List )
		{
			if ( ply.IsSCP )
			{
				scps.Add( ply );
			}
			else
			{
				ply.SetRole( RoleTypeId.Scientist );
				ply.ClearInventory();
			}
		}

		Player scp079 = scps.RandomItem();
		scps.Remove( scp079 );
		foreach ( Player ply in scps )
			ply.SetRole( RoleTypeId.Scp0492 );

		Map.SetColorOfLights( new Color( 0, 0.35f, 1f ) );
		yield return Timing.WaitForSeconds( 5f );
		Server.SendBroadcast( Instance.Config.BlueScreenOfDeathText, 15 );
		PauseRespawnWaves( true );
	}

	public IEnumerator<float> NightOfTheLivingNerd()
	{
		yield return Timing.WaitForSeconds( 3f );
		foreach ( Player ply in Player.List )
		{
			if ( ply.IsSCP )
			{
				ply.SetRole( RoleTypeId.Scientist );
				ply.ClearInventory();
				ply.AddItem( ItemType.GunLogicer );
				ply.AddItem( ItemType.Flashlight );
				ply.AddItem( ItemType.KeycardFacilityManager );
				ply.SetAmmo( ItemType.Ammo762x39, 1000 );
				RoleTypeId.Scp939.TryGetRandomSpawnPoint( out Vector3 pos, out float ang );
				ply.Position = pos;
				ply.EnableEffect<MovementBoost>();
			}
			else
			{
				ply.SetRole( RoleTypeId.ClassD );
				ply.AddItem( ItemType.Flashlight );
				ply.AddItem( ItemType.SCP268 );
			}
		}
		Map.TurnOffLights( 5000 );
		yield return Timing.WaitForSeconds( 5f );
		Server.SendBroadcast( Instance.Config.LivingNerdText, 15 );
		PauseRespawnWaves( true );
	}

	public IEnumerator<float> Randomizer()
	{
		List<Player> PlyList = [];
		resetFriendlyFire = Server.FriendlyFire;
		Server.FriendlyFire = true;
		yield return Timing.WaitForSeconds( 3f );

		RoleTypeId[] roles = [
			RoleTypeId.NtfCaptain, RoleTypeId.ChaosConscript, RoleTypeId.ClassD,
			RoleTypeId.FacilityGuard, RoleTypeId.Scientist
		];

		RoleTypeId[] scps = [
			RoleTypeId.Scp049, RoleTypeId.Scp0492, RoleTypeId.Scp096,
			RoleTypeId.Scp106, RoleTypeId.Scp173, RoleTypeId.Scp939
		];

		// Set random SCP
		PlyList.AddRange( Player.List );
		yield return Timing.WaitForSeconds( 1f );
		Player scp = PlyList.RandomItem();
		scp.SetRole( scps.RandomItem() );
		PlyList.RemoveAt( PlyList.IndexOf( scp ) );

		// Set random roles for the rest of the players
		foreach ( Player ply in PlyList )
		{
			ply.SetRole( roles.RandomItem() );
			AddPlayerPermission( ply, PlayerPermissions.FriendlyFireDetectorImmunity );
		}

		yield return Timing.WaitForSeconds( 1f );

		// Set random spawns
		foreach ( Player ply in Player.List )
		{
			if ( ply.Role == RoleTypeId.Scp0492 )
			{
				RoleTypeId.ClassD.TryGetRandomSpawnPoint( out Vector3 pos, out float ang );
				ply.Position = pos;
			}
			else
			{
				roles.RandomItem().TryGetRandomSpawnPoint( out Vector3 pos, out float ang );
				ply.Position = pos;
			}
		}

		// Set random inventory items
		Array items = Enum.GetValues( typeof( ItemType ) );
		foreach ( Player ply in Player.List )
		{
			ply.ClearInventory();
			ply.AddItem( ItemType.KeycardO5 );
			for ( int i = 0; i < 7; i++ )
				ply.AddItem( ( ItemType ) items.GetValue( UnityEngine.Random.Range( 0, items.Length ) ) );
		}
		yield return Timing.WaitForSeconds( 5f );
		Server.SendBroadcast( Instance.Config.RandomizerText, 15 );
	}

	public IEnumerator<float> AnnoyingMimicry()
	{
		yield return Timing.WaitForSeconds( 3f );
		foreach ( Player ply in Player.List )
		{
			if ( ply.IsSCP )
			{
					ply.SetRole( RoleTypeId.Scp939 );
				}
			else
			{
					ply.SetRole( RoleTypeId.ClassD );
				ply.AddItem( ItemType.Jailbird );
				}
		}
		yield return Timing.WaitForSeconds( 5f );
		Server.SendBroadcast( Instance.Config.AnnoyingMimicryText, 15 );
		PauseRespawnWaves( true );
	}

	public IEnumerator<float> LockedIn()
	{
		yield return Timing.WaitForSeconds( 5f );
		Server.SendBroadcast( Instance.Config.LockedInText, 15 );
	}

	public IEnumerator<float> Infection()
	{
		yield return Timing.WaitForSeconds( 3f );
		foreach ( Player ply in Player.List )
		{
			if ( ply.IsSCP )
				ply.SetRole( RoleTypeId.Scp049 );
		}
		yield return Timing.WaitForSeconds( 5f );
		Server.SendBroadcast( Instance.Config.InfectionText, 15 );
	}

	public IEnumerator<float> LivingLikeLarry()
	{
		yield return Timing.WaitForSeconds( 3f );
		foreach ( Player ply in Player.List )
		{
			if ( ply.IsSCP )
			{
				ply.SetRole( RoleTypeId.ClassD );
				ply.Position = Door.Get( DoorName.Lcz173Bottom ).Position + ( Vector3.up * 2 );
				ply.AddItem( ItemType.KeycardO5 );
			}
			else
			{
				ply.SetRole( RoleTypeId.Scp106 );
				ply.Position = Door.Get( DoorName.Lcz173Gate ).Position + ( Vector3.up * 2 );
			}
		}
		yield return Timing.WaitForSeconds( 5f );
		Server.SendBroadcast( Instance.Config.LivingLikeLarryText, 15 );
		PauseRespawnWaves( true );
	}

	public IEnumerator<float> TroubleInLightContainment()
	{
		yield return Timing.WaitForSeconds( 3f );
		List<Door> doors = [];
		foreach ( Door door in Door.List )
		{
			if ( door.Zone == FacilityZone.LightContainment )
			{
				doors.Add( door );
				door.IsOpened = true;
				if ( door is CheckpointDoor )
					door.Lock( DoorLockReason.NoPower, true );
			}
		}

		List<ItemType> weps = [
			ItemType.Ammo12gauge, ItemType.Ammo44cal, ItemType.Ammo556x45, ItemType.Ammo762x39, ItemType.Ammo9x19,
			ItemType.GrenadeFlash, ItemType.GrenadeHE, ItemType.GunA7, ItemType.GunAK, ItemType.GunCOM15, ItemType.GunCOM18,
			ItemType.GunCom45, ItemType.GunCrossvec, ItemType.GunE11SR, ItemType.GunFRMG0, ItemType.GunFSP9, ItemType.GunLogicer,
			ItemType.GunRevolver, ItemType.GunSCP127, ItemType.GunShotgun, ItemType.Jailbird
		];
		foreach ( Player ply in Player.List )
		{
			if ( ply.IsSCP )
			{
				ply.SetRole( RoleTypeId.Scp3114 );
			}
			else
			{
				ply.SetRole( RoleTypeId.ClassD );
				ply.Position = doors.RandomItem().Position + ( Vector3.up * 2 );
			}

			for ( int i = 0; i < 3; i++ )
				ply.AddItem( weps.RandomItem() );
		}

		foreach ( Door ev in Door.List.Where( ( door ) => door is ElevatorDoor ) )
		{
			ev.IsOpened = false;
			ev.Lock( DoorLockReason.NoPower, true );
		}
		yield return Timing.WaitForSeconds( 5f );
		Server.SendBroadcast( Instance.Config.TroubleInLightContainmentText, 15 );
		PauseRespawnWaves( true );
	}
#endregion

#region Events
	public override void OnServerRoundStarted()
	{
		if ( RandomGamemode.NextGamemode != Gamemode.Invalid )
		{
			StartGamemode( RandomGamemode.NextGamemode );
			RandomGamemode.NextGamemode = Gamemode.Invalid;
		}
		else if ( UnityEngine.Random.Range( 1, 101 ) <= Instance.Config.GamemodeChance )
		{
			CurrentGamemode = RandomGamemode.EnabledList.RandomItem();
			StartGamemode( CurrentGamemode );
		}

		if ( CurrentGamemode == Gamemode.BlueScreenOfDeath )
			Timing.RunCoroutine( DelayedRoundEnd( 900 ), "DelayedRoundEnd" );
	}

	public override void OnServerWaitingForPlayers()
	{
		if ( resetFriendlyFire )
		{
			Server.FriendlyFire = false;
			resetFriendlyFire = false;
		}
	}

	public override void OnServerRoundEnding( RoundEndingEventArgs ev )
	{
		int totalAlive = 0;
		foreach ( Player ply in Player.List )
		{
			if ( ply.IsAlive )
				totalAlive++;
			RemovePlayerPermission( ply, PlayerPermissions.FriendlyFireDetectorImmunity );
		}

		if ( CurrentGamemode == Gamemode.Randomizer && totalAlive > 1 )
		{
			// Prevents randomizer round from ending if everyone is on the same team
			ev.IsAllowed = false;
		}
	}

	public override void OnServerRoundEnded( RoundEndedEventArgs ev )
	{
		// Broadcast that the gamemode has ended
		if ( CurrentGamemode > 0 )
		{
			Server.SendBroadcast( string.Format( Instance.Config.EndText, RandomGamemode.GetGamemodeName( CurrentGamemode ) ), 6 );
			CurrentGamemode = 0;
			Timing.KillCoroutines( "DelayedRoundEnd" );
			PauseRespawnWaves( false );
		}
	}

	public override void OnPlayerThrewProjectile( PlayerThrewProjectileEventArgs ev )
	{
		// Increase size and decrease fuse time of dodgeballs
		if ( CurrentGamemode == Gamemode.Dodgeball && ev.Projectile is Scp018Projectile scp018 )
		{
			scp018.RemainingTime = 1;
			ev.Player.AddItem( ItemType.SCP018 );
		}
	}

	public override void OnPlayerDroppingItem( PlayerDroppingItemEventArgs ev )
	{
		// Disable dropping dodgeballs so players don't lose all of them
		if ( CurrentGamemode == Gamemode.Dodgeball )
		{
			ev.IsAllowed = false;
		}
	}

	public override void OnPlayerDeactivatingGenerator( PlayerDeactivatingGeneratorEventArgs ev )
	{
		// Prevent generators from being deactivated once they're active
		if ( CurrentGamemode == Gamemode.BlueScreenOfDeath )
		{
			ev.IsAllowed = false;
		}
	}

	public override void OnServerWaveRespawning( WaveRespawningEventArgs ev )
	{
		// Change spawn location for Locked in gamemode
		if ( CurrentGamemode == Gamemode.LockedIn )
		{
			if ( ev.Wave.Faction == Faction.FoundationStaff )
			{
				Timing.CallDelayed( 3, () => {
					foreach( Player ply in ev.SpawningPlayers )
					{
						RoleTypeId.FacilityGuard.TryGetRandomSpawnPoint( out Vector3 pos, out float ang );
						ply.Position = pos;
					}
				} );
			}
			else if ( ev.Wave.Faction == Faction.FoundationEnemy )
			{
				Timing.CallDelayed( 3, () => {
					List<RoleTypeId> scps = [
						RoleTypeId.Scp939, RoleTypeId.Scp049, RoleTypeId.Scp096,
						RoleTypeId.Scp173, RoleTypeId.Scp106
					];
					foreach ( Player ply in ev.SpawningPlayers )
					{
						scps.RandomItem().TryGetRandomSpawnPoint( out Vector3 pos, out float ang );
						ply.Position = pos;
					}
				} );
			}
		}
	}

	public override void OnPlayerDeath( PlayerDeathEventArgs ev )
	{
		// Respawn killed players as 939 for Annoying Mimicry gamemode, and 049-2 for Infection
		if ( CurrentGamemode == Gamemode.AnnoyingMimicry )
		{
			Timing.CallDelayed( 3, () => ev.Player.SetRole( RoleTypeId.Scp939 ) );
		}
		else if ( CurrentGamemode == Gamemode.Infection )
		{
			Timing.CallDelayed( 3, () => {
				ev.Player.SetRole( RoleTypeId.Scp0492 );
				ev.Player.Scale *= 1.15f;
				ev.Player.MaxHealth = 400;
				ev.Player.Health = 400;
			} );
		}
		else if ( CurrentGamemode == Gamemode.TroubleInLightContainment )
		{
			if ( ev.Attacker?.IsSCP is true )
				ev.Attacker.EnableEffect<Invisible>( duration: 20 );
		}
	}

	public override void OnPlayerInteractingDoor( PlayerInteractingDoorEventArgs ev )
	{
		// Disable using gates for Annoying Mimicry and Locked In gamemodes
		if ( ( CurrentGamemode == Gamemode.AnnoyingMimicry || CurrentGamemode == Gamemode.LockedIn ) && ( ev.Door == Door.Get( DoorName.EzGateA ) || ev.Door == Door.Get( DoorName.EzGateB ) ) )
			ev.IsAllowed = false;
	}

	public override void OnServerLczDecontaminationStarting( LczDecontaminationStartingEventArgs ev )
	{
		// Don't decontaminate during Locked In gamemode
		if ( CurrentGamemode == Gamemode.LockedIn )
			ev.IsAllowed = false;
	}

	public override void OnScp079GainingExperience( Scp079GainingExperienceEventArgs ev )
	{
		// Make 079 level up much faster
		if ( CurrentGamemode == Gamemode.BlueScreenOfDeath )
			ev.Amount *= 5;
	}

	public override void OnPlayerEscaping( PlayerEscapingEventArgs ev )
	{
		// Don't allow escaping during Dodgeball
		if ( CurrentGamemode == Gamemode.Dodgeball )
			ev.IsAllowed = false;
	}
#endregion
}
