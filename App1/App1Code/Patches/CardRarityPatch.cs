using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using App1.App1Code;

namespace App1.App1Code.Patches;

[HarmonyPatch(typeof(CardModel), nameof(CardModel.Rarity), MethodType.Getter)]
internal static class AcrobaticsRarityPatch
{
    static void Postfix(CardModel __instance, ref CardRarity __result)
    {
        // 如果卡牌修改设置为 false，则不修改任何品质
        if (!App1Config.DisableVanillaCards)
            return;

        if (__instance is Acrobatics)
            __result = CardRarity.Common;
        if (__instance is Defragment)
            __result = CardRarity.Uncommon;
        if (__instance is GeneticAlgorithm)
            __result = CardRarity.Uncommon;
        if (__instance is NotYet)
            __result = CardRarity.Ancient;
        if (__instance is Pyre)
            __result = CardRarity.Ancient;
        if (__instance is ShadowStep)
            __result = CardRarity.Ancient;
        if (__instance is CrimsonMantle)
            __result = CardRarity.Ancient;
        if (__instance is DarkEmbrace)
            __result = CardRarity.Uncommon;
        if (__instance is PrimalForce)
            __result = CardRarity.Ancient;
        if (__instance is Outrage)
            __result = CardRarity.Ancient;
        if (__instance is Tank)
            __result = CardRarity.Ancient;
        if (__instance is FightMe)
            __result = CardRarity.Ancient;
        if (__instance is Cruelty)
            __result = CardRarity.Ancient;
        if (__instance is CalculatedGamble)
            __result = CardRarity.Ancient;
        if (__instance is BladeDance)
            __result = CardRarity.Ancient;
        if (__instance is SetupStrike)
            __result = CardRarity.Ancient;
        if (__instance is Cinder)
            __result = CardRarity.Ancient;
        if (__instance is Breakthrough)
            __result = CardRarity.Ancient;
        if (__instance is Tremble)
            __result = CardRarity.Ancient;
        if (__instance is Aggression)
            __result = CardRarity.Ancient;
        if (__instance is Mangle)
            __result = CardRarity.Ancient;
        if (__instance is Stoke)
            __result = CardRarity.Ancient;
        if (__instance is TearAsunder)
            __result = CardRarity.Ancient;
        if (__instance is Shockwave)
            __result = CardRarity.Ancient;
        if (__instance is ForgottenRitual)
            __result = CardRarity.Ancient;
        if (__instance is Hellraiser)
            __result = CardRarity.Ancient;
        if (__instance is Unmovable)
            __result = CardRarity.Ancient;
        if (__instance is PactsEnd)
            __result = CardRarity.Ancient;
        if (__instance is DrumOfBattle)
            __result = CardRarity.Ancient;
        if (__instance is AshenStrike)
            __result = CardRarity.Ancient;
        if (__instance is Juggling)
            __result = CardRarity.Ancient;
        if (__instance is Bludgeon)
            __result = CardRarity.Rare;
        if (__instance is Bully)
            __result = CardRarity.Ancient;
        if (__instance is MoltenFist)
            __result = CardRarity.Ancient;
        if (__instance is Spite)
            __result = CardRarity.Ancient;
        if (__instance is Dominate)
            __result = CardRarity.Ancient;
        if (__instance is ExpectAFight)
            __result = CardRarity.Ancient;
        if (__instance is Alchemize)
            __result = CardRarity.Ancient;
        if (__instance is StoneArmor)
            __result = CardRarity.Ancient;
        if (__instance is FanOfKnives)
            __result = CardRarity.Ancient;
        if (__instance is Outbreak)
            __result = CardRarity.Ancient;
        if (__instance is BladeOfInk)
            __result = CardRarity.Ancient;
        if (__instance is BladeOfInk)
            __result = CardRarity.Ancient;
        if (__instance is PhantomBlades)
            __result = CardRarity.Ancient;
        if (__instance is Accelerant)
            __result = CardRarity.Ancient;
        if (__instance is HandTrick)
            __result = CardRarity.Ancient;
        if (__instance is MementoMori)
            __result = CardRarity.Ancient;
        if (__instance is PreciseCut)
            __result = CardRarity.Ancient;
        if (__instance is EchoingSlash)
            __result = CardRarity.Ancient;
        if (__instance is Tracking)
            __result = CardRarity.Ancient;
        if (__instance is FlickFlack)
            __result = CardRarity.Ancient;
        if (__instance is Pounce)
            __result = CardRarity.Ancient;
        if (__instance is Pinpoint)
            __result = CardRarity.Ancient;
        if (__instance is UpMySleeve)
            __result = CardRarity.Ancient;
        if (__instance is Speedster)
            __result = CardRarity.Ancient;
    }
}