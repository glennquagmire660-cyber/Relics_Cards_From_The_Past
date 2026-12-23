using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Orbs;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace App1.App1Code.Cards;

[Pool(typeof(DefectCardPool))]
public sealed class RecursionCard : CustomCardModel
{
    public override string? CustomPortraitPath =>
        "res://App1/images/cards/recursion_card.png";
    
    private static readonly FieldInfo DarkEvokeField =
        typeof(DarkOrb).GetField(
            "_evokeVal",
            BindingFlags.Instance | BindingFlags.NonPublic);

    public RecursionCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override OrbEvokeType OrbEvokeType => OrbEvokeType.Front;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Evoke),
        HoverTipFactory.Static(StaticHoverTip.Channeling)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var orbs = Owner.PlayerCombatState?.OrbQueue?.Orbs;
        if (orbs == null || orbs.Count == 0)
            return;

        OrbModel source = orbs[0];
        decimal? darkEvoke = TryGetDarkEvoke(source);

        await CreatureCmd.TriggerAnim(
            Owner.Creature,
            "Cast",
            Owner.Character.CastAnimDelay);

        await OrbCmd.EvokeNext(choiceContext, Owner);
        await Cmd.CustomScaledWait(0.1f, 0.25f);
        await ChannelSameType(choiceContext, source);

        if (darkEvoke.HasValue)
            TryRestoreNewestDark(darkEvoke.Value);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }

    private async Task ChannelSameType(PlayerChoiceContext choiceContext, OrbModel source)
    {
        switch (source)
        {
            case DarkOrb:
                await OrbCmd.Channel<DarkOrb>(choiceContext, Owner);
                break;
            case LightningOrb:
                await OrbCmd.Channel<LightningOrb>(choiceContext, Owner);
                break;
            case FrostOrb:
                await OrbCmd.Channel<FrostOrb>(choiceContext, Owner);
                break;
            case PlasmaOrb:
                await OrbCmd.Channel<PlasmaOrb>(choiceContext, Owner);
                break;
            default:
                var method = typeof(OrbCmd).GetMethods()
                    .First(m =>
                        m.Name == "Channel"
                        && m.IsGenericMethodDefinition
                        && m.GetParameters().Length == 2);
                var task = (Task)method
                    .MakeGenericMethod(source.GetType())
                    .Invoke(null, new object[] { choiceContext, Owner });
                if (task != null)
                    await task;
                break;
        }
    }

    private static decimal? TryGetDarkEvoke(OrbModel orb)
    {
        if (orb is not DarkOrb dark)
            return null;
        return dark.EvokeVal;
    }

    private void TryRestoreNewestDark(decimal value)
    {
        var newest = Owner.PlayerCombatState?.OrbQueue?.Orbs.LastOrDefault();
        if (newest is not DarkOrb || DarkEvokeField == null)
            return;

        DarkEvokeField.SetValue(newest, value);
        NCombatRoom.Instance?
            .GetCreatureNode(Owner.Creature)?
            .OrbManager?
            .UpdateVisuals(OrbEvokeType.None);
    }
}