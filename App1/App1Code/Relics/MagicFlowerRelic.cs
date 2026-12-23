using System;
using System.Collections.Generic;
using BaseLib.Hooks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;

namespace App1.App1Code.Relics;

/// <summary>
/// 魔法花：战斗中的恢复效果提升50%
/// </summary>
[Pool(typeof(IroncladRelicPool))]
public class MagicFlowerRelic : App1Relic, IHealAmountModifier
{
    public const decimal HealMultiplier = 1.5m;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool ShouldReceiveCombatHooks => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Percent", 50m)];
    
    protected override bool IsAllowedInternal(IRunState runState)
    {
        return IsIroncladRun(runState);
    }
    
    public decimal ModifyHealAdditive(Creature creature, decimal amount) => 0m;

    public decimal ModifyHealMultiplicative(Creature creature, decimal amount)
    {
        if (!ShouldBoost(creature, amount))
            return 1m;

        Flash();
        return HealMultiplier;
    }

    private bool ShouldBoost(Creature target, decimal amount)
    {
        if (Owner == null || target != Owner.Creature)
            return false;
        if (amount <= 0m)
            return false;

        return Owner.Creature.CombatState != null
               || Owner.PlayerCombatState != null;
    }

    private static decimal RoundHeal(decimal value)
    {
        return Math.Round(value, MidpointRounding.AwayFromZero);
    }

    private static bool IsIroncladRun(IRunState runState)
    {
        if (runState?.Players == null)
            return false;

        foreach (var player in runState.Players)
        {
            var model = player.Character;
            if (model == null)
                continue;

            string name = model.GetType().Name;
            string id = model.Id.ToString();
            if (name.Contains("Ironclad", StringComparison.OrdinalIgnoreCase)
                || id.Contains("IRONCLAD", StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}