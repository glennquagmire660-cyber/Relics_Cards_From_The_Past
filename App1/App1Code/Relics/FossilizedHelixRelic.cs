using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace App1.App1Code.Relics;

[Pool(typeof(SharedRelicPool))]
public class FossilizedHelixRelic : App1Relic
{
 public override RelicRarity Rarity => RelicRarity.Rare;

 public override bool ShouldReceiveCombatHooks => true;

 protected override IEnumerable<DynamicVar> CanonicalVars =>
 [new DynamicVar("Amount", 1m)];

 protected override IEnumerable<IHoverTip> ExtraHoverTips =>
 [HoverTipFactory.FromPower<BufferPower>(null)];

 public override async Task BeforeCombatStart()
 {
 if (Owner == null)
 return;

 Flash();
 // 与香炉相同：优先 PowerCmd；没有再用 PowerCmdShim
 await PowerCmd.Apply<BufferPower>(
 new ThrowingPlayerChoiceContext(),
 Owner.Creature,
 DynamicVars["Amount"].BaseValue,
 Owner.Creature,
 null,
 false);
 }
}