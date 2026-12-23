using System;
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
using BaseLib.Utils.Attributes;

namespace App1.App1Code.Cards;

/// <summary>
/// 铁甲战士罕见技能牌：缴械
/// 使敌人失去 2 点力量（升级后 3）。消耗。费用 1。
/// 减力量用绝对值设置，不传负增量，避免多人分歧。
/// </summary>
[Pool(typeof(IroncladCardPool))]
public sealed class DisarmCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/disarm_card.png";

    public DisarmCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<StrengthPower>("Strength", 2m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        decimal loss = DynamicVars["Strength"].BaseValue;
        var strength = cardPlay.Target.GetPower<StrengthPower>();
        decimal current = strength?.Amount ?? 0m;
        decimal target = current - loss;

        // 先移除再按目标绝对值施加，两边计算结果一致
        if (strength != null)
            await PowerCmd.Remove<StrengthPower>(cardPlay.Target);

        if (target != 0m)
        {
            await PowerCmd.Apply<StrengthPower>(
                choiceContext,
                cardPlay.Target,
                target,
                Owner.Creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Strength"].UpgradeValueBy(1m);
    }
}