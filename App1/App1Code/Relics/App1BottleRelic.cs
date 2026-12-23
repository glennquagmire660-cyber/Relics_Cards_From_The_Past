using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App1.App1Code.Enchantments;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Vfx; // NRun / Vfx 命名空间以项目为准

namespace App1.App1Code.Relics;

public abstract class App1BottleRelic : App1Relic
{
    private readonly CardType _cardType;

    protected App1BottleRelic(CardType cardType)
    {
        _cardType = cardType;
    }

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(1),
        new StringVar("Enchantment",
            ModelDb.Enchantment<BottledEnchantment>().Title.GetFormattedText())
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromEnchantment<BottledEnchantment>();

    public override async Task AfterObtained()
    {
        if (Owner == null)
            return;

        var bottled = ModelDb.Enchantment<BottledEnchantment>();

        var list = PileType.Deck.GetPile(Owner).Cards
            .Where(c => (int)c.Type == (int)_cardType && bottled.CanEnchant(c))
            .ToList();

        if (list.Count == 0)
            return;

        var card = (await CardSelectCmd.FromDeckForEnchantment(
            prefs: new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1),
            cards: list.UnstableShuffle(Owner.RunState.Rng.Niche).ToList(),
            enchantment: bottled,
            amount: 1
        )).FirstOrDefault();

        if (card == null)
            return;

        Flash();
        CardCmd.Enchant<BottledEnchantment>(card, 1m);

        var vfx = NCardEnchantVfx.Create(card);
        if (vfx != null)
            NRun.Instance?.GlobalUi.CardPreviewContainer.AddChildSafely(vfx);
    }
}