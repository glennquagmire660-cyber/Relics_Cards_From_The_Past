using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace App1.App1Code.Relics;

/// <summary>
/// 昆虫标本：精英战斗中敌人最大生命降低 HpReductionPercent%。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class PreservedInsectRelic : App1Relic
{
    private bool _appliedInCombat;

    public override RelicRarity Rarity => RelicRarity.Common;

    public override bool ShouldReceiveCombatHooks => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("HpReductionPercent", 25m)];

    public override async Task BeforeCombatStart()
    {
        if (_appliedInCombat || Owner == null)
            return;

        var currentRoom = Owner.RunState.CurrentRoom;
        if (currentRoom is not CombatRoom combatRoom)
            return;

        // ClassicMode: RoomType 2 = 精英
        if (combatRoom.RoomType != RoomType.Elite && (int)combatRoom.RoomType != 2)
            return;

        _appliedInCombat = true;
        Flash();

        decimal percent = DynamicVars["HpReductionPercent"].BaseValue / 100m;

        foreach (var enemy in combatRoom.CombatState.Enemies.Where(e => e.IsAlive))
        {
            decimal loss = Math.Ceiling(enemy.MaxHp * percent);
            if (loss <= 0m)
                continue;

            // 0.113: 最后一个参数从 bool 改成了 CardModel?
            await CreatureCmd.LoseMaxHp(
                new ThrowingPlayerChoiceContext(),
                enemy,
                loss,
                null);   // 原来是 false，现在传 null
        }
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _appliedInCombat = false;
        return Task.CompletedTask;
    }
}