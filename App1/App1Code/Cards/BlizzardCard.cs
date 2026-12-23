using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat.History.Entries;

namespace App1.App1Code.Cards;

/// <summary>
/// 故障机器人罕见攻击牌：暴雪
/// 造成等同于本场战斗生成过的冰霜充能球数量 2 倍（升级后 3 倍）的伤害。费用 1。
/// </summary>
[Pool(typeof(DefectCardPool))]
public sealed class BlizzardCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/blizzard_card.png";

    public BlizzardCard()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(0m, ValueProp.Move),
        new DynamicVar("Multiplier", 2m),
        new CalculationBaseVar(0m),
        new CalculationExtraVar(1m),
        new CalculatedVar("CalculatedFrost").WithMultiplier(
            (card, _) => CombatManager.Instance.History.Entries
                .OfType<OrbChanneledEntry>()
                .Count(e => e.Actor.Player == card.Owner && e.Orb is FrostOrb))
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Channeling),
        HoverTipFactory.FromOrb<FrostOrb>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int frost = (int)((CalculatedVar)DynamicVars["CalculatedFrost"]).Calculate(null);
        decimal damage = frost * DynamicVars["Multiplier"].BaseValue;

        await DamageCmd.Attack(damage)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Multiplier"].UpgradeValueBy(1m);
    }
}