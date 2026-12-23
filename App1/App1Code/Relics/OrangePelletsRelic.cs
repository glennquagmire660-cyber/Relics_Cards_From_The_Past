using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace App1.App1Code.Relics;

/// <summary>
/// 橙色药丸：同一回合内打出攻击、技能、能力各一张后，
/// 移除自身所有负面效果。每回合最多触发一次。
/// </summary>
[ Pool(typeof(SharedRelicPool))]
public class OrangePelletsRelic : App1Relic
{
 private bool _playedAttack;
 private bool _playedSkill;
 private bool _playedPower;
 private bool _triggeredThisTurn;

 public override RelicRarity Rarity => RelicRarity.Shop;

 public override bool ShouldReceiveCombatHooks => true;

 public override Task BeforeSideTurnStart(
 PlayerChoiceContext choiceContext,
 CombatSide side,
 IReadOnlyList<Creature> participants,
 ICombatState combatState)
 {
 if (Owner?.Creature == null || side != Owner.Creature.Side)
 return Task.CompletedTask;

 _playedAttack = false;
 _playedSkill = false;
 _playedPower = false;
 _triggeredThisTurn = false;
 return Task.CompletedTask;
 }

 public override async Task AfterCardPlayed(
 PlayerChoiceContext choiceContext,
 CardPlay cardPlay)
 {
 if (_triggeredThisTurn)
 return;

 if (Owner == null || cardPlay?.Card == null || cardPlay.Card.Owner != Owner)
 return;

 if (IsAttack(cardPlay.Card))
 _playedAttack = true;
 else if (IsSkill(cardPlay.Card))
 _playedSkill = true;
 else if (IsPower(cardPlay.Card))
 _playedPower = true;

 if (!_playedAttack || !_playedSkill || !_playedPower)
 return;

 List<PowerModel> debuffs = Owner.Creature.Powers
 .Where(IsDebuff)
 .ToList();

 if (debuffs.Count == 0)
 return;

 Flash();
 _triggeredThisTurn = true;

 foreach (PowerModel debuff in debuffs)
 await PowerCmd.Remove(debuff);
 }

 private static bool IsAttack(CardModel card) =>
 card.Type == CardType.Attack || (int)card.Type == 1;

 private static bool IsSkill(CardModel card) =>
 card.Type == CardType.Skill || (int)card.Type == 2;

 private static bool IsPower(CardModel card) =>
 card.Type == CardType.Power || (int)card.Type == 3;

 private static bool IsDebuff(PowerModel power) =>
 power.Type == PowerType.Debuff || (int)power.Type == 2;
}