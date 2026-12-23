using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace App1.App1Code.Relics;

/// <summary>
/// 蓝蜡烛：诅咒可被打出；打出后消耗并受到 1 点伤害。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class BlueCandleRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override bool ShouldReceiveCombatHooks => true;

    private static bool IsCurse(CardModel card) =>
        (int)card.Type == 5; // 有 CardType.Curse 则改用枚举

    public override bool ShouldPlay(CardModel card, AutoPlayType autoPlayType)
    {
        if (card.Owner == Owner && IsCurse(card))
            return true;

        return base.ShouldPlay(card, autoPlayType);
    }

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        TryEnableBlueCandleCard(card);
        return Task.CompletedTask;
    }

    public override Task AfterCardDrawn(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        TryEnableBlueCandleCard(card);
        return Task.CompletedTask;
    }

    public override Task AfterCardChangedPiles(
        CardModel card,
        PileType oldPileType,
        AbstractModel? source)
    {
        TryEnableBlueCandleCard(card);
        return Task.CompletedTask;
    }

    public override CardLocation ModifyCardPlayResultLocation(
        CardModel card,
        bool isAutoPlay,
        ResourceInfo resources,
        CardLocation cardLocation)
    {
        if (card.Owner == Owner && IsCurse(card))
        {
            // PileType 4 = 消耗堆
            cardLocation.pileType = (PileType)4;
            return cardLocation;
        }

        return cardLocation;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (Owner == null || cardPlay.Card.Owner != Owner)
            return;
        if (!IsCurse(cardPlay.Card))
            return;

        Flash();
        await CreatureCmd.Damage(
            choiceContext,
            Owner.Creature,
            1m,
            (ValueProp)6,
            null,
            null,
            null);
    }

    private void TryEnableBlueCandleCard(CardModel card)
    {
        if (card.Owner != Owner || !IsCurse(card))
            return;

        var pile = card.Pile;
        // pile.Type == 2：手牌；Keyword 4：无法打出
        if (pile == null || (int)pile.Type != 2)
            return;
        if (!card.Keywords.Contains((CardKeyword)4))
            return;

        card.RemoveKeyword((CardKeyword)4);
    }
}