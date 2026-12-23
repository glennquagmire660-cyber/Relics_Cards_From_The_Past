using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;

namespace App1.App1Code.Cards;

/// <summary>
/// 铁甲战士稀有能力牌：狂暴
/// 对自己施加 2 层易伤（升级后 1 层），并获得 1 层薪火之源（每回合开始时 +1 费用）。
/// 费用始终为 0。
/// </summary>
[Pool(typeof(IroncladCardPool))]
public sealed class BerserkCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/berserk_card.png";

    public BerserkCard()
        : base(0, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<VulnerablePower>("Vulnerable", 2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<PyrePower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(
            Owner.Creature,
            "PowerUp",
            Owner.Character.PowerUpAnimDelay);

        var vulnerableAmount = DynamicVars["Vulnerable"].BaseValue;

        await PowerCmd.Apply<VulnerablePower>(
            choiceContext,
            Owner.Creature,
            vulnerableAmount,
            Owner.Creature,
            this);

        await PowerCmd.Apply<PyrePower>(
            choiceContext,
            Owner.Creature,
            1m,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Vulnerable"].UpgradeValueBy(-1);
    }
}