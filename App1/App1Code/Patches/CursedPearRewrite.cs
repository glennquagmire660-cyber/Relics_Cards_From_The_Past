using System;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace App1.App1Code.Patches;

[HarmonyPatch(typeof(CursedPearl), nameof(CursedPearl.AfterObtained))]
public static class CursedPearlRewritePatch
{
    public const decimal GoldGain = 250m;
    public const decimal MaxHpLossPercent = 0.25m;

    public static bool Prefix(CursedPearl __instance, ref Task __result)
    {
        __result = ApplyReplacement(__instance);
        return false;
    }

    private static async Task ApplyReplacement(RelicModel relic)
    {
        Player player = relic.Owner;
        if (player?.Creature == null)
            return;

        relic.Flash();

        await PlayerCmd.GainGold(GoldGain, player, false);
        
        decimal loss = Math.Floor(player.Creature.MaxHp * 0.25m);
        if (loss <= 0m)
            return;
        
        decimal newHp = player.Creature.CurrentHp - loss;
        if (newHp < 1m)
            newHp = 1m;

        await CreatureCmd.SetCurrentHp(player.Creature, newHp);
        
    }
}