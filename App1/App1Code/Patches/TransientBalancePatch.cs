/*
using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace App1.App1Code.Patches;

/// <summary>
/// ActsFromThePast Transient 平衡补丁。
/// 仅在检测到该模组程序集时启用。
/// 伤害保持单人数值，力量下降量按玩家数量除。
/// </summary>
[HarmonyPatch]
public static class TransientBalancePatch
{
    private static bool _modPresent;
    private static Type? _transientType;
    private static FieldInfo? _multiplierField;
    private static Type? _shiftingStrengthDownType;
    private static MethodInfo? _applyMethod;

    static TransientBalancePatch()
    {
        var assembly = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == "ActsFromThePast");

        if (assembly == null)
            return;

        _modPresent = true;
        _transientType = assembly.GetType("ActsFromThePast.Acts.TheBeyond.Enemies.Transient");
        if (_transientType != null)
        {
            _multiplierField = _transientType.GetField(
                "_multiplayerDamageMultiplier",
                BindingFlags.NonPublic | BindingFlags.Instance);
        }

        // 反射获取力量下降 Power 类型
        _shiftingStrengthDownType = assembly.GetType("ActsFromThePast.Powers.ShiftingStrengthDownPower");
        if (_shiftingStrengthDownType != null)
        {
            // PowerCmd.Apply<T>(PlayerChoiceContext, Creature, decimal, Creature, AbstractModel)
            var applyGeneric = typeof(PowerCmd).GetMethods(BindingFlags.Public | BindingFlags.Static)
                .FirstOrDefault(m => m.Name == "Apply" && m.IsGenericMethod && m.GetParameters().Length == 5);
            if (applyGeneric != null)
                _applyMethod = applyGeneric.MakeGenericMethod(_shiftingStrengthDownType);
        }
    }

    /// <summary>
    /// Transient 加入房间后，强制伤害乘数为 1，保持单人数值。
    /// </summary>
    [HarmonyPostfix]
    [HarmonyPatch("ActsFromThePast.Acts.TheBeyond.Enemies.Transient", "AfterAddedToRoom")]
    public static void AfterAddedToRoom_Postfix(object __instance)
    {
        if (!_modPresent || _multiplierField == null)
            return;

        _multiplierField.SetValue(__instance, 1m);
    }

    /// <summary>
    /// 拦截 ShiftingPower.AfterDamageReceived。
    /// 力量下降量 = 受到伤害 / 当前玩家数量。
    /// </summary>
    [HarmonyPrefix]
    [HarmonyPatch("ActsFromThePast.Powers.ShiftingPower", "AfterDamageReceived")]
    public static bool ShiftingPower_AfterDamageReceived_Prefix(
        object __instance,
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result)
    {
        if (!_modPresent || target == null || _applyMethod == null)
            return true;

        if (result.TotalDamage <= 0)
            return true;

        int playerCount = target.CombatState?.Players.Count ?? 1;
        if (playerCount <= 1)
            return true;

        // 按玩家数量除，至少下降 1
        int adjustedLoss = Math.Max(1, (int)(result.TotalDamage / playerCount));

        // 通过反射取 Owner
        var ownerProp = __instance.GetType().GetProperty("Owner", BindingFlags.Public | BindingFlags.Instance);
        var owner = ownerProp?.GetValue(__instance) as Creature;
        if (owner == null)
            return true;

        // 反射调用 PowerCmd.Apply<ShiftingStrengthDownPower>
        _applyMethod.Invoke(null, new object?[]
        {
            new ThrowingPlayerChoiceContext(),
            owner,
            (decimal)adjustedLoss,
            owner,
            null
        });

        return false;
    }
}
*/