using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Runs;

namespace App1.App1Code.Patches;

/// <summary>
/// 从共享先古池移除达弗，使其不再参与 2/3 层随机。
/// </summary>
[HarmonyPatch(typeof(ModelDb), "get_AllSharedAncients")]
public static class RemoveDarvPatch
{
    static void Postfix(ref IEnumerable<AncientEventModel> __result)
    {
        // 共享池清空（当前只有 Darv）
        __result = Enumerable.Empty<AncientEventModel>();

        // 若以后还有其它共享先古，改用：
        // __result = __result.Where(a => a is not Darv);
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.ShouldAllowAncient))]
public static class BlockDarvEventPatch
{
    static void Postfix(
        IRunState runState,
        Player player,
        AncientEventModel ancient,
        ref bool __result)
    {
        if (ancient is Darv)
            __result = false;
    }
}