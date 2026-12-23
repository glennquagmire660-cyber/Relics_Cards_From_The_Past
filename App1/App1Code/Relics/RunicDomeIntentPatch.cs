using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace App1.App1Code.Patches;

internal static class RunicDomeHide
{
    internal static bool Active(Creature owner)
    {
        if (owner?.Monster == null)
            return false;

        var players = owner.CombatState?.Players ?? owner.CombatState?.RunState?.Players;
        if (players == null)
            return false;

        return players.Any(p => p.Relics.Any(r => r is Relics.RunicDomeRelic));
    }
}

[HarmonyPatch(typeof(NIntent), "UpdateIntent")]
internal static class RunicDomeIntentIconPatch
{
    static void Prefix(ref AbstractIntent intent, Creature owner)
    {
        if (!RunicDomeHide.Active(owner))
            return;

        if (intent is not UnknownIntent)
            intent = new UnknownIntent();
    }

    static void Postfix(NIntent __instance, Creature owner)
    {
        if (!RunicDomeHide.Active(owner))
        {
            __instance.Visible = true;
            return;
        }

        __instance.Visible = false;
    }
}

[HarmonyPatch(typeof(AbstractIntent), nameof(AbstractIntent.HasIntentTip), MethodType.Getter)]
internal static class RunicDomeHasIntentTipPatch
{
    static void Postfix(ref bool __result)
    {
        __result = false;
    }
}

[HarmonyPatch(typeof(AbstractIntent), nameof(AbstractIntent.GetHoverTip))]
internal static class RunicDomeGetHoverTipPatch
{
    static bool Prefix(Creature owner, ref HoverTip __result)
    {
        if (!RunicDomeHide.Active(owner))
            return true;

        __result = new HoverTip(
            new LocString("intents", "UNKNOWN.title"),
            new LocString("intents", "UNKNOWN.description"),
            null);
        return false;
    }
}