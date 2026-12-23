using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;

namespace App1.App1Code.Patches;

/// <summary>
/// 以低概率把涅奥的正面选项之一替换成 NeowsLamentRelic。
/// 0.113 起 RelicOption&lt;T&gt; 只接受一个 string（pageName）。
/// </summary>
[HarmonyPatch(typeof(Neow), "GenerateInitialOptions")]
public static class NeowPositiveOptionsPatch
{
    private const float AppearChance = 2f / 18f;

    static void Postfix(Neow __instance, ref IReadOnlyList<EventOption> __result)
    {
        try
        {
            if (__result == null || __result.Count < 2)
                return;

            if (__result.Any(o => o.Relic is Relics.NeowsLamentRelic))
                return;

            if (__instance.Rng.NextFloat() >= AppearChance)
                return;

            var option = TryCreateRelicOption(__instance);
            if (option == null)
                return;

            var list = __result.ToList();
            int slot = __instance.Rng.NextBool() ? 0 : 1;
            list[slot] = option;
            __result = list;
            Console.WriteLine("[App1] NeowsLament injected into slot " + slot);
        }
        catch (Exception e)
        {
            Console.WriteLine("[App1] NeowsLamentDrop failed: " + e);
        }
    }

    private static EventOption? TryCreateRelicOption(Neow neow)
    {
        var method = typeof(AncientEventModel)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .FirstOrDefault(m =>
                m.Name == "RelicOption"
                && m.IsGenericMethodDefinition
                && m.GetParameters().Length == 1
                && m.GetParameters()[0].ParameterType == typeof(string));

        if (method == null)
        {
            Console.WriteLine("[App1] NeowsLament: no 1-arg RelicOption found");
            return null;
        }

        try
        {
            return method
                .MakeGenericMethod(typeof(Relics.NeowsLamentRelic))
                .Invoke(neow, new object?[] { "INITIAL" }) as EventOption;
        }
        catch (Exception e)
        {
            Console.WriteLine("[App1] NeowsLament RelicOption invoke failed: " + e);
            return null;
        }
    }
}