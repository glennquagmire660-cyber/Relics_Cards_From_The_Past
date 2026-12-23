using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;

namespace App1.App1Code.Cards;

/// <summary>
/// 铁甲战士罕见技能牌：观察弱点
/// 指定一个敌人，若其意图为攻击，获得 3 点力量（升级后 4 点）。费用 1。
/// 意图判断参考原版眼部攻击。
/// </summary>
[Pool(typeof(IroncladCardPool))]
public sealed class SpotWeaknessCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/spot_weakness_card.png";

    public SpotWeaknessCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            if (CombatState == null)
                return false;
            return CombatState.HittableEnemies.Any(e => e.Monster?.IntendsToAttack ?? false);
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<StrengthPower>("Strength", 3m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StrengthPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        if (cardPlay.Target.Monster?.IntendsToAttack ?? false)
        {
            await CreatureCmd.TriggerAnim(
                Owner.Creature,
                "PowerUp",
                Owner.Character.PowerUpAnimDelay);

            await PowerCmd.Apply<StrengthPower>(
                choiceContext,
                Owner.Creature,
                DynamicVars["Strength"].BaseValue,
                Owner.Creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Strength"].UpgradeValueBy(1m);
    }
}