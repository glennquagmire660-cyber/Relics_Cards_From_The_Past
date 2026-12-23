using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace App1.App1Code.Patches;

public static class AncientSkipPatch
{
    static readonly HarmonyMethod PostfixMethod =
        new(typeof(AncientSkipPatch), nameof(Postfix));

    public static void Apply(Harmony harmony)
    {
        var seen = new HashSet<MethodBase>();

        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type[] types;
            try
            {
                types = asm.GetTypes();
            }
            catch (ReflectionTypeLoadException e)
            {
                types = e.Types.Where(t => t != null).ToArray()!;
            }
            catch
            {
                continue;
            }

            foreach (var type in types)
            {
                if (type == null || type.IsAbstract)
                    continue;
                if (!typeof(AncientEventModel).IsAssignableFrom(type))
                    continue;

                var method = AccessTools.DeclaredMethod(type, "GenerateInitialOptions");
                if (method == null || method.IsAbstract)
                    continue;
                if (!seen.Add(method))
                    continue;

                harmony.Patch(method, postfix: PostfixMethod);
                Console.WriteLine("[App1] patched ancient: " + type.Name);
            }
        }
    }

    static void Postfix(EventModel __instance, ref IReadOnlyList<EventOption> __result)
    {
        try
        {
            if (!App1HostSync.EffectiveSkipAncients)
                return;
            if (__instance is not AncientEventModel ancient)
                return;
            if (__result == null)
                return;
            if (IsNeow(ancient))
                return;

            var act = RunManager.Instance?.DebugOnlyGetState()?.CurrentActIndex;
            if (act is not (1 or 2))
                return;

            var proceed = __result.Where(IsProceed).ToList();
            if (proceed.Count == 0)
            {
                var made = TryMakeProceed(ancient);
                if (made != null)
                    proceed.Add(made);
            }

            __result = proceed;
            Console.WriteLine("[App1] stripped ancient options: " + ancient.GetType().Name);
        }
        catch (Exception e)
        {
            Console.WriteLine("[App1] AncientSkipPatch failed: " + e);
        }
    }

    static bool IsNeow(AncientEventModel ancient)
    {
        var typeName = ancient.GetType().Name;
        if (typeName.IndexOf("Neow", StringComparison.OrdinalIgnoreCase) >= 0)
            return true;

        var id = ancient.Id.Entry.ToString();
        return id.IndexOf("NEOW", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    static bool IsProceed(EventOption option)
    {
        var name = option.GetType().Name;
        if (name.IndexOf("Proceed", StringComparison.OrdinalIgnoreCase) >= 0
            || name.IndexOf("Leave", StringComparison.OrdinalIgnoreCase) >= 0
            || name.IndexOf("Continue", StringComparison.OrdinalIgnoreCase) >= 0)
            return true;

        foreach (var propName in new[] { "IsProceed", "IsLeave", "EndsEvent" })
        {
            var p = option.GetType().GetProperty(propName);
            if (p?.GetValue(option) is true)
                return true;
        }

        return false;
    }

    static EventOption? TryMakeProceed(AncientEventModel ancient)
    {
        var t = ancient.GetType();
        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        while (t != null)
        {
            foreach (var methodName in new[] { "Proceed", "Leave", "ContinueOption", "ProceedOption" })
            {
                var m = t.GetMethod(methodName, flags);
                if (m != null
                    && m.GetParameters().Length == 0
                    && typeof(EventOption).IsAssignableFrom(m.ReturnType))
                    return m.Invoke(ancient, null) as EventOption;
            }

            t = t.BaseType;
        }

        return null;
    }
}