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
/// 铁甲战士罕见能力牌：金属化
/// 获得 3 层金属化（升级后 4）。费用 1。
/// </summary>
[Pool(typeof(IroncladCardPool))]
public sealed class MetallicizeCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/metallicize_card.png";

    public MetallicizeCard()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<MetallicizePower>("Metallicize", 3m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<MetallicizePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<MetallicizePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["Metallicize"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Metallicize"].UpgradeValueBy(1m);
    }
}