using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils.Attributes;

namespace App1.App1Code.Cards;

/// <summary>
/// 静默猎手稀有攻击牌：玻璃刀刃
/// 造成 8 点伤害两次（升级后 12）。费用 1。
/// 每打出一次，本场战斗中这张牌的伤害下降 2。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class GlassKnifeCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/glass_knife_card.png";

    private decimal _penalty;
    private decimal _baseDamage = 8m;

    public GlassKnifeCard()
        : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(8m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        decimal damage = Math.Max(0m, _baseDamage - _penalty);

        await DamageCmd.Attack(damage)
            .FromCard(this, cardPlay)
            .WithHitCount(2)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        _penalty += 2m;
        RefreshDisplayedDamage();
    }

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card == this)
        {
            _penalty = 0m;
            RefreshDisplayedDamage();
        }
        return Task.CompletedTask;
    }

    private void RefreshDisplayedDamage()
    {
        if (DynamicVars == null)
            return;
        DynamicVars.Damage.BaseValue = Math.Max(0m, _baseDamage - _penalty);
    }

    protected override void OnUpgrade()
    {
        _baseDamage += 4m;
        DynamicVars.Damage.UpgradeValueBy(4m);
        RefreshDisplayedDamage();
    }
}