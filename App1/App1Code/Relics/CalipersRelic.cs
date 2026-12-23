using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;

namespace App1.App1Code.Relics;

/// <summary>
/// 卡外钳：回合开始失去至多 BlockLoss 点格挡（非清空）。
/// 有壁垒时不触发。
/// 与原版「坚固钳子」同时存在时，按扣除前格挡值做特殊处理：
///   ≤10：不扣任何格挡；
///   11～25：将格挡设为 10；
///   ≥26：正常扣 15。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class CalipersRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool ShouldReceiveCombatHooks => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("BlockLoss", 15m)];

    internal static bool OwnerHasCalipers(Player player)
    {
        if (player?.Relics == null)
            return false;

        return player.Relics.Any(r => r is CalipersRelic);
    }

    internal static bool OwnerHasSturdyClamp(Player player)
    {
        if (player?.Relics == null)
            return false;

        return player.Relics.Any(IsSturdyClamp);
    }

    internal static bool IsSturdyClamp(RelicModel relic)
    {
        if (relic == null)
            return false;

        var name = relic.GetType().Name;
        return name is "SturdyClamp" or "SturdyClampRelic";
    }

    private bool HasBarricade()
    {
        if (Owner?.Creature == null)
            return false;

        return Owner.Creature.Powers.Any(p => p is BarricadePower);
    }

    public override bool ShouldClearBlock(Creature creature)
    {
        if (Owner == null || creature != Owner.Creature)
            return base.ShouldClearBlock(creature);

        if (HasBarricade())
            return base.ShouldClearBlock(creature);

        return false;
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (Owner == null || side != Owner.Creature.Side)
            return;

        if (HasBarricade())
            return;

        // 开战格挡（锚）应先挡住第一轮攻击，第 1 回合开始不扣
        if (Owner.PlayerCombatState?.TurnNumber <= 1)
            return;

        int block = Owner.Creature.Block;
        if (block <= 0)
            return;

        bool hasSturdyClamp = OwnerHasSturdyClamp(Owner);

        if (hasSturdyClamp)
        {
            // 与坚固钳子同时持有时的特殊适配
            if (block <= 10)
            {
                // 不扣任何格挡，全部保留
                return;
            }

            if (block <= 25)
            {
                // 将格挡直接设为 10
                Flash();
                int toLose = block - 10;
                if (toLose > 0)
                {
                    await CreatureCmd.LoseBlock(
                        choiceContext,
                        Owner.Creature,
                        toLose,
                        Owner.Creature);
                }
                return;
            }

            // block >= 26：正常扣 15
        }

        // 正常外卡钳逻辑（无坚固钳子，或格挡 >= 26）
        decimal loss = Math.Min(block, DynamicVars["BlockLoss"].BaseValue);
        if (loss <= 0m)
            return;

        Flash();
        await CreatureCmd.LoseBlock(
            choiceContext,
            Owner.Creature,
            loss,
            Owner.Creature);
    }
}

[HarmonyPatch]
public static class DisableSturdyClampWhenCalipersPresent
{
    private static bool ShouldDisable(RelicModel relic)
    {
        if (!CalipersRelic.IsSturdyClamp(relic))
            return false;

        return CalipersRelic.OwnerHasCalipers(relic.Owner);
    }

    [HarmonyPatch(typeof(SturdyClamp), nameof(SturdyClamp.ShouldClearBlock))]
    [HarmonyPrefix]
    public static bool SkipClampShouldClearBlock(SturdyClamp __instance, ref bool __result)
    {
        if (!ShouldDisable(__instance))
            return true;

        __result = true;
        return false;
    }

    [HarmonyPatch(typeof(SturdyClamp), nameof(SturdyClamp.AfterPreventingBlockClear))]
    [HarmonyPrefix]
    public static bool SkipClampAfterPreventingBlockClear(SturdyClamp __instance)
    {
        return !ShouldDisable(__instance);
    }
}