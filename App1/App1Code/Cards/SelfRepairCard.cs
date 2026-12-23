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

namespace App1.App1Code.Cards;

[Pool(typeof(DefectCardPool))]
public sealed class SelfRepairCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/self_repair_card.png";
    
    public SelfRepairCard()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<SelfRepairPower>(7m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<SelfRepairPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(
            Owner.Creature,
            "PowerUp",
            Owner.Character.PowerUpAnimDelay);

        await PowerCmd.Apply<SelfRepairPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["SelfRepairPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["SelfRepairPower"].UpgradeValueBy(3m);
    }
}