using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;       // 若 Guilt 在此命名空间
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Rooms;

namespace App1.App1Code.Relics;

/// <summary>
/// 诅咒钥匙：+1 费用；进入宝箱房时将一张「愧疚」加入牌组。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class CursedKeyRelic : App1Relic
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

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (Owner == null)
            return;

        if (room.RoomType != RoomType.Treasure && (int)room.RoomType != 4)
            return;

        // ★ 必须用 canonical，不要 ToMutable()
        var template = ModelDb.Card<Guilty>();
        var card = Owner.RunState.CreateCard(template, Owner);

        Flash();

        var added = await CardPileCmd.Add(
            card,
            (PileType)6,
            (CardPilePosition)1,
            null,
            false);

        CardCmd.PreviewCardPileAdd(added, 1.2f, (CardPreviewStyle)1);
    }
    
}