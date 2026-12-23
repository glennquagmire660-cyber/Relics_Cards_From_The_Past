using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace App1.App1Code.Relics;

/// <summary>
/// 羽翼之靴：可无视路线选择下一房间，共 Rooms 次。
/// 与原版逻辑相同，但稀有品质，且允许在多人模式出现。
/// 多人同时持有时，一次跳线只扣一个人的次数。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class WingedBootsRelic : App1Relic
{
    private const int RoomCount = 3;

    private static readonly object ClaimLock = new();
    private static object? _claimedRoomKey;
    private static WingedBootsRelic? _claimedPayer;

    private int _timesUsed;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool IsUsedUp => TimesUsed >= RoomCount;

    public override bool ShowCounter => !IsUsedUp;

    public override int DisplayAmount => RoomCount - TimesUsed;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Rooms", RoomCount)
    ];

    [SavedProperty]
    public int TimesUsed
    {
        get => _timesUsed;
        set
        {
            AssertMutable();
            _timesUsed = value;
            DynamicVars["Rooms"].BaseValue = RoomCount - _timesUsed;
            InvokeDisplayAmountChanged();
            CheckIfUsedUp();
        }
    }



    public override bool ShouldAllowFreeTravel() => !IsUsedUp;

    public override Task AfterRoomEntered(AbstractRoom room)
    {
        if (IsUsedUp || Owner?.RunState == null)
            return Task.CompletedTask;

        if (Owner.RunState.CurrentRoomCount > 1)
            return Task.CompletedTask;

        if (Owner.RunState is not RunState runState)
            return Task.CompletedTask;

        if (runState.VisitedMapCoords.Count <= 1)
            return Task.CompletedTask;

        IReadOnlyList<MapCoord> visited = runState.VisitedMapCoords;
        MapCoord prevCoord = visited[visited.Count - 2];
        MapPoint prevPoint = runState.Map.GetPoint(prevCoord);
        MapPoint currentPoint = Owner.RunState.CurrentMapPoint;

        if (prevPoint == null || currentPoint == null)
            return Task.CompletedTask;

        if (prevPoint.Children.Contains(currentPoint))
            return Task.CompletedTask;

        if (!TryClaimThisJump(runState, currentPoint))
            return Task.CompletedTask;

        TimesUsed++;
        return Task.CompletedTask;
    }

    private bool TryClaimThisJump(RunState runState, MapPoint currentPoint)
    {
        object key = currentPoint ?? (object)runState;
        lock (ClaimLock)
        {
            if (!Equals(_claimedRoomKey, key))
            {
                _claimedRoomKey = key;
                _claimedPayer = ElectPayer(runState);
            }

            return ReferenceEquals(_claimedPayer, this);
        }
    }

    private static WingedBootsRelic? ElectPayer(RunState runState)
    {
        WingedBootsRelic? best = null;

        foreach (var relic in EnumerateActiveBoots(runState))
        {
            if (best == null
                || relic.TimesUsed > best.TimesUsed
                || (relic.TimesUsed == best.TimesUsed
                    && CompareOwnerId(relic, best) < 0))
            {
                best = relic;
            }
        }

        return best;
    }

    private static IEnumerable<WingedBootsRelic> EnumerateActiveBoots(RunState runState)
    {
        var seen = new HashSet<WingedBootsRelic>();

        foreach (var player in EnumeratePlayers(runState))
        {
            if (player?.Relics == null)
                continue;

            foreach (var relic in player.Relics)
            {
                if (relic is not WingedBootsRelic boots)
                    continue;
                if (boots.IsUsedUp)
                    continue;
                if (!seen.Add(boots))
                    continue;

                yield return boots;
            }
        }
    }

    private static IEnumerable<Player> EnumeratePlayers(RunState runState)
    {
        if (runState == null)
            yield break;

        var type = runState.GetType();
        foreach (string name in new[] { "Players", "AllPlayers", "PlayerList" })
        {
            var prop = type.GetProperty(name);
            if (prop?.GetValue(runState) is IEnumerable<Player> players)
            {
                foreach (var player in players)
                    yield return player;
                yield break;
            }
        }

        if (runState is IRunState rs)
        {
            var fallback = rs.GetType().GetProperty("Players")?.GetValue(rs);
            if (fallback is IEnumerable<Player> listed)
            {
                foreach (var player in listed)
                    yield return player;
            }
        }
    }

    private static int CompareOwnerId(WingedBootsRelic a, WingedBootsRelic b)
    {
        var idA = a.Owner?.NetId ?? 0;
        var idB = b.Owner?.NetId ?? 0;
        return idA.CompareTo(idB);
    }

    private void CheckIfUsedUp()
    {
        if (IsUsedUp)
            Status = RelicStatus.Disabled;
    }
}