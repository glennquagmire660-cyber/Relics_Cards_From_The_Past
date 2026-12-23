using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils.Attributes;

namespace App1.App1Code.Cards;

/// <summary>
/// 静默猎手罕见攻击牌：全力攻击
/// 对所有敌人造成 10 点伤害（升级后 14）。随机丢弃一张手牌。费用 1。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class AllOutAttackCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/all_out_attack_card.png";

    public AllOutAttackCard()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(10m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        var hand = PileType.Hand.GetPile(Owner);
        if (hand == null || hand.Cards.Count == 0)
            return;

        var toDiscard = Owner.RunState.Rng.CombatCardSelection.NextItem(hand.Cards);
        if (toDiscard != null)
            await CardCmd.Discard(choiceContext, toDiscard);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
}