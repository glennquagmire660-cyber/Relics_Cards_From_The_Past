using System.Collections.Generic;
using System.Linq;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace App1.App1Code.Relics;

/// <summary>
/// 咖啡滤纸：能量上限 +1，无法在休息处回复生命。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class CoffeeDripperRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    // 描述里的 {Energy}
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new EnergyVar(1)];

    // 能量相关悬停提示（可选，有则更好）
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.ForEnergy(this)];

    /// <summary>能量上限 +1</summary>
    public override decimal ModifyMaxEnergy(Player player, decimal amount)
    {
        if (player != Owner)
            return amount;

        return amount + 1m;
    }

    /// <summary>移除休息处的治疗选项</summary>
    public override bool TryModifyRestSiteOptions(
        Player player,
        ICollection<RestSiteOption> options)
    {
        if (player != Owner)
            return false;

        var removed = false;

        // 休息回血
        var heal = options.FirstOrDefault(o => o is HealRestSiteOption);
        if (heal != null)
            removed |= options.Remove(heal);

        // 若有「缝合/修复」类回复，一并移除（与一代滤纸一致）
        var mend = options.FirstOrDefault(o => o is MendRestSiteOption);
        if (mend != null)
            removed |= options.Remove(mend);

        return removed;
    }
}