using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils.Attributes;

namespace App1.App1Code.Cards;

/// <summary>
/// 静默猎手普通攻击牌：隐秘打击
/// 造成 12 点伤害（升级后 16）。若本回合弃过牌，获得 2 点能量。费用 2。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class SneakyStrikeCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/sneaky_strike_card.png";

    public SneakyStrikeCard()
        : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(12m, ValueProp.Move),
        new EnergyVar(2)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (HasDiscardedThisTurn())
            await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
    }

    private bool HasDiscardedThisTurn()
    {
        if (CombatState == null || CombatManager.Instance?.History == null)
            return false;

        return CombatManager.Instance.History.Entries.Any(e =>
            e.GetType().Name.Contains("Discard", StringComparison.OrdinalIgnoreCase)
            && e.HappenedThisTurn(CombatState));
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
}