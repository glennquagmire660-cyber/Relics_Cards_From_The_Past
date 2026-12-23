using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace App1.App1Code.Relics;

/// <summary>
/// 核电池：战斗开始时激发 1 个等离子球。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class NuclearBatteryRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool ShouldReceiveCombatHooks => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static((StaticHoverTip)2, Array.Empty<DynamicVar>()),
        HoverTipFactory.FromOrb<PlasmaOrb>()
    ];

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (Owner == null)
            return;
        if (side != Owner.Creature.Side)
            return;
        if (combatState.RoundNumber > 1)
            return;

        Flash();
        await OrbCmd.Channel<PlasmaOrb>(
            new BlockingPlayerChoiceContext(),
            Owner);
    }
}