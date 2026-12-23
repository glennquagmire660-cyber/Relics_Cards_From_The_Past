using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace App1.App1Code.Powers;

public sealed class EvolvePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override string? CustomPackedIconPath =>
        "res://App1/images/powers/evolve_power.png";

    public override string? CustomBigIconPath =>
        "res://App1/images/powers/evolve_power.png";

    // 改为可叠加
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardDrawn(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        if (card.Owner?.Creature != Owner)
            return;
        if (!IsStatusOrCurse(card))
            return;

        Flash();
        // 抽牌数量等于层数
        await CardPileCmd.Draw(choiceContext, Amount, Owner.Player);
    }

    private static bool IsStatusOrCurse(CardModel card)
    {
        return card.Type == CardType.Status
               || card.Type == CardType.Curse
               || (int)card.Type == 4
               || (int)card.Type == 5;
    }
}