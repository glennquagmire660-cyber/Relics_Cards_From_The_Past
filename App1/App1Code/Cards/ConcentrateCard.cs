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
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace App1.App1Code.Cards;

/// <summary>
/// 静默猎手罕见技能牌：全神贯注
/// 丢弃 3 张牌（升级后 2 张），获得 2 点能量。
/// 费用始终为 0。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class ConcentrateCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/concentrate_card.png";

    public ConcentrateCard()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Discard", 3)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int discardCount = DynamicVars["Discard"].IntValue;

        var prefs = new CardSelectorPrefs(
            new LocString("cards", "CONCENTRATE.selection_prompt"),
            discardCount,
            discardCount);

        var selected = await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            prefs,
            null,
            this);

        foreach (var card in selected)
        {
            await CardCmd.Discard(choiceContext, card);
        }

        // 获得 2 点能量
        await PlayerCmd.GainEnergy(2, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Discard"].UpgradeValueBy(-1);
    }
}