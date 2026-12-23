using System.Linq;
using System.Threading.Tasks;
using Godot;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace App1.App1Code.Powers;

/// <summary>
/// 尸爆：该单位死亡时，对所有敌人造成等同于其最大生命值的伤害。
/// 在受伤钩子里检测生命归零触发，避免死亡时力量已被移除导致 AfterDeath 收不到。
/// </summary>
public sealed class CorpseExplosionPower : CustomPowerModel
{
    public override string? CustomBigIconPath =>
        "res://App1/images/powers/corpse_explosion_power.png";
    public override string? CustomPackedIconPath =>
        "res://App1/images/powers/corpse_explosion_power.png";

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override bool ShouldReceiveCombatHooks => true;

    private bool _triggered;

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (_triggered || Owner == null || target != Owner)
            return;
        if (Owner.CurrentHp > 0m)
            return;

        GD.Print($"[CorpseExplosion] owner HP <= 0, triggering. maxHp={Owner.MaxHp}");
        await Explode(choiceContext, Owner, dealer);
    }

    public override async Task AfterDeath(
        PlayerChoiceContext choiceContext,
        Creature target,
        CardModel? source,
        bool wasRemovalPrevented,
        float deathAnimLength)
    {
        GD.Print($"[CorpseExplosion] AfterDeath target={target}, owner={Owner}, prevented={wasRemovalPrevented}");
        if (_triggered || target != Owner || wasRemovalPrevented)
            return;

        await Explode(choiceContext, target, null);
    }

    private async Task Explode(PlayerChoiceContext choiceContext, Creature dead, Creature? dealer)
    {
        _triggered = true;

        decimal damage = dead.MaxHp;
        if (damage <= 0m)
            return;

        var combat = dead.CombatState;
        if (combat == null)
            return;

        var player = (dealer != null && dealer.Side != dead.Side)
            ? dealer
            : combat.GetOpponentsOf(dead).FirstOrDefault();
        if (player == null)
            return;

        var targets = combat.GetOpponentsOf(player)
            .Where(c => c.IsAlive && c != dead)
            .ToList();
        if (targets.Count == 0)
            return;

        GD.Print($"[CorpseExplosion] firing damage={damage}, targets={targets.Count}");
        Flash();

        foreach (var enemy in targets)
        {
            await CreatureCmd.Damage(
                choiceContext,
                enemy,
                damage,
                ValueProp.Move,
                dealer ?? player);
        }
    }
}