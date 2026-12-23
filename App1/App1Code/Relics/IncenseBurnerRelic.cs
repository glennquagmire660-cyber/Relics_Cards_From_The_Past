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
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace App1.App1Code.Relics;

/// <summary>
/// 香炉：初始计数 0；己方回合开始时 +1；达到 Turns 时获得 Amount 层无实体，并将计数重置为 0。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class IncenseBurnerRelic : App1Relic
{
    private int _turnsElapsed;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool ShouldReceiveCombatHooks => true;

    // 跨战斗也显示当前计数，方便卡回合
    public override bool ShowCounter => true;

    // 从 0 往上加，触发后立刻回到 0，所以界面上是 0/1/2/3/4/5
    public override int DisplayAmount => TurnsElapsed;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Turns", 6m),
        new DynamicVar("Amount", 1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<IntangiblePower>(null)];

    [SavedProperty]
    public int TurnsElapsed
    {
        get => _turnsElapsed;
        set
        {
            AssertMutable();
            _turnsElapsed = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (Owner == null || side != Owner.Creature.Side)
            return;

        TurnsElapsed++;

        if (TurnsElapsed < DynamicVars["Turns"].IntValue)
            return;

        Flash();
        TurnsElapsed = 0;

        await PowerCmd.Apply<IntangiblePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["Amount"].BaseValue,
            Owner.Creature,
            null,
            false);
    }
}