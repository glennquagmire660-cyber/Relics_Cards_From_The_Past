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

namespace App1.App1Code.Cards;

/// <summary>
/// 铁甲战士罕见攻击牌：灼热攻击
/// 费用 2，造成 12 点伤害。
/// 可无限升级，每次升级伤害 +6。
/// 升级后名称变为「灼热攻击+N」。
/// </summary>
[Pool(typeof(IroncladCardPool))]
public sealed class SearingBlowCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/searing_blow_card.png";

    public SearingBlowCard()
        : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(12, ValueProp.Move)
    ];

    public override int MaxUpgradeLevel => int.MaxValue;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)   // 注意：需要传入 cardPlay
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
    }
    
    // 如果 UpgradeLevel / TimesUpgraded 等属性存在，用那个；否则用下面的私有计数
    private int _upgradeLevel;

    public override string Title
    {
        get
        {
            int level = _upgradeLevel;
            if (level <= 0)
                return base.Title;

            string baseName = base.Title;
            int plusIndex = baseName.IndexOf('+');
            if (plusIndex >= 0)
                baseName = baseName.Substring(0, plusIndex);

            return $"{baseName}+{level}";
        }
    }

    protected override void OnUpgrade()
    {
        _upgradeLevel++;
        // 第 1 次升级 +6，第 2 次 +7，第 3 次 +8……
        int bonus = 5 + _upgradeLevel;
        DynamicVars.Damage.UpgradeValueBy(bonus);
    }
}