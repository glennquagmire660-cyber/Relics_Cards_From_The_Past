using System;
using System.Collections.Generic;
using System.Reflection;
using App1.App1Code.Relics;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;

namespace App1.App1Code.Patches;

public static class EarlyActRelicRules
{
    public const int MaxActInclusive = 2;

    public static readonly HashSet<Type> OnlyFirstTwoActs = new()
    {
        typeof(WingedBootsRelic), // 飞鞋
        typeof(TinyChestRelic),   // 小宝箱
        typeof(OmamoriRelic),     // 御守
        typeof(QuestionCardRelic),// 问号牌
        typeof(SmilingMaskRelic), // 微笑面具
        typeof(MatryoshkaRelic),  // 套娃
        typeof(SingingBowlRelic), // 颂钵
        typeof(TheCourier),       // 送货员
        typeof(PrayerWheel),      // 转经轮
        typeof(FrozenEgg),        // 冻结之蛋
        typeof(MoltenEgg),
        typeof(ToxicEgg),
        typeof(Girya),            // 壶铃
        typeof(PeacePipeRelic)    // 宁静烟斗
    };

    public static bool IsRestricted(RelicModel relic)
    {
        if (relic == null)
            return false;

        var type = relic.GetType();
        foreach (var banned in OnlyFirstTwoActs)
        {
            if (banned.IsAssignableFrom(type))
                return true;
        }

        return false;
    }

    public static bool IsAllowedInCurrentAct(RelicModel relic, IRunState runState)
    {
        if (!IsRestricted(relic))
            return true;

        return GetActNumber(runState) <= MaxActInclusive;
    }

    public static int GetActNumber(IRunState runState)
    {
        if (runState == null)
            return 99;

        foreach (string name in new[]
                 {
                     "CurrentActIndex",
                     "ActIndex",
                     "CurrentAct",
                     "ActNumber",
                     "Act"
                 })
        {
            var prop = runState.GetType().GetProperty(
                name,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (prop == null)
                continue;

            object raw = prop.GetValue(runState);
            if (raw is int i)
            {
                // 0/1/2 视为 0 基；1/2/3 视为 1 基
                return i <= 0 ? 1 : (i < 4 ? i + (i <= 2 && name.EndsWith("Index") ? 1 : 0) : i);
            }
        }

        var actObj = runState.GetType().GetProperty("CurrentAct")?.GetValue(runState)
                     ?? runState.GetType().GetProperty("Act")?.GetValue(runState);
        var actNum = actObj?.GetType().GetProperty("ActNumber")?.GetValue(actObj)
                     ?? actObj?.GetType().GetProperty("Index")?.GetValue(actObj);
        if (actNum is int n)
            return n <= 0 ? 1 : (n < 4 && n <= 2 ? n + 1 : n);

        return 99;
    }
}

[HarmonyPatch(typeof(RelicModel), nameof(RelicModel.IsAllowed), typeof(IRunState))]
public static class EarlyActRelicIsAllowedPatch
{
    public static void Postfix(RelicModel __instance, IRunState runState, ref bool __result)
    {
        if (!__result)
            return;
        if (!EarlyActRelicRules.IsAllowedInCurrentAct(__instance, runState))
            __result = false;
    }
}