using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Rooms;

namespace App1.App1Code.Powers;

public sealed class SelfRepairPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string? CustomPackedIconPath =>
        "res://App1/images/powers/self_repair_power.png";

    public override string? CustomBigIconPath =>
        "res://App1/images/powers/self_repair_power.png";

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (Owner == null || Amount <= 0m)
            return;

        Flash();
        await CreatureCmd.Heal(Owner, Amount);
    }
}