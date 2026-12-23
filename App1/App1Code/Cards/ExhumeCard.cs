using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace App1.App1Code.Cards;

/// <summary>
/// 铁甲战士稀有技能牌：发掘
/// 从消耗牌堆中选择一张牌放入手牌。消耗。费用1。
/// 不能以另一张发掘作为目标。
/// 升级后费用减1。
/// </summary>
[Pool(typeof(IroncladCardPool))]
public class ExhumeCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/exhume_card.png";
    public ExhumeCard() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var exhaustPile = PileType.Exhaust.GetPile(Owner);
        if (exhaustPile?.Cards.Count == 0)
            return;

        // 不能选择另一张发掘
        var selectableCards = exhaustPile!.Cards
            .Where(c => c.GetType() != typeof(ExhumeCard))
            .ToList();

        if (selectableCards.Count == 0)
            return;

        var prefs = new CardSelectorPrefs(
            new LocString("cards", "EXCAVATE.selection_prompt"),
            1);

        var selected = (await CardSelectCmd.FromSimpleGrid(
            choiceContext,
            selectableCards,
            Owner,
            prefs)).FirstOrDefault();

        if (selected != null)
        {
            await CardPileCmd.Add(selected, PileType.Hand);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}