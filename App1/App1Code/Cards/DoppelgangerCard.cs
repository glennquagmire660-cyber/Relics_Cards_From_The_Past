using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App1.App1Code;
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
/// 静默猎手稀有技能牌：双重存在
/// 费用 X。下回合多抽 X 张牌，获得 X 点能量（升级后 X+1）。消耗。
/// 多人平衡开启且当前为多人时，升级效果改为所有人获得。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class DoppelgangerCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/doppelganger_card.png";

    protected override bool HasEnergyCostX => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust];

    public DoppelgangerCard()
        : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(0),
        new EnergyVar(0)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<DrawCardsNextTurnPower>(),
        HoverTipFactory.FromPower<EnergyNextTurnPower>(),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int amount = ResolveEnergyXValue();
        if (IsUpgraded)
            amount++;
        if (amount <= 0)
            return;

        bool affectAll = IsUpgraded
            && App1Config.CardMultiplayerBalance
            && IsMultiplayer();

        var targets = affectAll
            ? Owner.RunState.Players.Select(p => p.Creature).Where(c => c != null).ToList()
            : new List<MegaCrit.Sts2.Core.Entities.Creatures.Creature> { Owner.Creature };

        foreach (var target in targets)
        {
            await PowerCmd.Apply<DrawCardsNextTurnPower>(
                choiceContext, target, amount, Owner.Creature, this);
            await PowerCmd.Apply<EnergyNextTurnPower>(
                choiceContext, target, amount, Owner.Creature, this);
        }
    }

    private bool IsMultiplayer()
    {
        return Owner?.RunState?.Players != null && Owner.RunState.Players.Count > 1;
    }

    protected override void OnUpgrade()
    {
    }
}