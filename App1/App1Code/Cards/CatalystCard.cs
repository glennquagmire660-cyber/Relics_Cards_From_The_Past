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
/// 静默猎手罕见技能牌：催化剂
/// 将目标的中毒层数变为 2 倍（升级后 3 倍）。费用 1。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class CatalystCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/catalyst_card.png";

    public CatalystCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<PoisonPower>(),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Multiplier", 2m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        var poison = cardPlay.Target.GetPower<PoisonPower>();
        if (poison == null || poison.Amount <= 0m)
            return;

        // 变成 N 倍 = 再施加 (N-1) 倍当前层数
        decimal mult = DynamicVars["Multiplier"].BaseValue;
        decimal toApply = poison.Amount * (mult - 1m);
        if (toApply <= 0m)
            return;

        await PowerCmd.Apply<PoisonPower>(
            choiceContext,
            cardPlay.Target,
            toApply,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Multiplier"].UpgradeValueBy(1m);
    }
}