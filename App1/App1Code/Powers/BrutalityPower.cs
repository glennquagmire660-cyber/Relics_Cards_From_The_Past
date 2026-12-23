using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace App1.App1Code.Powers;

/// <summary>
/// 残暴：在你的回合开始时，失去 1 点生命并抽 1 张牌（可叠加）。
/// </summary>
public sealed class BrutalityPower : CustomPowerModel
{
    public override string? CustomBigIconPath =>
        "res://App1/images/powers/brutality_power.png";
    public override string? CustomPackedIconPath =>
        "res://App1/images/powers/brutality_power.png";
    
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;

        Flash();

        // 参考 InfernoPower 的扣血写法
        await CreatureCmd.Damage(
            choiceContext,
            Owner,
            Amount,
            ValueProp.Unblockable | ValueProp.Unpowered,
            Owner);

        // 抽牌
        await CardPileCmd.Draw(choiceContext, Amount, Owner.Player);
    }
}