using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace App1.App1Code.Powers;

public sealed class FireBreathingPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string? CustomPackedIconPath =>
        "res://App1/images/powers/fire_breathing_power.png";

    public override string? CustomBigIconPath =>
        "res://App1/images/powers/fire_breathing_power.png";

    public override async Task AfterCardDrawn(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        if (card.Owner?.Creature != Owner)
            return;
        if (!IsStatusOrCurse(card))
            return;

        var enemies = CombatState?.HittableEnemies;
        if (enemies == null || enemies.Count == 0)
            return;

        Flash();

        foreach (Creature enemy in enemies.ToList())
        {
            if (enemy == null || !enemy.IsAlive)
                continue;

            await CreatureCmd.Damage(
                choiceContext,
                enemy,
                Amount,
                ValueProp.Unpowered,
                Owner);
        }
    }

    private static bool IsStatusOrCurse(CardModel card)
    {
        return card.Type == CardType.Status
               || card.Type == CardType.Curse
               || (int)card.Type == 4
               || (int)card.Type == 5;
    }
}