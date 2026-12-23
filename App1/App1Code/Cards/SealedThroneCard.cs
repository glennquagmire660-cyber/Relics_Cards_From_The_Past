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

[Pool(typeof(RegentCardPool))]
public sealed class SealedThroneCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/the_sealed_throne_card.png";
    
    public SealedThroneCard()
        : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }
    
    public override int CanonicalStarCost => 4;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<TheSealedThronePower>(1m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<TheSealedThronePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(
            Owner.Creature,
            "PowerUp",
            Owner.Character.PowerUpAnimDelay);

        await PowerCmd.Apply<TheSealedThronePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["TheSealedThronePower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}