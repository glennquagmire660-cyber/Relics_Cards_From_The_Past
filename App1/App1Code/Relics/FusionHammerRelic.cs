using System;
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
/// 融合之锤：能量上限 +1，无法在休息处锻造/升级卡牌。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class FusionHammerRelic : App1Relic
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

        return amount + 1m;
    }

    public override bool TryModifyRestSiteOptions(
        Player player,
        ICollection<RestSiteOption> options)
    {
        if (player != Owner)
            return false;

        // 一代逻辑：去掉类型名含 "Smith" 的选项（锻造/升级）
        var smith = options.FirstOrDefault(o =>
            o.GetType().Name.Contains("Smith", StringComparison.OrdinalIgnoreCase));

        if (smith == null)
            return false;

        return options.Remove(smith);
    }
}