using System;
using System.Collections.Generic;
using System.Linq;
using App1.App1Code.Relics;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rewards;

namespace App1.App1Code.Relics;

/// <summary>
/// Boss 掉落候选：公共池 + 角色专属池。
/// </summary>
public static class BossRelicPools
{
    /// <summary>所有角色共享（滤纸/锤子互斥在外面处理）。</summary>
    public static void AddShared(Player player, List<Reward> rewards, List<RelicModel> candidates)
    {
        // 自定义
        TryAdd<RunicDomeRelic>(player, rewards, candidates);
        TryAdd<BustedCrownRelic>(player, rewards, candidates);
        TryAdd<SlaversCollarRelic>(player, rewards, candidates);
        TryAdd<TinyHouseRelic>(player, rewards, candidates);
        TryAdd<CursedKeyRelic>(player, rewards, candidates);
        TryAdd<SacredBarkRelic>(player, rewards, candidates);

        // 达弗系
        TryAdd<Astrolabe>(player, rewards, candidates);
        TryAdd<BlackStar>(player, rewards, candidates);
        TryAdd<CallingBell>(player, rewards, candidates);
        TryAdd<EmptyCage>(player, rewards, candidates);
        if (!player.RunState.Modifiers.Any(m => m.ClearsPlayerDeck))
            TryAdd<PandorasBox>(player, rewards, candidates);
        TryAdd<RunicPyramid>(player, rewards, candidates);
        TryAdd<SneckoEye>(player, rewards, candidates);
        TryAdd<Ectoplasm>(player, rewards, candidates);
        TryAdd<Sozu>(player, rewards, candidates);
        TryAdd<PhilosophersStone>(player, rewards, candidates);
        TryAdd<VelvetChoker>(player, rewards, candidates);

        // 尘封魔典：仅非原版角色时加入，加入前必须 SetupForPlayer 才能发牌
        if (!IsVanillaCharacter(player))
        {
            TryAddDustyTome(player, rewards, candidates);
        }

        // 欧洛巴斯之触：仅当玩家仍持有初始遗物时才加入掉落池
        if (HasStartingRelic(player))
        {
            TryAdd<TouchOfOrobas>(player, rewards, candidates);
        }
    }

    /// <summary>原版角色：铁甲战士、静默猎手、储君、亡灵契约师、故障机器人、Fool。</summary>
    public static bool IsVanillaCharacter(Player player)
    {
        var c = player?.Character;
        return c is Ironclad or Silent or Regent or Necrobinder or Defect or Fool;
    }

    public static bool HasStartingRelic(Player player)
    {
        if (player?.Relics == null)
            return false;

        var character = player.Character;

        if (character is Ironclad)
            return player.Relics.Any(r => r is BurningBlood);
        if (character is Silent)
            return player.Relics.Any(r => r is RingOfTheSnake);
        if (character is Defect)
            return player.Relics.Any(r => r is CrackedCore);
        if (character is Necrobinder)
            return player.Relics.Any(r => r is DivineRight);
        if (character is Regent)
            return player.Relics.Any(r => r is BoundPhylactery);

        return false;
    }

    /// <summary>按当前角色追加专属遗物。</summary>
    public static void AddForCharacter(Player player, List<Reward> rewards, List<RelicModel> candidates)
    {
        var character = player.Character;

        if (character is Ironclad)
            AddIronclad(player, rewards, candidates);
        else if (character is Silent)
            AddSilent(player, rewards, candidates);
        else if (character is Defect)
            AddDefect(player, rewards, candidates);
        else if (character is Necrobinder)
            AddNecrobinder(player, rewards, candidates);
        else if (character is Regent)
            AddRegent(player, rewards, candidates);
    }

    static void AddIronclad(Player player, List<Reward> rewards, List<RelicModel> candidates)
    {
        TryAdd<MarkOfPainRelic>(player, rewards, candidates);
        TryAdd<RunicCubeRelic>(player, rewards, candidates);
    }

    static void AddSilent(Player player, List<Reward> rewards, List<RelicModel> candidates)
    {
        TryAdd<HoveringKiteRelic>(player, rewards, candidates);
        TryAdd<WristBladeRelic>(player, rewards, candidates);
    }

    static void AddDefect(Player player, List<Reward> rewards, List<RelicModel> candidates)
    {
        TryAdd<InserterRelic>(player, rewards, candidates);
        TryAdd<NuclearBatteryRelic>(player, rewards, candidates);
    }

    static void AddNecrobinder(Player player, List<Reward> rewards, List<RelicModel> candidates)
    {
    }

    static void AddRegent(Player player, List<Reward> rewards, List<RelicModel> candidates) { }

    // ---------- 工具 ----------

    /// <summary>
    /// 尘封魔典必须先 SetupForPlayer 才会选中先古卡。
    /// 直接 TryAdd 获得时 AncientCard 为空，AfterObtained 不会发牌。
    /// </summary>
    public static void TryAddDustyTome(Player player, List<Reward> rewards, List<RelicModel> candidates)
    {
        if (player.Relics.Any(r => r is DustyTome))
            return;
        if (rewards.OfType<RelicReward>().Any(rr => rr.Relic is DustyTome))
            return;

        var tome = (DustyTome)ModelDb.Relic<DustyTome>().ToMutable();
        tome.SetupForPlayer(player);
        candidates.Add(tome);
    }

    public static void TryAdd<T>(Player player, List<Reward> rewards, List<RelicModel> candidates)
        where T : RelicModel
    {
        if (player.Relics.Any(r => r is T))
            return;
        if (rewards.OfType<RelicReward>().Any(rr => rr.Relic is T))
            return;

        candidates.Add(ModelDb.Relic<T>().ToMutable());
    }

    // 涅奥选项
    public static RelicModel? PickOne(Player player, MegaCrit.Sts2.Core.Random.Rng rng)
    {
        var candidates = new List<RelicModel>();
        var emptyRewards = new List<Reward>();

        bool hasCoffee = player.Relics.Any(r => r is CoffeeDripperRelic);
        bool hasHammer = player.Relics.Any(r => r is FusionHammerRelic);
        if (!hasCoffee && !hasHammer)
        {
            var pair = new List<RelicModel>();
            pair.Add(ModelDb.Relic<CoffeeDripperRelic>().ToMutable());
            pair.Add(ModelDb.Relic<FusionHammerRelic>().ToMutable());
            if (pair.Count > 0)
                candidates.Add(rng.NextItem(pair));
        }

        AddShared(player, emptyRewards, candidates);
        AddForCharacter(player, emptyRewards, candidates);

        candidates.RemoveAll(r => r is TouchOfOrobas);

        if (candidates.Count == 0)
            return null;

        return rng.NextItem(candidates);
    }
}