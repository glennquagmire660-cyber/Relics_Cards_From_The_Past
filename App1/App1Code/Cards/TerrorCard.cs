using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using App1.App1Code.Powers;
using BaseLib.Utils;

namespace App1.App1Code.Cards;

/// <summary>
/// 静默猎手罕见技能牌：恐怖
/// 对一名敌人施加 1 层易伤和 1 层恐怖。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class TerrorCard : CustomCardModel
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/terror_card.png";

    public TerrorCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<TerrorPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 施加 1 层易伤
        await PowerCmd.Apply<VulnerablePower>(
            choiceContext,
            cardPlay.Target,
            1m,
            Owner.Creature,
            this);

        // 施加 1 层恐怖
        await PowerCmd.Apply<TerrorPower>(
            choiceContext,
            cardPlay.Target,
            1m,
            Owner.Creature,
            this);
    }
    
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}