using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;


namespace App1.App1Code.Relics;

/// <summary>
/// 微笑面具：商店移除卡牌费用固定 为 50。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class SmilingMaskRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    public override decimal ModifyMerchantPrice(
        Player player,
        MerchantEntry entry,
        decimal originalPrice)
    {
        if (player != Owner)
            return originalPrice;

        // 仅「删除卡牌」商品
        if (entry is not MerchantCardRemovalEntry)
            return originalPrice;

        return 50m;
    }
}