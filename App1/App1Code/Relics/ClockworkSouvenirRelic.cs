using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace App1.App1Code.Relics;

/// <summary>
/// 齿轮工艺品：战斗开始时获得人工制品。商店遗物。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class ClockworkSouvenirRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    public override bool ShouldReceiveCombatHooks => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Artifact", 1m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ArtifactPower>(null)];

    public override async Task BeforeCombatStart()
    {
        if (Owner == null)
            return;

        Flash();
        await PowerCmd.Apply<ArtifactPower>(
            new ThrowingPlayerChoiceContext(),
            Owner.Creature,
            DynamicVars["Artifact"].BaseValue,
            Owner.Creature,
            null,
            false);
    }
}