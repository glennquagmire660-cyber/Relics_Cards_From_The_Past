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
using MegaCrit.Sts2.Core.Models.Cards;

namespace App1.App1Code.Cards;

/// <summary>
/// 静默猎手普通技能牌：刀刃之舞
/// 向手牌添加 3 张小刀（升级后 4 张）。
/// 费用 1。移除原版消耗关键词。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class BladeDanceCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/blade_dance_card.png";

    public BladeDanceCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(3)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<Shiv>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        for (int i = 0; i < DynamicVars.Cards.IntValue; i++)
        {
            await Shiv.CreateInHand(Owner, CombatState);
            await Cmd.Wait(0.1f);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1m);
    }
}