using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;

namespace App1.App1Code.Relics;

[Pool(typeof(SharedRelicPool))]
public class NeowBossSwapRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Event;

    public override string PackedIconPath => "res://App1/images/relics/neow_boss_swap_relic.png";
    protected override string PackedIconOutlinePath => "res://App1/images/relics/neow_boss_swap_relic_outline.png";
    protected override string BigIconPath => "res://App1/images/relics/big/neow_boss_swap_relic.png";
    
    public override bool HasUponPickupEffect => true;

    /// <summary>
    /// 不进常规随机遗物生成。0.113 起 IsAllowed 不再 virtual，重写点改为 IsAllowedInternal。
    /// </summary>
    protected override bool IsAllowedInternal(IRunState runState) => false;

    public override async Task AfterObtained()
    {
        if (Owner == null)
            return;

        var starter = Owner.Relics.FirstOrDefault(r =>
            r.Rarity == RelicRarity.Starter && r != this);
        if (starter != null)
            await RelicCmd.Remove(starter);

        var pick = BossRelicPools.PickOne(Owner, Owner.RunState.Rng.Niche);
        if (pick != null)
            await RelicCmd.Obtain(pick, Owner);

        await RelicCmd.Remove(this);
    }
}