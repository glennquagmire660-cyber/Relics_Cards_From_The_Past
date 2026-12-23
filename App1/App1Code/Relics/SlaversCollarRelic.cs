using System.Collections.Generic;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace App1.App1Code.Relics;

/// <summary>
/// 奴隶贩子颈环：在精英战与 Boss 战中能量上限 +1。
/// （与所贴 ClassicMode 逻辑一致）
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class SlaversCollarRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new EnergyVar(1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.ForEnergy(this)];

    public override decimal ModifyMaxEnergy(Player player, decimal amount)
    {
        if (player != Owner)
            return amount;

        var room = player.RunState?.CurrentRoom;
        if (room == null)
            return amount;

        // 与 ClassicMode 的 RoomType 2、3 对应；若二代枚举名不同，用 ILSpy 核对
        if (room.RoomType is RoomType.Elite or RoomType.Boss)
            return amount + 1m;

        return amount;
    }
}