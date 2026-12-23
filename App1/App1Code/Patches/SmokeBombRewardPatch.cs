/*
using App1.App1Code.Potions;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;

[HarmonyPatch]
public static class SmokeBombRewardPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(RewardsCmd), nameof(RewardsCmd.GenerateForRoomEnd))]
    public static void Postfix(ref Task<RewardsSet> __result, Player player, CombatRoom room)
    {
        if (!SmokeBomb.UsedThisCombat)
            return;

        __result = ClearAndReset(__result, player, room);
    }

    private static async Task<RewardsSet> ClearAndReset(Task<RewardsSet> original, Player player, CombatRoom room)
    {
        var set = await original;

        // 清空当前这个玩家的奖励
        set.Rewards?.Clear();

        // 额外：把房间里其他玩家的 ExtraRewards 也清掉
        if (room != null)
        {
            foreach (var kv in room.ExtraRewards)
            {
                kv.Value?.Clear();
            }
        }

        // 只要有人用过就重置（多人里每个玩家都会走一次 GenerateForRoomEnd）
        SmokeBomb.ResetFlag();

        return set;
    }

    // 战斗结束强制重置，防止残留
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterCombatEnd))]
    public static void AfterCombatEndPostfix()
    {
        SmokeBomb.ResetFlag();
    }
}
*/