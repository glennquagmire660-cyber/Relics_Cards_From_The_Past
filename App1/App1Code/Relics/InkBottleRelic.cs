using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace App1.App1Code.Relics;

/// <summary>
/// 墨水瓶：每打出 Cards 张牌，抽 Draw 张牌。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class InkBottleRelic : App1Relic
{
    private bool _isActivating;
    private int _cardsPlayed;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override bool ShouldReceiveCombatHooks => true;

    public override bool ShowCounter => true;

    public override int DisplayAmount
    {
        get
        {
            if (IsActivating)
                return DynamicVars.Cards.IntValue;
            return CardsPlayed % DynamicVars.Cards.IntValue;
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(10),
        new DynamicVar("Draw", 1m)
    ];

    private bool IsActivating
    {
        get => _isActivating;
        set
        {
            AssertMutable();
            _isActivating = value;
            InvokeDisplayAmountChanged();
        }
    }

    [SavedProperty]
    public int CardsPlayed
    {
        get => _cardsPlayed;
        set
        {
            AssertMutable();
            _cardsPlayed = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (Owner == null || cardPlay.Card.Owner != Owner)
            return;

        CardsPlayed++;
        int threshold = DynamicVars.Cards.IntValue;
        if (CardsPlayed % threshold != 0)
            return;

        TaskHelper.RunSafely(DoActivateVisuals());
        await CardPileCmd.Draw(
            choiceContext,
            DynamicVars["Draw"].BaseValue,
            Owner,
            false);
    }

    private async Task DoActivateVisuals()
    {
        IsActivating = true;
        Flash();
        await Cmd.Wait(1f, false);
        IsActivating = false;
    }
}