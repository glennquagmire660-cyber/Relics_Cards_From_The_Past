using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
// 静默池类型名以 ILSpy 为准

namespace App1.App1Code.Relics;

/// <summary>
/// 生物样本：敌人死亡时将身上的毒转移到另一名敌人。
/// </summary>
[Pool(typeof(SilentRelicPool))]
public class TheSpecimenRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool ShouldReceiveCombatHooks => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PoisonPower>(null)];

    // 0.113: AfterDeath 多了 CardModel? source 参数
    public override async Task AfterDeath(
        PlayerChoiceContext choiceContext,
        Creature target,
        CardModel? source,          // 新增参数
        bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (Owner == null)
            return;

        // 己方单位死亡不触发
        if (target.Side == Owner.Creature.Side)
            return;

        var poison = target.GetPower<PoisonPower>();
        if (poison == null || poison.Amount <= 0)
            return;

        var combatState = target.CombatState;
        if (combatState == null)
            return;

        var others = combatState
            .GetOpponentsOf(Owner.Creature)
            .Where(c => c.IsAlive && c != target)
            .ToList();

        if (others.Count == 0)
            return;

        Flash();

        // 联机请用局内 RNG，不要 Random.Shared
        var next = Owner.RunState.Rng.CombatTargets.NextItem(others);
        if (next == null)
            return;

        await PowerCmd.Apply<PoisonPower>(
            choiceContext,
            next,
            poison.Amount,
            Owner.Creature,
            null,
            false);
    }
}