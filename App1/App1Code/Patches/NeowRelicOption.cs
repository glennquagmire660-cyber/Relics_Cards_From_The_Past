using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using App1.App1Code.Relics;
using HarmonyLib;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;

namespace App1.App1Code.Patches;

/// <summary>
/// 给涅奥追加第四个选项。
/// 用 AncientEventModel.RelicOption&lt;T&gt;(string pageName) 生成，和原版选项同一条路。
/// </summary>
[HarmonyPatch(typeof(AncientEventModel), "GenerateInitialOptionsWrapper")]
public static class NeowFourthOptionPatch
{
    static MethodInfo? _relicOption;
    static bool _resolved;

    public static void Postfix(AncientEventModel __instance, ref IReadOnlyList<EventOption> __result)
    {
        Console.WriteLine("[App1] Wrapper entered, type=" + __instance.GetType().Name
                          + " count=" + (__result?.Count ?? -1));
        try
        {
            if (__instance is not Neow neow)
                return;

            if (__result == null || __result.Count == 0)
            {
                Console.WriteLine("[App1] empty result");
                return;
            }

            if (neow.Owner?.RunState.Modifiers.Count > 0)
            {
                Console.WriteLine("[App1] skipped: modifiers");
                return;
            }

            var list = __result.ToList();
            if (list.Any(o => o.Relic is NeowBossSwapRelic))
            {
                Console.WriteLine("[App1] already has swap");
                return;
            }

            var extra = TryCreateViaRelicOption(neow);
            if (extra == null)
            {
                Console.WriteLine("[App1] RelicOption failed");
                return;
            }

            list.Add(extra);
            __result = list;
            Console.WriteLine("[App1] added 4th, total=" + list.Count);
        }
        catch (Exception e)
        {
            Console.WriteLine("[App1] Neow wrapper failed: " + e);
        }
    }

    static MethodInfo? ResolveRelicOption()
    {
        if (_resolved)
            return _relicOption;
        _resolved = true;

        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var candidates = typeof(AncientEventModel)
            .GetMethods(flags)
            .Where(m => m.Name == "RelicOption" && m.IsGenericMethodDefinition)
            .ToList();

        foreach (var m in candidates)
        {
            var ps = string.Join(", ", m.GetParameters().Select(p => p.ParameterType.Name));
            Console.WriteLine("[App1] RelicOption candidate: (" + ps + ")");
        }

        // RelicOption<T>(string pageName = "INITIAL")
        _relicOption = candidates.FirstOrDefault(m =>
        {
            var ps = m.GetParameters();
            return ps.Length == 1 && ps[0].ParameterType == typeof(string);
        }) ?? candidates.FirstOrDefault(m => m.GetParameters().Length <= 1);

        return _relicOption;
    }

    static EventOption? TryCreateViaRelicOption(Neow neow)
    {
        var method = ResolveRelicOption();
        if (method == null)
        {
            Console.WriteLine("[App1] no RelicOption method");
            return null;
        }

        try
        {
            var generic = method.MakeGenericMethod(typeof(NeowBossSwapRelic));
            var option = generic.Invoke(neow, new object?[] { "INITIAL" }) as EventOption;
            Console.WriteLine("[App1] RelicOption created: " + (option != null)
                              + " relic=" + (option?.Relic?.GetType().Name ?? "null"));
            return option;
        }
        catch (Exception e)
        {
            Console.WriteLine("[App1] RelicOption invoke failed: " + e);
            return null;
        }
    }
}