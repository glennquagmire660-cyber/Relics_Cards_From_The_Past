using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace App1.App1Code.Relics;

/// <summary>
/// 套娃：进入宝箱房时，若还有次数，额外获得一次遗物奖励。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class MatryoshkaRelic : App1Relic
{
    private const int StartCharges = 2;

    private int _charges = StartCharges;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override bool IsUsedUp => Charges <= 0;

    public override bool ShowCounter => !IsUsedUp;

    public override int DisplayAmount => Charges;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Relics", StartCharges)];

    [SavedProperty]
    public int Charges
    {
        get => _charges;
        set
        {
            AssertMutable();
            _charges = value;
            DynamicVars["Relics"].BaseValue = System.Math.Max(0, _charges);
            InvokeDisplayAmountChanged();
            if (IsUsedUp)
                Status = RelicStatus.Disabled;
        }
    }

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (IsUsedUp || Owner?.RunState == null)
            return;

        if (!IsTreasureRoom(room))
            return;

        RelicModel rolled = PullNextChestRelic();
        if (rolled == null)
            return;

        Flash();
        Charges--;

        RelicModel mutable = rolled.IsMutable ? rolled : rolled.ToMutable();
        await RelicCmd.Obtain(mutable, Owner);
    }

    private RelicModel PullNextChestRelic()
    {
        var runState = Owner.RunState as RunState;
        if (runState == null)
            return null;
        
        var bag = runState.SharedRelicGrabBag;
        if (bag == null)
            return null;
        
        return bag.PullFromFront(
            RelicRarity.Common,
            relic => relic != null && relic.IsAllowed(runState),
            runState);
    }

    private static bool IsTreasureRoom(AbstractRoom room)
    {
        if (room == null)
            return false;

        return room.RoomType == RoomType.Treasure || (int)room.RoomType == 4;
    }
}