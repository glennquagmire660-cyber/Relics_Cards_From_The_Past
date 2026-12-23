using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.CardPools;
using App1.App1Code.Powers;
using BaseLib.Utils;

namespace App1.App1Code.Cards;

/// <summary>
/// 铁甲战士稀有能力牌：残暴
/// 在你的回合开始时，失去 1 点生命，抽 1 张牌。
/// 升级后变为固有。费用始终为 0。
/// </summary>
[Pool(typeof(IroncladCardPool))]
public sealed class BrutalityCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/brutality_card.png";

    public BrutalityCard()
        : base(0, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<BrutalityPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(
            Owner.Creature,
            "PowerUp",
            Owner.Character.PowerUpAnimDelay);

        await PowerCmd.Apply<BrutalityPower>(
            choiceContext,
            Owner.Creature,
            1m,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}