using System.Threading.Tasks;
using App1.App1Code;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;

namespace App1.App1Code.Patches;

internal static class CustomCardsToggle
{
    public static bool IsModCard(CardModel card) =>
        card != null
        && card.GetType().Namespace == "App1.App1Code.Cards";

    public static bool Disabled => !App1Config.EnableCustomCards;
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.Rarity), MethodType.Getter)]
internal static class CustomCardsRarityOffPatch
{
    static void Postfix(CardModel __instance, ref CardRarity __result)
    {
        if (CustomCardsToggle.Disabled && CustomCardsToggle.IsModCard(__instance))
            __result = CardRarity.Event;
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCardPlayed))]
internal static class CustomCardsBlockPlayPatch
{
    static bool Prefix(CardPlay cardPlay)
    {
        if (CustomCardsToggle.Disabled
            && CustomCardsToggle.IsModCard(cardPlay?.Card))
            return false;
        return true;
    }
}