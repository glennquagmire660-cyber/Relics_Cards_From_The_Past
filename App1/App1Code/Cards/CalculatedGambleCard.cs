using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace App1.App1Code.Cards;

/// <summary>
/// 静默猎手罕见技能牌：计算下注
/// 弃掉所有手牌，抽取等量的牌。
/// 费用 0。升级前消耗
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class CalculatedGambleCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/calculated_gamble_card.png";

    public CalculatedGambleCard()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var hand = PileType.Hand.GetPile(Owner).Cards;
        int cardsToDraw = hand.Count();

        if (cardsToDraw == 0)
            return;

        await CardCmd.DiscardAndDraw(choiceContext, hand, cardsToDraw);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}