using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;

namespace App1.App1Code.Cards;

/// <summary>
/// 铁甲战士罕见技能牌：震荡波
/// 对所有敌人施加 3 层虚弱和易伤。升级后为 5 层。费用始终为 2。
/// </summary>
[Pool(typeof(IroncladCardPool))]
public sealed class ShockwaveCard : CustomCardModel
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/shockwave_card.png";

    public ShockwaveCard()
        : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<WeakPower>("Weak", 3),
        new PowerVar<VulnerablePower>("Vulnerable", 3)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<VulnerablePower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var weakAmount = DynamicVars["Weak"].BaseValue;
        var vulnerableAmount = DynamicVars["Vulnerable"].BaseValue;

        var enemies = CombatState?.HittableEnemies;
        if (enemies == null || enemies.Count == 0)
            return;

        foreach (var enemy in enemies)
        {
            await PowerCmd.Apply<WeakPower>(
                choiceContext,
                enemy,
                weakAmount,
                Owner.Creature,
                this);

            await PowerCmd.Apply<VulnerablePower>(
                choiceContext,
                enemy,
                vulnerableAmount,
                Owner.Creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Weak"].UpgradeValueBy(2);
        DynamicVars["Vulnerable"].UpgradeValueBy(2);
    }
}