using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards; // Wound 所在命名空间以 ILSpy 为准
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace App1.App1Code.Relics;

/// <summary>
/// 痛楚印记：+1 费用；战斗开始时将 Wounds 张伤口加入抽牌堆。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class MarkOfPainRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool ShouldReceiveCombatHooks => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(1),
        new DynamicVar("Wounds", 2m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.ForEnergy(this),
        HoverTipFactory.FromCard<Wound>(false)
    ];

    public override decimal ModifyMaxEnergy(Player player, decimal amount)
    {
        if (player != Owner)
            return amount;
        return amount + DynamicVars.Energy.IntValue;
    }

    public override async Task BeforeHandDraw(
        Player player,
        PlayerChoiceContext choiceContext,
        ICombatState combatState)
    {
        if (player != Owner)
            return;
        if (Owner.PlayerCombatState?.TurnNumber != 1)
            return;

        Flash();

        int woundCount = DynamicVars["Wounds"].IntValue;
        var wounds = new List<CardModel>(woundCount);
        for (int i = 0; i < woundCount; i++)
            wounds.Add(combatState.CreateCard<Wound>(Owner));

        CardCmd.PreviewCardPileAdd(
            await CardPileCmd.AddGeneratedCardsToCombat(
                wounds,
                PileType.Draw,
                Owner,
                CardPilePosition.Random));

        await Cmd.Wait(3f);
    }
}