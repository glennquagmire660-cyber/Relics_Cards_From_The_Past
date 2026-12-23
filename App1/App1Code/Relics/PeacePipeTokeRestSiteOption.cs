using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
// 其余 using 按编译补全

namespace App1.App1Code.Relics;

public sealed class PeacePipeTokeRestSiteOption : RestSiteOption
{
    public override string OptionId => "TOKE";

    public override bool IsEnabled =>
        GetRemovableCardCount(Owner) >= 1;

    public override LocString Description =>
        IsEnabled
            ? new LocString("rest_site_ui", "OPTION_TOKE.description")
            : new LocString("rest_site_ui", "OPTION_TOKE.descriptionDisabled");

    public PeacePipeTokeRestSiteOption(Player owner)
        : base(owner)
    {
    }

    public override async Task<bool> OnSelect()
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.RemoveSelectionPrompt, 1);
        prefs = prefs with { Cancelable = true };
        prefs = prefs with { RequireManualConfirmation = true };

        var card = (await CardSelectCmd.FromDeckForRemoval(Owner, prefs, null))
            .FirstOrDefault();

        if (card == null)
            return false;

        await CardPileCmd.RemoveFromDeck(card, true);
        return true;
    }

    public override Task DoLocalPostSelectVfx(CancellationToken ct = default)
        => Task.CompletedTask;

    public override async Task DoRemotePostSelectVfx()
    {
        // VFX 可简化：找不到节点就跳过
        try
        {
            var room = NRestSiteRoom.Instance;
            var character = room?.Characters
                .FirstOrDefault(c => c.Player == Owner);
            character?.Shake();

            var flash = NRelicFlashVfx.Create(ModelDb.Relic<PeacePipeRelic>());
            if (flash != null && character != null)
            {
                character.AddChild(flash);
                flash.Position = Vector2.Zero;
            }
        }
        catch
        {
            // 忽略表现层错误，不影响删牌
        }

        await Task.CompletedTask;
    }

    private static int GetRemovableCardCount(Player player)
    {
        // PileType 6 = 牌组
        return PileTypeExtensions.GetPile((PileType)6, player)
            .Cards.Count(c => c.IsRemovable);
    }
}