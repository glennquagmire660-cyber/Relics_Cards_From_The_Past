using System;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace App1.App1Code.Relics;

/// <summary>
/// 鸟居：1～5 的攻击伤害变为 1。
/// 0 及以下伤害保持不变（避免虚弱把伤害打成 0 后又被鸟居抬回 1）。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class ToriiRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override decimal ModifyHpLostAfterOsty(
        Creature target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        DamagePreviewTiming timing)
    {
        if (Owner == null || target != Owner.Creature)
            return amount;

        if (!props.HasFlag((ValueProp)8))
            return amount;
        
        if (amount < 1m)
            return amount;

        if (amount > 5m)
            return amount;

        Flash();
        return 1m;
    }
}