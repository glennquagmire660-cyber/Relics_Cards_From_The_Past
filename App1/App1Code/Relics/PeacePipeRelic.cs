using System.Collections.Generic;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace App1.App1Code.Relics;

/// <summary>
/// 宁静烟斗：休息处可移除一张牌。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class PeacePipeRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool TryModifyRestSiteOptions(
        Player player,
        ICollection<RestSiteOption> options)
    {
        if (player != Owner)
            return false;

        // 避免重复添加
        if (options.Any(o => o is PeacePipeTokeRestSiteOption))
            return false;

        options.Add(new PeacePipeTokeRestSiteOption(player));
        return true;
    }
}