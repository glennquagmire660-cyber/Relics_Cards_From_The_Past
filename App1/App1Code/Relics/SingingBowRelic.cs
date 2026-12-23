using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.CardRewardAlternatives;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.Rewards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rewards;

namespace App1.App1Code.Relics;

/// <summary>
/// 颂钵：卡牌奖励可改为获得最大生命。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class SingingBowlRelic : App1Relic
{
    public const string GainMaxHpAlternativeKey = "GAIN_MAX_HP";

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override bool TryModifyCardRewardAlternatives(
        Player player,
        CardReward cardReward,
        List<CardRewardAlternative> alternatives)
    {
        if (player != Owner)
            return false;

        // 引擎硬上限
        if (alternatives.Count >= 2)
            return false;

        // 已有佩尔之翼则不再添加（类型名用 ILSpy 核对）
        if (player.Relics.Any(r => r.GetType().Name is "PaelsWing" or "PaelWing" or "PaelsWingRelic"))
            return false;

        alternatives.Add(new CardRewardAlternative(
            GainMaxHpAlternativeKey,
            async () =>
            {
                Flash();
                await CreatureCmd.GainMaxHp(player.Creature, 2m);
            },
            (PostAlternateCardRewardAction)2));

        return true;
    }
}