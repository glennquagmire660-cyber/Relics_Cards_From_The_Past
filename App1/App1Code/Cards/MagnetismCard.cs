using System.Collections.Generic;
using System.Threading.Tasks;
using App1.App1Code.Powers;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using BaseLib.Utils.Attributes;

namespace App1.App1Code.Cards;

/// <summary>
/// 稀有无色能力牌：磁力
/// 每回合开始时，获得一张随机无色牌。费用 2，升级后 1。
/// </summary>
[Pool(typeof(ColorlessCardPool))]
public sealed class MagnetismCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/magnetism_card.png";

    public MagnetismCard()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<MagnetismPower>("Magnetism", 1m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<MagnetismPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<MagnetismPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["Magnetism"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}