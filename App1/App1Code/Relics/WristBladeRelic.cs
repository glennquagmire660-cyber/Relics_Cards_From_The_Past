using System;
using System.Collections.Generic;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace App1.App1Code.Relics;

/// <summary>
/// 袖箭：0 费牌造成额外伤害。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class WristBladeRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("ExtraDamage", 4m)];

    public override decimal ModifyDamageAdditive(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        // ClassicMode: 需要 flag 8，且不能有 flag 4（多为攻击伤害、排除某些特殊伤害）
        // 若有具名枚举，可改成 props.HasFlag(ValueProp.Move) 等
        if (!props.HasFlag((ValueProp)8) || props.HasFlag((ValueProp)4))
            return 0m;

        if (cardSource == null)
            return 0m;

        if (Owner == null)
            return 0m;

        if (dealer != Owner.Creature && cardSource.Owner != Owner)
            return 0m;

        // 仅费用为 0 的牌
        if (cardSource.EnergyCost.Canonical != 0 )
            return 0m;

        return DynamicVars["ExtraDamage"].BaseValue;
    }
}