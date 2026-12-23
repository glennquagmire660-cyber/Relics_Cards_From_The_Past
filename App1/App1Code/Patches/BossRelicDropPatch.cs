using System;
using System.Collections.Generic;
using System.Linq;
using App1.App1Code.Relics;
using App1.App1Code.Rewards;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
namespace App1.App1Code.Patches;

internal static class PendingBossRelicChoice
{
    public static readonly Dictionary<int, (Player Player, List<RelicModel> Options)> ByNetId = new();

    // 优先使用更稳定的标识（如果 Player 有 NetId / Id 属性可替换）
    public static int KeyOf(Player player)
    {
        // 如果后续确认有稳定 NetId，建议改成：
        // return player.NetId; 或 player.Id
        return player.GetHashCode();
    }

    public static void Set(Player player, List<RelicModel> options)
    {
        if (player == null || options == null || options.Count == 0)
            return;

        ByNetId[KeyOf(player)] = (player, options);
    }

    public static bool TryTake(Player player, out List<RelicModel> options)
    {
        if (ByNetId.Remove(KeyOf(player), out var entry))
        {
            options = entry.Options;
            return options != null && options.Count > 0;
        }

        options = null!;
        return false;
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyRewards))]
public static class BossRelicDropPatch
{
    static void Postfix(IRunState runState, Player player, List<Reward> rewards, AbstractRoom? room)
    {
        try
        {
            if (rewards == null || player == null || runState == null)
                return;
            if (room == null || room.RoomType != RoomType.Boss)
                return;
            if (runState.CurrentActIndex is not (0 or 1))
                return;

            var rng = runState.Rng.Niche;
            var candidates = BuildCandidates(player, rewards, rng);
            if (candidates.Count == 0)
                return;

            if (App1HostSync.EffectiveChoiceMode)
            {
                var picks = PickDistinct(candidates, rng, 3);
                if (picks.Count == 0)
                    return;

                // 关键修复：把选项存入待选字典
                PendingBossRelicChoice.Set(player, picks);

                rewards.Add(new BossRelicChoiceReward(player)
                {
                    Options = picks
                });
            }
            else
            {
                rewards.Add(new RelicReward(rng.NextItem(candidates), player));
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("[App1] BossRelicDropPatch failed: " + e);
        }
    }

    static List<RelicModel> BuildCandidates(
        Player player,
        List<Reward> rewards,
        MegaCrit.Sts2.Core.Random.Rng rng)
    {
        var candidates = new List<RelicModel>();

        bool hasCoffee = player.Relics.Any(r => r is CoffeeDripperRelic);
        bool hasHammer = player.Relics.Any(r => r is FusionHammerRelic);
        if (!hasCoffee && !hasHammer)
        {
            var pair = new List<RelicModel>();
            if (!rewards.OfType<RelicReward>().Any(rr => rr.Relic is CoffeeDripperRelic))
                pair.Add(ModelDb.Relic<CoffeeDripperRelic>().ToMutable());
            if (!rewards.OfType<RelicReward>().Any(rr => rr.Relic is FusionHammerRelic))
                pair.Add(ModelDb.Relic<FusionHammerRelic>().ToMutable());

            if (pair.Count > 0)
                candidates.Add(rng.NextItem(pair));
        }

        BossRelicPools.AddShared(player, rewards, candidates);
        BossRelicPools.AddForCharacter(player, rewards, candidates);
        return candidates;
    }

    static List<RelicModel> PickDistinct(
        List<RelicModel> candidates,
        MegaCrit.Sts2.Core.Random.Rng rng,
        int count)
    {
        var pool = new List<RelicModel>(candidates);
        var picks = new List<RelicModel>();

        while (picks.Count < count && pool.Count > 0)
        {
            var pick = rng.NextItem(pool);
            picks.Add(pick);
            pool.RemoveAll(r => SameRelic(r, pick));
        }

        return picks;
    }

    static bool SameRelic(RelicModel a, RelicModel b)
    {
        if (ReferenceEquals(a, b))
            return true;
        if (a == null || b == null)
            return false;
        return a.GetType() == b.GetType() || a.Id.Entry == b.Id.Entry;
    }
}
