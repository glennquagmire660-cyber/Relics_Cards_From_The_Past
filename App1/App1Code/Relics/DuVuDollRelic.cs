using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace App1.App1Code.Relics;

/// <summary>
/// 巫毒娃娃：开战时按牌组诅咒数量获得力量。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class DuVuDollRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool ShouldReceiveCombatHooks => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StrengthPower>(null)];

    public override async Task BeforeCombatStart()
    {
        if (Owner == null)
            return;

        int curses = Owner.Deck.Cards.Count(c =>
            (int)c.Type == 5); // 有 CardType.Curse 则改用枚举

        if (curses <= 0)
            return;

        Flash();
        await PowerCmd.Apply<StrengthPower>(
            new ThrowingPlayerChoiceContext(),
            Owner.Creature,
            curses,
            Owner.Creature,
            null,
            false);
    }
}