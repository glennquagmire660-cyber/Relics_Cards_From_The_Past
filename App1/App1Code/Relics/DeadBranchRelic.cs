using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
// CardFactory 命名空间以 ILSpy 为准

namespace App1.App1Code.Relics;

/// <summary>
/// 枯木树枝：消耗牌时随机加牌到手牌；虚无消耗延后到回合结束。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class DeadBranchRelic : App1Relic
{
    private int _pendingEtherealTriggers;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool ShouldReceiveCombatHooks => true;

    public override async Task AfterCardExhausted(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool causedByEthereal)
    {
        if (Owner == null || card.Owner != Owner)
            return;

        if (causedByEthereal)
        {
            _pendingEtherealTriggers++;
            return;
        }

        await AddRandomCardToHand();
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (Owner == null || side != Owner.Creature.Side)
            return;
        if (_pendingEtherealTriggers <= 0)
            return;

        int count = _pendingEtherealTriggers;
        _pendingEtherealTriggers = 0;

        for (int i = 0; i < count; i++)
            await AddRandomCardToHand();
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _pendingEtherealTriggers = 0;
        return Task.CompletedTask;
    }

    private async Task AddRandomCardToHand()
    {
        if (Owner == null)
            return;

        var pool = Owner.Character.CardPool.GetUnlockedCards(
            Owner.UnlockState,
            Owner.RunState.CardMultiplayerConstraint);

        var card = CardFactory
            .GetDistinctForCombat(
                Owner,
                pool,
                1,
                Owner.RunState.Rng.CombatCardGeneration)
            .FirstOrDefault();

        if (card == null)
            return;

        Flash();
        // PileType 2 = 手牌
        await CardPileCmd.AddGeneratedCardToCombat(
            card,
            (PileType)2,
            Owner,
            (CardPilePosition)1);
    }
}