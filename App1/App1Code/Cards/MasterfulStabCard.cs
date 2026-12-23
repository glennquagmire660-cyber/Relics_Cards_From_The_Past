using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils.Attributes;

namespace App1.App1Code.Cards;

/// <summary>
/// 静默猎手罕见攻击牌：精巧刺击
/// 造成 12 点伤害（升级后 16）。费用 0。
/// 本场战斗中每失去一次生命，费用增加 1。
/// 用计数器记掉血次数，进战斗重置，避免开局不同步。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class MasterfulStabCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/masterful_stab_card.png";

    private int _hpLosses;
    private int _applied;

    public MasterfulStabCard()
        : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(12m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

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
            _applied = 0;
            RefreshCost();
        }
        return Task.CompletedTask;
    }

    private void RefreshCost()
    {
        int delta = _hpLosses - _applied;
        if (delta == 0)
            return;
        EnergyCost.AddThisCombat(delta);
        _applied = _hpLosses;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
    
    
}