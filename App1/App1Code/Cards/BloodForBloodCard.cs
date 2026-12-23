using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Models;

namespace App1.App1Code.Cards;

/// <summary>
/// 铁甲战士罕见攻击牌：以血还血
/// 造成 18 点伤害（升级后 22）。费用 4（升级后 3）。
/// 本场战斗中每失去一次生命，费用减少 1。
/// </summary>
[Pool(typeof(IroncladCardPool))]
public sealed class BloodForBloodCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/blood_for_blood_card.png";

    public BloodForBloodCard()
        : base(4, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(18m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    private int _hpLosses;

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (Owner?.Creature == null || target != Owner.Creature)
            return;
        if (result.UnblockedDamage <= 0)
            return;
        if (CombatState == null)
            return;

        _hpLosses++;
        RefreshCost();
        await Task.CompletedTask;
    }
    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card == this)
        {
            _hpLosses = 0;
            RefreshCost();
        }
        return Task.CompletedTask;
    }

    private void RefreshCost()
    {
        // 基础 4，升级后 3，再减本场掉血次数，最低 0
        int baseCost = IsUpgraded ? 3 : 4;
        int cost = Math.Max(0, baseCost - _hpLosses);
        EnergyCost.SetCustomBaseCost(cost); // 或实际的设费方法
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
        RefreshCost();
    }
}