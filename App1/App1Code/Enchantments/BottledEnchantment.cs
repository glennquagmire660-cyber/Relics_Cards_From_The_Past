using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace App1.App1Code.Enchantments;

public sealed class BottledEnchantment : CustomEnchantmentModel
{
    private static readonly CardKeyword Innate = CardKeyword.Innate;
    private static readonly CardKeyword Retain = CardKeyword.Retain;
    private static readonly CardKeyword Eternal = CardKeyword.Eternal;

    protected override string? CustomIconPath =>
        "res://App1/images/enchantments/bottled_enchantment.png";

    public override bool HasExtraCardText => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(Innate),
        HoverTipFactory.FromKeyword(Retain),
        HoverTipFactory.FromKeyword(Eternal)
    ];

    protected override void OnEnchant()
    {
        Card.AddKeyword(Innate);
        Card.AddKeyword(Retain);
        Card.AddKeyword(Eternal);
    }
}