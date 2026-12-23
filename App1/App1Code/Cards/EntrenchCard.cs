using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace App1.App1Code.Cards;

/// <summary>
/// 铁甲战士罕见技能牌：巩固
/// 获得等同于当前格挡值的格挡。升级后费用减 1。
/// </summary>
[Pool(typeof(IroncladCardPool))]
public sealed class EntrenchCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/entrench_card.png";

    public override bool GainsBlock => true;

    public EntrenchCard()
        : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(
            Owner.Creature,
            Owner.Creature.Block,
            ValueProp.Unpowered | ValueProp.Move,
            cardPlay);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}