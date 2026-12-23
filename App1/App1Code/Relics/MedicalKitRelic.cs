using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace App1.App1Code.Relics;

/// <summary>
/// 医疗包：状态牌可打出并消耗。商店专属。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class MedicalKitRelic : App1Relic
{
    /// <summary>商店品质 → 原版商店遗物池逻辑。</summary>
    public override RelicRarity Rarity => RelicRarity.Shop;

    public override bool ShouldReceiveCombatHooks => true;

    private static bool IsStatus(CardModel card) =>
        (int)card.Type == 4; // 有 CardType.Status 则改用枚举

    public override bool ShouldPlay(CardModel card, AutoPlayType autoPlayType)
    {
        if (card.Owner == Owner && IsStatus(card))
            return true;
        return base.ShouldPlay(card, autoPlayType);
    }

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        TryEnableMedicalKitCard(card);
        return Task.CompletedTask;
    }

    public override Task AfterCardDrawn(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        TryEnableMedicalKitCard(card);
        return Task.CompletedTask;
    }

    public override Task AfterCardChangedPiles(
        CardModel card,
        PileType oldPileType,
        AbstractModel? source)
    {
        TryEnableMedicalKitCard(card);
        return Task.CompletedTask;
    }

    public override CardLocation ModifyCardPlayResultLocation(
        CardModel card,
        bool isAutoPlay,
        ResourceInfo resources,
        CardLocation cardLocation)
    {
        if (card.Owner == Owner && IsStatus(card))
        {
            // PileType 4 = 消耗
            cardLocation.pileType = (PileType)4;
            return cardLocation;
        }
        return cardLocation;
    }

    private void TryEnableMedicalKitCard(CardModel card)
    {
        if (card.Owner != Owner || !IsStatus(card))
            return;

        var pile = card.Pile;
        // 2 = 手牌；Keyword 4 = 无法打出
        if (pile == null || (int)pile.Type != 2)
            return;
        if (!card.Keywords.Contains((CardKeyword)4))
            return;

        card.RemoveKeyword((CardKeyword)4);
    }
}