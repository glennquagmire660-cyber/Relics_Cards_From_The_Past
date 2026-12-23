using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace App1.App1Code.Relics;

/// <summary>
/// 玩具扑翼飞机：使用药水时回复生命。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class ToyOrnithopterRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Heal", 5m)];

    public override async Task AfterPotionUsed(PotionModel potion, Creature? target)
    {
        if (Owner == null || potion.Owner != Owner)
            return;

        Flash();
        await CreatureCmd.Heal(
            Owner.Creature,
            DynamicVars["Heal"].BaseValue,
            true);
    }
}