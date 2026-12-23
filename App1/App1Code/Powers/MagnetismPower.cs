using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace App1.App1Code.Powers;

/// <summary>
/// 磁力：每回合开始时，获得一张随机无色牌。
/// </summary>
public sealed class MagnetismPower : CustomPowerModel
{
    public override string? CustomBigIconPath =>
        "res://App1/images/powers/magnetism_power.png";
    public override string? CustomPackedIconPath =>
        "res://App1/images/powers/magnetism_power.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;

        Flash();

        int count = (int)Amount;
        var cards = CardFactory.GetDistinctForCombat(
            Owner.Player,
            ModelDb.CardPool<ColorlessCardPool>().GetUnlockedCards(
                Owner.Player.UnlockState,
                Owner.Player.RunState.CardMultiplayerConstraint),
            count,
            Owner.Player.RunState.Rng.CombatCardGeneration);

        foreach (var card in cards)
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner.Player);
    }
}