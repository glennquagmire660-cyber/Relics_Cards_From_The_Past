/*
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens;
using MegaCrit.Sts2.Core.Runs;

namespace App1.App1Code.Patches;

[HarmonyPatch(typeof(NRewardsScreen), nameof(NRewardsScreen.AfterOverlayOpened))]
public static class BossRelicChoiceUiPatch
{
    static void Postfix()
    {
        _ = OpenIfNeeded();
    }

    static async Task OpenIfNeeded()
    {
        try
        {
            if (!App1HostSync.EffectiveChoiceMode)
                return;

            var runState = RunManager.Instance?.DebugOnlyGetState();
            if (runState == null)
                return;

            var player = LocalContext.GetMe(runState);
            if (player == null)
                return;

            if (!PendingBossRelicChoice.TryTake(player, out var options))
                return;

            var screen = NChooseARelicSelection.ShowScreen(options);
            if (screen == null)
            {
                PendingBossRelicChoice.Set(player, options);
                return;
            }

            IEnumerable<RelicModel> selected;
            try
            {
                selected = await screen.RelicsSelected();
            }
            catch (TaskCanceledException)
            {
                return;
            }

            var chosen = selected.FirstOrDefault();
            if (chosen == null)
                return;

            await RelicCmd.Obtain(chosen, player);
        }
        catch (Exception e)
        {
            Console.WriteLine("[App1] BossRelicChoiceUiPatch failed: " + e);
        }
    }
}
  旧版弹窗掉落暂时停用
*/