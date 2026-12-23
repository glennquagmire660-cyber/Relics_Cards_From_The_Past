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
using BaseLib.Utils.Attributes;

namespace App1.App1Code.Cards;

/// <summary>
/// 故障机器人稀有技能牌：裂变
/// 激发所有充能球（升级后激发两次）。每有一个，获得 1 点能量并抽 1 张牌。消耗。费用 0。
/// </summary>
[Pool(typeof(DefectCardPool))]
public sealed class FissionCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/fission_card.png";

    public FissionCard()
        : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Evoke),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var queue = Owner.PlayerCombatState?.OrbQueue;
        var orbs = queue?.Orbs;
        int count = orbs?.Count ?? 0;
        if (count <= 0)
            return;

        int times = IsUpgraded ? 2 : 1;
        for (int t = 0; t < times; t++)
        {
            int current = Owner.PlayerCombatState?.OrbQueue?.Orbs.Count ?? 0;
            for (int i = 0; i < current; i++)
                await OrbCmd.EvokeNext(choiceContext, Owner);
        }

        await PlayerCmd.GainEnergy(count, Owner);
        await CardPileCmd.Draw(choiceContext, count, Owner);
    }
}