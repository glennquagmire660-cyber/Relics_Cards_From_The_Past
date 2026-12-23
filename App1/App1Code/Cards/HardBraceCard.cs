using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace App1.App1Code.Cards;

/// <summary>
/// 铁甲战士罕见技能牌：硬撑
/// 获得 15 点格挡（升级后 20），向手牌加入 2 张伤口。
/// 费用始终为 1。
/// </summary>
[Pool(typeof(IroncladCardPool))]
public sealed class HardBraceCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/hard_brace_card.png";

    public override bool GainsBlock => true;

    public HardBraceCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(15, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(
            Owner.Creature,
            DynamicVars.Block.BaseValue,
            ValueProp.Move,
            cardPlay);

        // 向手牌加入 2 张伤口
        await CardPileCmd.AddToCombatAndPreview<Wound>(
            Owner.Creature,
            PileType.Hand,
            2,
            Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(5);
    }
}