using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.CardPools;
using BaseLib.Utils.Attributes;

namespace App1.App1Code.Cards;

/// <summary>
/// 静默猎手罕见技能牌：部署
/// 选择手牌中的一张牌放到抽牌堆顶部，并将其费用变为 0，直到被打出一次。
/// 直接标记到卡牌上，可同时部署多张。费用 1，升级后 0。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class SetupCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/setup_card.png";

    public SetupCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var prefs = new CardSelectorPrefs(
            new LocString("cards", "SETUP.selection_prompt"),
            1);

        var selected = (await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            prefs,
            null,
            this)).FirstOrDefault();

        if (selected == null)
            return;

        await CardPileCmd.Add(selected, PileType.Draw, CardPilePosition.Top);

        // 直接把费用减到 0，直到打出一次。X 费用不处理。
        if (!selected.EnergyCost.CostsX)
            selected.EnergyCost.AddUntilPlayed(-selected.EnergyCost.Canonical);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}