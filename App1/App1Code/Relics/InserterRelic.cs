using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps; // 若 SavedProperty 在别处，以编译为准

namespace App1.App1Code.Relics;

/// <summary>
/// 机械臂：每 Turns 个自己的回合，获得 1 个充能球栏位。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class InserterRelic : App1Relic
{
    private int _turnsElapsed;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool ShouldReceiveCombatHooks => true;

    // 战斗中显示距离下次触发还剩几回合
    public override bool ShowCounter => CombatManager.Instance.IsInProgress;

    public override int DisplayAmount =>
        DynamicVars["Turns"].IntValue - _turnsElapsed % DynamicVars["Turns"].IntValue;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Turns", 2m)];

    [SavedProperty]
    private int TurnsElapsed
    {
        get => _turnsElapsed;
        set
        {
            AssertMutable();
            _turnsElapsed = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (Owner == null || side != Owner.Creature.Side)
            return;

        TurnsElapsed++;
        int period = DynamicVars["Turns"].IntValue;
        if (TurnsElapsed % period != 0)
            return;

        Flash();
        await OrbCmd.AddSlots(Owner, 1);
    }

    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        // 战斗开始第一回合重置计数
        if (Owner != null
            && side == Owner.Creature.Side
            && combatState.RoundNumber <= 1)
        {
            TurnsElapsed = 0;
        }

        return Task.CompletedTask;
    }
}