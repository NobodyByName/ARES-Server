using Ares.Common.Game.Players;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Raid.World;

/// <content>The quick-use deployables and grenade traps raiders put down.</content>
public sealed partial class RaidWorld
{
    private const string GasMineSpreadClass = "/Game/Pioneer/Items/Deployables/JumpMine_StaminaDoT/BP_WItem_Spread_JumpMine_StaminaDoT.BP_WItem_Spread_JumpMine_StaminaDoT_C";

    /// <summary>The deployables and grenade traps raiders put down. Used on the game loop only.</summary>
    private WorldDeployables Deployables { get; }

    // Applies the server-side effect when a deployable trap or emitter activates (or pulses).
    // Client actor spawn/FX replication for these uncaptured blueprint classes is deferred.
    private void ActivateDeployable(RaidDeployable deployable)
    {
        switch (deployable.Spec.Kind)
        {
            case DeployableKind.GasGrenadeTrap:
                if (GasClouds.Of(GasMineSpreadClass) is { } cloud)
                {
                    Gas.Spread(cloud, deployable.Location, deployable.Since);
                }

                break;
            case DeployableKind.SurgeCoil:
                PulseSurgeCoil(deployable);
                break;
            case DeployableKind.Deadline:
                DetonateDeadline(deployable);
                break;
        }
    }

    private void PulseSurgeCoil(RaidDeployable deployable)
    {
        if (Arcs.Around(deployable.Location, deployable.Spec.TriggerRadius, throughWalls: false) is not { } reach)
        {
            return;
        }

        double now = Clock();
        double world = WorldSeconds(now);
        foreach (ReachedPlayer reached in reach.Players)
        {
            if (Unsheltered(reached.Target) is { } player && player.Id != deployable.Owner.Id && !AreFriends(deployable.Owner.Id, player.Id))
            {
                player.Electrification.Electrify(world, ElectrifiedEffects.JoltMineStun);
            }
        }

        ArcStunRules rules = GameData.Mines.ArcStun;
        foreach (ReachedArc reached in reach.Arcs)
        {
            Arcs.Stun(Arcs.All[reached.Index], now + rules.Seconds, rules.Thrust);
        }
    }

    private void DetonateDeadline(RaidDeployable deployable)
    {
        BlastArea area = new("", 900, [], Occluded: true);
        ArcAttackDamage damage = new(ArcDamageType.Explosive, 120);
        Hurt(deployable.Owner, deployable.Spec.TechnicalName, deployable.Location, area, damage, hurtsOwner: true);
    }
}
