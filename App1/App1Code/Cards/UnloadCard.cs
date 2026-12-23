using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace App1.App1Code.Cards;

/// <summary>
/// 静默猎手稀有攻击牌：乾坤一掷
/// 对所有敌人造成 14 点伤害（升级后 18）。
/// 丢弃手牌中所有非攻击牌。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class UnloadCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/unload_card.png";

    public UnloadCard()
        : base(1, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(14, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .Execute(choiceContext);

        // 丢弃手牌中所有非攻击牌
        var hand = PileType.Hand.GetPile(Owner);
        if (hand == null)
            return;

        var toDiscard = hand.Cards
            .Where(c => c.Type != CardType.Attack)
            .ToList();

        foreach (var card in toDiscard)
        {
            await CardCmd.Discard(choiceContext, card);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}