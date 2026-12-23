using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Players;

namespace App1.App1Code.Cards;

/// <summary>
/// 铁甲战士稀有技能牌：突破极限
/// 打出时将当前力量翻倍。消耗。费用 1，升级后 0。
/// </summary>
[Pool(typeof(IroncladCardPool))]
public sealed class LimitBreakCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/limit_break_card.png";

    public LimitBreakCard()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {}

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];
    
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var strength = Owner.Creature.Powers
            .OfType<StrengthPower>()
            .FirstOrDefault();

        decimal amount = strength?.Amount ?? 0m;
        if (amount <= 0m)
            return;

        await CreatureCmd.TriggerAnim(
            Owner.Creature,
            "PowerUp",
            Owner.Character.PowerUpAnimDelay);

        await PowerCmd.Apply<StrengthPower>(
            choiceContext,
            Owner.Creature,
            amount,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        // 多人平衡开启：升级不再减费，改为回合结束从消耗堆回到弃牌堆。
        // 关闭：升级去消耗，费用不变。
        if (!App1Config.CardMultiplayerBalance)
            RemoveKeyword(CardKeyword.Exhaust);
    }

    /// <summary>
    /// 多人平衡开启且已升级：回合结束时若在消耗堆，移回弃牌堆。
    /// </summary>
    public override async Task AfterAutoPostPlayPhaseEntered(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (!IsUpgraded || !App1Config.CardMultiplayerBalance)
            return;
        if (player != Owner)
            return;

        CardPile? pile = Pile;
        if (pile == null || pile.Type != PileType.Exhaust)
            return;

        await CardPileCmd.Add(this, PileType.Discard);
    }
}