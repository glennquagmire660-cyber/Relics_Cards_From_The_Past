using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace App1.App1Code.Relics;

/// <summary>
/// 涅奥的悲恸：进入的前 Rooms 场战斗中，所有怪物生命变为 1。
/// 多人同时持有时，同一场战斗只扣一个人的计数。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class NeowsLamentRelic : App1Relic
{
    private const int RoomCount = 3;

    private static readonly object CombatClaimLock = new();
    private static ICombatState? _claimedCombat;
    private static NeowsLamentRelic? _claimedPayer;

    private int _roomsRemaining = RoomCount;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool ShouldReceiveCombatHooks => true;

    public override bool IsUsedUp => RoomsRemaining <= 0;

    public override bool ShowCounter => !IsUsedUp;

    public override int DisplayAmount => RoomsRemaining;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Rooms", RoomCount)
    ];

    [SavedProperty]
    public int RoomsRemaining
    {
        get => _roomsRemaining;
        set
        {
            AssertMutable();
            _roomsRemaining = value;
            DynamicVars["Rooms"].BaseValue = System.Math.Max(0, _roomsRemaining);
            InvokeDisplayAmountChanged();
            if (IsUsedUp)
                Status = RelicStatus.Disabled;
        }
    }

    public override bool IsAllowedAtNeow(Player player) => true;

    public override async Task BeforeCombatStart()
    {
        if (!TryClaimThisCombat())
            return;

        IReadOnlyList<Creature> enemies = Owner.Creature.CombatState.HittableEnemies;
        if (enemies == null || enemies.Count == 0)
            return;

        Flash();
        VfxCmd.PlayOnCreatureCenters(enemies, "vfx/vfx_bite");

        foreach (Creature enemy in enemies)
            await CreatureCmd.SetCurrentHp(enemy, 1m);

        RoomsRemaining--;
    }

    public override async Task AfterCreatureAddedToCombat(Creature creature)
    {
        if (!IsPayerForCurrentCombat())
            return;

        if (creature == null || creature.Side != CombatSide.Enemy)
            return;

        Flash();
        VfxCmd.PlayOnCreatureCenter(creature, "vfx/vfx_bite");
        await CreatureCmd.SetCurrentHp(creature, 1m);
    }

    private bool TryClaimThisCombat()
    {
        if (IsUsedUp || Owner?.Creature?.CombatState == null || RoomsRemaining <= 0)
            return false;

        var combat = Owner.Creature.CombatState;
        lock (CombatClaimLock)
        {
            if (!ReferenceEquals(_claimedCombat, combat))
            {
                _claimedCombat = combat;
                _claimedPayer = ElectPayer(combat);
            }

            return ReferenceEquals(_claimedPayer, this);
        }
    }

    private bool IsPayerForCurrentCombat()
    {
        if (IsUsedUp || Owner?.Creature?.CombatState == null)
            return false;

        var combat = Owner.Creature.CombatState;
        lock (CombatClaimLock)
        {
            if (!ReferenceEquals(_claimedCombat, combat))
                return false;

            return ReferenceEquals(_claimedPayer, this);
        }
    }

    private static NeowsLamentRelic? ElectPayer(ICombatState combat)
    {
        NeowsLamentRelic? best = null;

        foreach (var relic in EnumerateActiveLaments(combat))
        {
            if (best == null
                || relic.RoomsRemaining < best.RoomsRemaining
                || (relic.RoomsRemaining == best.RoomsRemaining
                    && CompareOwnerId(relic, best) < 0))
            {
                best = relic;
            }
        }

        return best;
    }

    private static IEnumerable<NeowsLamentRelic> EnumerateActiveLaments(ICombatState combat)
    {
        var seen = new HashSet<NeowsLamentRelic>();

        foreach (var player in EnumeratePlayers(combat))
        {
            if (player?.Relics == null)
                continue;

            foreach (var relic in player.Relics)
            {
                if (relic is not NeowsLamentRelic lament)
                    continue;
                if (lament.IsUsedUp || lament.RoomsRemaining <= 0)
                    continue;
                if (!seen.Add(lament))
                    continue;

                yield return lament;
            }
        }
    }

    private static IEnumerable<Player> EnumeratePlayers(ICombatState combat)
    {
        if (combat == null)
            yield break;

        var type = combat.GetType();
        foreach (string name in new[] { "Players", "AllPlayers", "PlayerList" })
        {
            var prop = type.GetProperty(name);
            if (prop?.GetValue(combat) is IEnumerable<Player> players)
            {
                foreach (var player in players)
                    yield return player;
                yield break;
            }
        }

        var creaturesProp = type.GetProperty("Creatures")
                            ?? type.GetProperty("AllCreatures")
                            ?? type.GetProperty("Participants");
        if (creaturesProp?.GetValue(combat) is System.Collections.IEnumerable creatures)
        {
            foreach (var item in creatures)
            {
                if (item is Creature creature && creature.Player != null)
                    yield return creature.Player;
                else if (item is Player player)
                    yield return player;
            }
        }
    }

    private static int CompareOwnerId(NeowsLamentRelic a, NeowsLamentRelic b)
    {
        var idA = a.Owner?.NetId ?? 0;
        var idB = b.Owner?.NetId ?? 0;
        return idA.CompareTo(idB);
    }
}