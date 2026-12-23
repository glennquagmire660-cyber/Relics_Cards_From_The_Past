using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
// 铁甲池类型名以 ILSpy 为准（见下方说明）

namespace App1.App1Code.Relics;

/// <summary>
/// 冠军腰带：施加易伤时额外施加虚弱。铁甲专属稀有。
/// </summary>
[Pool(typeof(IroncladRelicPool))] // ← 若类型名不同，改成 Ironclad.RelicPool 的实际类型
public class ChampionBeltRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool ShouldReceiveCombatHooks => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("WeakAmount", 1m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<VulnerablePower>(null),
        HoverTipFactory.FromPower<WeakPower>(null)
    ];

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (Owner == null)
            return;

        // 你对「非自己」施加了易伤
        if (power is not VulnerablePower)
            return;
        if (applier != Owner.Creature)
            return;
        if (power.Owner == Owner.Creature)
            return;
        if (amount <= 0m)
            return;

        Flash();
        await PowerCmd.Apply<WeakPower>(
            choiceContext,
            power.Owner,
            DynamicVars["WeakAmount"].BaseValue,
            Owner.Creature,
            null,
            false);
    }
}