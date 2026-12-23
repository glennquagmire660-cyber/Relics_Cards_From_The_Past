using System.Collections.Generic;
using System.Threading.Tasks;
using App1.App1Code.Powers;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.PotionPools;

namespace App1.App1Code.Potions;

/// <summary>
/// 稀有药水：铁之心
/// 获得 6 层金属化。
/// </summary>
[Pool(typeof(SharedPotionPool))]
public sealed class HeartOfIronPotion : CustomPotionModel
{
    public override PotionRarity Rarity => PotionRarity.Rare;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    public override TargetType TargetType => TargetType.AnyPlayer;

    public override string? CustomPackedImagePath =>
        "res://App1/images/potions/heart_of_iron_potion.png";

    public override string? CustomPackedOutlinePath =>
        "res://App1/images/potions/heart_of_iron_potion_outline.png";

    public override string? CustomLargeImagePath =>
        "res://App1/images/potions/heart_of_iron_potion.png";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<MetallicizePower>("Metallicize", 6m)];

    public override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<MetallicizePower>()];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        PotionModel.AssertValidForTargetedPotion(target);

        await PowerCmd.Apply<MetallicizePower>(
            choiceContext,
            target,
            DynamicVars["Metallicize"].BaseValue,
            Owner.Creature,
            null);
    }
}