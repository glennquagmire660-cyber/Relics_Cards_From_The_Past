using System;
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
using MegaCrit.Sts2.Core.Models.Powers;
using BaseLib.Utils.Attributes;

namespace App1.App1Code.Cards;

/// <summary>
/// 静默猎手稀有技能牌：尸爆术
/// 施加 6 层中毒（升级后 9），并给予尸爆。费用 2。
/// 仅当 CardMultiplayerBalance 为 false 时进入掉落池。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class CorpseExplosionCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/corpse_explosion_card.png";
    
    public override CardMultiplayerConstraint MultiplayerConstraint =>
        App1Config.CardMultiplayerBalance
            ? CardMultiplayerConstraint.SingleplayerOnly
            : CardMultiplayerConstraint.None;
    
    public CorpseExplosionCard()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<PoisonPower>("Poison", 6m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<PoisonPower>(),
        HoverTipFactory.FromPower<CorpseExplosionPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await PowerCmd.Apply<PoisonPower>(
            choiceContext,
            cardPlay.Target,
            DynamicVars["Poison"].BaseValue,
            Owner.Creature,
            this);

        await PowerCmd.Apply<CorpseExplosionPower>(
            choiceContext,
            cardPlay.Target,
            1m,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Poison"].UpgradeValueBy(3m);
    }
}