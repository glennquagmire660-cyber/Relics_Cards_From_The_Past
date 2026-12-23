/*
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.PotionPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
namespace App1.App1Code.Potions;

[Pool(typeof(SharedPotionPool))]
public class SmokeBomb : CustomPotionModel
{
    public override string? CustomPackedImagePath =>
        "res://App1/images/potions/smoke_bomb_potion.png";

    public override string? CustomPackedOutlinePath =>
        "res://App1/images/potions/smoke_bomb_potion_outline.png";

    public override PotionRarity Rarity => PotionRarity.Rare;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.None;
    public static bool UsedThisCombat { get; private set; }

    public static void ResetFlag()
    {
        UsedThisCombat = false;
    }

    public override async Task BeforeCombatStart()
    {
        UsedThisCombat = false;
        await base.BeforeCombatStart();
    }
    

    public override bool PassesCustomUsabilityCheck
    {
        get
        {
            var playerCreature = Owner?.Creature;
            var combatState = playerCreature?.CombatState;
            if (playerCreature == null || combatState == null)
                return false;

            if (playerCreature.HasPower<SurroundedPower>())
                return false;

            foreach (var enemy in combatState.Enemies)
            {
                if (enemy == null || !enemy.IsAlive) continue;
                if (enemy.HasPower<SurroundedPower>() ||
                    enemy.HasPower<BackAttackLeftPower>() ||
                    enemy.HasPower<BackAttackRightPower>())
                    return false;
            }

            var room = Owner?.RunState?.CurrentRoom;
            if (room?.RoomType is RoomType.Boss)
                return false;

            return true;
        }
    }

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        var playerCreature = Owner?.Creature;
        var combatState = playerCreature?.CombatState;
        if (playerCreature == null || combatState == null)
            return;

        // 硬拦截
        if (playerCreature.HasPower<SurroundedPower>())
            return;

        foreach (var enemy in combatState.Enemies)
        {
            if (enemy == null || !enemy.IsAlive) continue;
            if (enemy.HasPower<SurroundedPower>() ||
                enemy.HasPower<BackAttackLeftPower>() ||
                enemy.HasPower<BackAttackRightPower>())
                return;
        }

        var room = Owner?.RunState?.CurrentRoom;
        if (room?.RoomType is RoomType.Boss)
            return;

        var targets = combatState.HittableEnemies;
        if (targets == null || targets.Count == 0)
            return;

        await CreatureCmd.Damage(
            choiceContext,
            targets,
            99999m,
            ValueProp.Unpowered,
            playerCreature,
            null,
            null
        );

        // 伤害成功后标记
        UsedThisCombat = true;
    }
}
*/