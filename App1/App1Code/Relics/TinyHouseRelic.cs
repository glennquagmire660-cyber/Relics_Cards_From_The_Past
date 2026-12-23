using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace App1.App1Code.Relics;

/// <summary>
/// 小房子：获得时最大生命 +5，随机升级 1 张牌，并提供金币 / 卡牌 / 药水奖励。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class TinyHouseRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new MaxHpVar(5m),
        new DynamicVar("Gold", 50m)
    ];

    public override async Task AfterObtained()
    {
        var player = Owner;
        if (player == null)
            return;

        // 1. 最大生命 +5
        await CreatureCmd.GainMaxHp(player.Creature, DynamicVars.MaxHp.BaseValue);

        // 2. 随机升级一张可升级的牌
        var upgradable = player.Deck.Cards.Where(c => c.IsUpgradable).ToList();
        if (upgradable.Count > 0)
        {
            var card = player.RunState.Rng.Niche.NextItem(upgradable);
            // CardPreviewStyle 以二代 API 为准；若枚举名不同再改
            CardCmd.Upgrade(card, (CardPreviewStyle)1);
        }

        // 3. 弹出自定义奖励：金、卡、药水
        // RoomType / CardCreationOptions 与 ClassicMode 中 (RoomType)1 对齐，不对就用 ILSpy 看 ForRoom
        await RewardsCmd.OfferCustom(player, new List<Reward>
        {
            new GoldReward(DynamicVars["Gold"].IntValue, player, false),
            new CardReward(
                CardCreationOptions.ForRoom(player, (RoomType)1),
                3,
                player,
                null),
            new PotionReward(player)
        });
    }
}