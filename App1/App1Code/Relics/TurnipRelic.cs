using System.Collections.Generic;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace App1.App1Code.Relics;

/// <summary>
/// 萝卜：免疫脆弱。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class TurnipRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<FrailPower>(null)];

    public override bool TryModifyPowerAmountReceived(
        PowerModel canonicalPower,
        Creature target,
        decimal amount,
        Creature? applier,
        out decimal modifiedAmount)
    {
        if (Owner != null
            && target == Owner.Creature
            && amount > 0m
            && canonicalPower is FrailPower)
        {
            modifiedAmount = 0m;
            Flash();
            return true;
        }

        modifiedAmount = amount;
        return false;
    }
}