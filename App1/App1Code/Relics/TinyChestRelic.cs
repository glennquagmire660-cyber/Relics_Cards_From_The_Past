using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
namespace App1.App1Code.Relics;

/// <summary>
/// 小宝箱：计数从 0 开始；每进一个问号 +1（事件/敌人/商店都算）；
/// 计数为 3 时，下一个问号强制变为宝箱，进入后计数归 0。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class TinyChestRelic : App1Relic
{
    private const int TriggerAt = 3;

    private static readonly string[] MapPointTypePropertyNames =
    [
        "Type",
        "PointType",
        "MapPointType",
        "Kind",
        "RoomType"
    ];

    private int _eventRoomsSeen;
    private bool _pendingForcedTreasure;

    public override RelicRarity Rarity => RelicRarity.Common;

    public override bool ShowCounter => true;

    public override int DisplayAmount => EventRoomsSeen;

    [SavedProperty]
    public int EventRoomsSeen
    {
        get => _eventRoomsSeen;
        set
        {
            AssertMutable();
            _eventRoomsSeen = value;
            InvokeDisplayAmountChanged();
        }
    }

    [SavedProperty]
    public bool PendingForcedTreasure
    {
        get => _pendingForcedTreasure;
        set
        {
            AssertMutable();
            _pendingForcedTreasure = value;
        }
    }

    // 只读，不修改任何状态
    public override IReadOnlySet<RoomType> ModifyUnknownMapPointRoomTypes(
        IReadOnlySet<RoomType> roomTypes)
    {
        if (EventRoomsSeen < TriggerAt)
            return roomTypes;

        return new HashSet<RoomType> { RoomType.Treasure };
    }

    public override Task AfterRoomEntered(AbstractRoom room)
    {
        if (Owner?.RunState == null)
            return Task.CompletedTask;

        var point = Owner.RunState.CurrentMapPoint;
        bool isUnknownNode = IsUnknownMapPoint(point);
        bool isTreasureRoom = IsTreasureRoom(room);

        // 进入了被强制的宝箱 → 重置计数并清除标记
        if (PendingForcedTreasure && isTreasureRoom)
        {
            Flash();
            EventRoomsSeen = 0;
            PendingForcedTreasure = false;
            return Task.CompletedTask;
        }

        // 非问号节点，不计数
        if (!isUnknownNode)
            return Task.CompletedTask;

        // 正常问号节点计数
        EventRoomsSeen++;

        // 计数刚好达到触发条件时，标记“下一个问号强制宝箱”
        if (EventRoomsSeen >= TriggerAt)
            PendingForcedTreasure = true;

        return Task.CompletedTask;
    }

    private static bool IsTreasureRoom(AbstractRoom room)
    {
        if (room == null)
            return false;

        return room.RoomType == RoomType.Treasure || (int)room.RoomType == 4;
    }

    private static bool IsUnknownMapPoint(MapPoint point)
    {
        if (point == null)
            return false;

        var runtimeType = point.GetType();
        if (ContainsUnknown(runtimeType.Name))
            return true;

        foreach (string name in MapPointTypePropertyNames)
        {
            PropertyInfo prop = runtimeType.GetProperty(
                name,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (prop == null)
                continue;

            object value = prop.GetValue(point);
            if (value != null && ContainsUnknown(value.ToString()))
                return true;
        }

        return false;
    }

    private static bool ContainsUnknown(string text) =>
        !string.IsNullOrEmpty(text)
        && text.Contains("Unknown", StringComparison.OrdinalIgnoreCase);
}