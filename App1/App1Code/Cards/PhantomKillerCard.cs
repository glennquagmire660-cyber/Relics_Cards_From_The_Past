using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;

namespace App1.App1Code.Cards;

/// <summary>
/// 静默猎手稀有技能牌：幻影杀手
/// 下回合攻击伤害翻倍（直接使用原版 Shadow Step Power）。
/// 费用 1，升级后 0。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class PhantomKillerCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/phantom_killer_card.png";

    public PhantomKillerCard()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ShadowStepPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<ShadowStepPower>(
            choiceContext,
            Owner.Creature,
            1m,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}