using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;

namespace App1.App1Code.Cards;

/// <summary>
/// 铁甲战士普通攻击牌：重刃
/// 造成 14 点伤害。力量对这张牌的伤害增幅为 3 倍（升级后 5 倍）。
/// 描述：造成14+（力量）点伤害，额外造成当前力量的2（4）倍伤害（数值）。
/// </summary>
[Pool(typeof(IroncladCardPool))]
public sealed class HeavyBladeCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/heavy_blade_card.png";

    public HeavyBladeCard()
        : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(14m, ValueProp.Move),
        new DynamicVar("ExtraMult", 2m),
        new DynamicVar("ExtraDamage", 0m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StrengthPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        RefreshExtraDamage();

        decimal strength = CurrentStrength();
        decimal extra = strength * DynamicVars["ExtraMult"].BaseValue;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + extra)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithAttackerAnim(
                Ironclad.GetHeavyAnimIfApplicable(Owner.Character),
                Ironclad.GetHeavyAttackDelayIfApplicable(Owner.Character))
            .WithHitFx("vfx/vfx_heavy_blunt", null, "heavy_attack.mp3")
            .WithHitVfxSpawnedAtBase()
            .Execute(choiceContext);
    }

    private decimal CurrentStrength()
    {
        if (Owner?.Creature == null)
            return 0m;
        return Owner.Creature.Powers
            .OfType<StrengthPower>()
            .FirstOrDefault()?.Amount ?? 0m;
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars["ExtraMult"].UpgradeValueBy(2m);
    }
    
// 进战斗时刷一次，避免描述一直是 0
    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card == this)
            RefreshExtraDamage();
        return Task.CompletedTask;
    }

// 力量数值变化时刷新
    public override Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (power is StrengthPower && power.Owner == Owner?.Creature)
            RefreshExtraDamage();
        return Task.CompletedTask;
    }

    private void RefreshExtraDamage()
    {
        if (DynamicVars == null)
            return;
        DynamicVars["ExtraDamage"].BaseValue =
            CurrentStrength() * DynamicVars["ExtraMult"].BaseValue;
    }
}