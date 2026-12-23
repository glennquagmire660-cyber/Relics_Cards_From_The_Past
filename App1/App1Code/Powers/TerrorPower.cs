using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace App1.App1Code.Powers;

/// <summary>
/// 恐怖：在拥有者的回合开始时，对其施加 1 层易伤。
/// </summary>
public sealed class TerrorPower : CustomPowerModel
{
    public override string? CustomPackedIconPath =>
        "res://App1/images/powers/terror_power.png";

    public override string? CustomBigIconPath =>
        "res://App1/images/powers/terror_power.png";
    
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        // 如果 Power 在玩家身上，则对玩家自己施加易伤（一般不会这样用）
        if (Owner.Player == player)
        {
            Flash();
            await PowerCmd.Apply<VulnerablePower>(
                choiceContext,
                Owner,
                1m,
                Owner,
                null);
            return;
        }
    }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        // 敌人回合开始时，对拥有该 Power 的敌人施加易伤
        if (!participants.Contains(Owner))
            return;

        Flash();
        await PowerCmd.Apply<VulnerablePower>(
            new ThrowingPlayerChoiceContext(),
            Owner,
            1m,
            Owner,
            null);
    }
}