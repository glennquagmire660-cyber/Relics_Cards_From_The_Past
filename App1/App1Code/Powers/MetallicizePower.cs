using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace App1.App1Code.Powers;

/// <summary>
/// 金属化：回合结束时获得等同于层数的格挡。
/// </summary>
public sealed class MetallicizePower : CustomPowerModel
{
    public override string? CustomBigIconPath =>
        "res://App1/images/powers/metallicize_power.png";
    public override string? CustomPackedIconPath =>
        "res://App1/images/powers/metallicize_power.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (Owner?.Player == null)
            return;
        if (side != Owner.Side)
            return;
        if (Amount <= 0m)
            return;

        Flash();

        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Move, null);
    }
}