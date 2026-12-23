using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace App1.App1Code.Relics;

/// <summary>
/// 符文立方体：受到未被格挡的伤害时抽 Cards 张牌。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class RunicCubeRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool ShouldReceiveCombatHooks => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(1)];

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (!CombatManager.Instance.IsInProgress)
            return;
        if (Owner == null || target != Owner.Creature)
            return;
        if (result.UnblockedDamage <= 0)
            return;

        Flash();
        int draws = DynamicVars.Cards.IntValue;
        for (int i = 0; i < draws; i++)
            await CardPileCmd.Draw(choiceContext, Owner);
    }
}