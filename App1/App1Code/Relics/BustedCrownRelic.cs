using System;
using System.Collections.Generic;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;

namespace App1.App1Code.Relics;

/// <summary>
/// 破碎金冠：+1 费用；卡牌奖励基础选项 3→1。
/// 不裁剪问号牌 / 吃不完的糖事后追加的选项。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class BustedCrownRelic : App1Relic
{
    public const int RemovedChoices = 2;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(1),
        new DynamicVar("CardChoices", 1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.ForEnergy(this)];

    public override decimal ModifyMaxEnergy(Player player, decimal amount)
    {
        if (player != Owner)
            return amount;
        return amount + 1m;
    }

    internal static bool ShouldReduceCombatCardReward(Player player, CardCreationOptions creationOptions)
    {
        if (player?.Relics == null)
            return false;

        bool hasCrown = false;
        foreach (var relic in player.Relics)
        {
            if (relic is BustedCrownRelic)
            {
                hasCrown = true;
                break;
            }
        }

        if (!hasCrown)
            return false;

        return (int)creationOptions.Source == 1;
    }
}

[HarmonyPatch(typeof(CardFactory), nameof(CardFactory.CreateForReward),
    typeof(Player), typeof(int), typeof(CardCreationOptions))]
public static class BustedCrownCardRewardPatch
{
    public static void Prefix(Player player, ref int cardCount, CardCreationOptions options)
    {
        if (!BustedCrownRelic.ShouldReduceCombatCardReward(player, options))
            return;

        cardCount = Math.Max(1, cardCount - BustedCrownRelic.RemovedChoices);
    }
}