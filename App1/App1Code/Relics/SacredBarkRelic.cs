using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;

namespace App1.App1Code.Relics;

[Pool(typeof(SharedRelicPool))]
public class SacredBarkRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override bool ShouldReceiveCombatHooks => true;

    private static readonly HashSet<Type> Unaffected = new()
    {
        typeof(BlessingOfTheForge),
        typeof(Ashwater),
        typeof(GamblersBrew),
        typeof(EntropicBrew),
    };

    private static readonly HashSet<Type> CardChoicePotions = new()
    {
        typeof(AttackPotion),
        typeof(SkillPotion),
        typeof(PowerPotion),
        typeof(ColorlessPotion),
    };

    private static readonly Dictionary<Type, Dictionary<string, decimal>> Canonical = new();
    private static ConditionalWeakTable<PotionModel, object> Scaled = new();
    private static ConditionalWeakTable<CardModel, object> DuplicatedCards = new();
    private static readonly ConditionalWeakTable<Player, PotionBox> PotionInUse = new();
    private static object _runScope;

    private sealed class PotionBox
    {
        public PotionModel Potion;
    }

    public override async Task AfterObtained()
    {
        EnsureRunScope();
        if (Owner != null)
            ApplyToAllOwnedPotions(Owner);
        await base.AfterObtained();
    }

    public override async Task AfterRemoved()
    {
        if (Owner != null)
            RestoreOwnedPotions(Owner);
        await base.AfterRemoved();
    }

    public override Task BeforeCombatStart()
    {
        EnsureRunScope();
        RefreshAllPlayers();
        return Task.CompletedTask;
    }

    public override Task BeforePotionUsed(PotionModel potion, Creature? target)
    {
        if (potion?.Owner == Owner)
            ApplyToPotion(potion);
        return Task.CompletedTask;
    }

    internal static void EnsureRunScope()
    {
        var run = RunManager.Instance?.DebugOnlyGetState();
        if (run == null || ReferenceEquals(run, _runScope))
            return;

        _runScope = run;
        Scaled = new();
        DuplicatedCards = new();
    }

    internal static void RefreshAllPlayers()
    {
        EnsureRunScope();
        var run = RunManager.Instance?.DebugOnlyGetState();
        if (run?.Players == null)
            return;

        foreach (var player in run.Players)
        {
            if (PlayerHasBark(player))
                ApplyToAllOwnedPotions(player);
            else
                RestoreOwnedPotions(player);
        }
    }

    internal static bool PlayerHasBark(Player player)
    {
        if (player?.Relics == null)
            return false;

        foreach (var relic in player.Relics)
        {
            if (relic is SacredBarkRelic)
                return true;
        }
        return false;
    }

    internal static bool IsCardChoice(PotionModel potion) =>
        potion != null && CardChoicePotions.Contains(potion.GetType());

    internal static void SetPotionInUse(Player player, PotionModel potion)
    {
        if (player == null)
            return;

        if (!PotionInUse.TryGetValue(player, out var box))
        {
            box = new PotionBox();
            PotionInUse.Add(player, box);
        }
        box.Potion = potion;
    }

    internal static PotionModel GetPotionInUse(Player player)
    {
        if (player == null || !PotionInUse.TryGetValue(player, out var box))
            return null;
        return box.Potion;
    }

    internal static void ApplyToAllOwnedPotions(Player player)
    {
        if (player?.Potions == null || !PlayerHasBark(player))
            return;

        foreach (var potion in player.Potions)
            ApplyToPotion(potion);
    }

    internal static void RestoreOwnedPotions(Player player)
    {
        if (player?.Potions == null)
            return;

        foreach (var potion in player.Potions)
            RestorePotion(potion);
    }

    internal static void ApplyToPotion(PotionModel potion)
    {
        if (potion == null || Unaffected.Contains(potion.GetType()))
            return;

        var template = GetCanonicalPotion(potion.GetType());
        if (template == null || ReferenceEquals(potion, template))
            return;

        var canonical = GetCanonical(potion.GetType(), template);
        // 无论这次改没改成功，都把原型拉回原始值，避免主机面板跟着变。
        RestoreTemplate(template, canonical);

        if (potion.Owner == null || !PlayerHasBark(potion.Owner))
        {
            RestorePotion(potion);
            return;
        }

        if (Scaled.TryGetValue(potion, out _) && IsExactlyDoubled(potion, canonical))
            return;

        // 还和原型共用变量时，拒绝写入。
        if (!GivePotionItsOwnVars(potion, template))
        {
            RestoreTemplate(template, canonical);
            return;
        }

        foreach (var pair in canonical)
        {
            if (!potion.DynamicVars.TryGetValue(pair.Key, out var live) || live == null || pair.Value == 0m)
                continue;
            if (template.DynamicVars.TryGetValue(pair.Key, out var src) && ReferenceEquals(live, src))
                continue;

            var target = pair.Value * 2m;
            if (live.BaseValue != target)
                live.BaseValue = target;
        }

        RestoreTemplate(template, canonical);
        if (!Scaled.TryGetValue(potion, out _))
            Scaled.Add(potion, new object());
    }

    internal static void RestorePotion(PotionModel potion)
    {
        if (potion == null)
            return;

        var template = GetCanonicalPotion(potion.GetType());
        if (template == null || ReferenceEquals(potion, template))
            return;

        var canonical = GetCanonical(potion.GetType(), template);
        if (!GivePotionItsOwnVars(potion, template))
            return;

        foreach (var pair in canonical)
        {
            if (!potion.DynamicVars.TryGetValue(pair.Key, out var live) || live == null)
                continue;
            if (template.DynamicVars.TryGetValue(pair.Key, out var src) && ReferenceEquals(live, src))
                continue;
            if (live.BaseValue != pair.Value)
                live.BaseValue = pair.Value;
        }

        RestoreTemplate(template, canonical);
    }

    internal static async Task DuplicateChoiceCard(CardModel card, Player creator)
    {
        if (card == null || creator == null || !PlayerHasBark(creator))
            return;
        if (card.Owner != creator || card.Pile is not { Type: PileType.Hand })
            return;
        if (DuplicatedCards.TryGetValue(card, out _))
            return;

        var clone = card.CreateClone();
        DuplicatedCards.Add(card, new object());
        DuplicatedCards.Add(clone, new object());

        await CardPileCmd.AddGeneratedCardToCombat(
            clone,
            PileType.Hand,
            creator,
            CardPilePosition.Bottom);
    }

    private static void RestoreTemplate(PotionModel template, Dictionary<string, decimal> canonical)
    {
        foreach (var pair in canonical)
        {
            if (!template.DynamicVars.TryGetValue(pair.Key, out var src) || src == null)
                continue;
            if (src.BaseValue != pair.Value)
                src.BaseValue = pair.Value;
        }
    }

    private static bool IsExactlyDoubled(PotionModel potion, Dictionary<string, decimal> canonical)
    {
        foreach (var pair in canonical)
        {
            if (!potion.DynamicVars.TryGetValue(pair.Key, out var live) || live == null)
                continue;
            if (live.BaseValue != pair.Value * 2m)
                return false;
        }
        return true;
    }

    private static bool GivePotionItsOwnVars(PotionModel potion, PotionModel template)
    {
        if (ReferenceEquals(potion.DynamicVars, template.DynamicVars)
            && !InstallOwnVarSet(potion, template))
            return false;

        foreach (var key in EnumerateExistingKeys(template.DynamicVars))
        {
            if (!potion.DynamicVars.TryGetValue(key, out var live) || live == null)
                continue;
            if (!template.DynamicVars.TryGetValue(key, out var src) || !ReferenceEquals(live, src))
                continue;
            if (!TryReplaceVar(potion.DynamicVars, key, CloneVar(src)))
                return false;
        }

        return !ReferenceEquals(potion.DynamicVars, template.DynamicVars);
    }

    private static bool InstallOwnVarSet(PotionModel potion, PotionModel template)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        for (var type = potion.GetType(); type != null; type = type.BaseType)
        {
            foreach (var field in type.GetFields(flags))
            {
                var value = field.GetValue(potion);
                if (value == null || !ReferenceEquals(value, template.DynamicVars))
                    continue;

                var copy = MemberwiseClone(value);
                if (copy == null)
                    return false;

                field.SetValue(potion, copy);
                CopyInnerStorage(copy);
                return true;
            }
        }
        return false;
    }

    private static void CopyInnerStorage(object varSet)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        foreach (var field in varSet.GetType().GetFields(flags))
        {
            var value = field.GetValue(varSet);
            if (value is IDictionary dict)
            {
                var copied = (IDictionary)Activator.CreateInstance(dict.GetType());
                foreach (DictionaryEntry entry in dict)
                    copied[entry.Key] = entry.Value;
                field.SetValue(varSet, copied);
            }
            else if (value is IList list)
            {
                var copied = (IList)Activator.CreateInstance(list.GetType());
                foreach (var item in list)
                    copied.Add(item);
                field.SetValue(varSet, copied);
            }
        }
    }

    private static Dictionary<string, decimal> GetCanonical(Type potionType, PotionModel template)
    {
        if (Canonical.TryGetValue(potionType, out var map))
            return map;

        map = new Dictionary<string, decimal>();
        var canonicalVars = template.GetType()
            .GetProperty("CanonicalVars", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            ?.GetValue(template) as IEnumerable;

        if (canonicalVars != null)
        {
            foreach (var item in canonicalVars)
            {
                if (item is DynamicVar var && var.BaseValue != 0m)
                    map[var.Name] = var.BaseValue;
            }
        }

        if (map.Count == 0)
        {
            foreach (var key in EnumerateExistingKeys(template.DynamicVars))
            {
                if (template.DynamicVars.TryGetValue(key, out var src) && src != null && src.BaseValue != 0m)
                    map[key] = src.BaseValue;
            }
        }

        Canonical[potionType] = map;
        return map;
    }

    private static DynamicVar CloneVar(DynamicVar src)
    {
        return MemberwiseClone(src) as DynamicVar ?? new DynamicVar(src.Name, src.BaseValue);
    }

    private static object MemberwiseClone(object src)
    {
        return src.GetType()
            .GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.Invoke(src, null);
    }

    private static bool TryReplaceVar(object dynamicVars, string key, DynamicVar replacement)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        foreach (var field in dynamicVars.GetType().GetFields(flags))
        {
            var value = field.GetValue(dynamicVars);
            if (value is IDictionary dict && dict.Contains(key))
            {
                dict[key] = replacement;
                return true;
            }

            if (value is IList list)
            {
                for (var i = 0; i < list.Count; i++)
                {
                    if (list[i] is DynamicVar var && var.Name == key)
                    {
                        list[i] = replacement;
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private static PotionModel GetCanonicalPotion(Type potionType)
    {
        var method = typeof(ModelDb).GetMethods()
            .FirstOrDefault(m =>
                m.Name == "Potion"
                && m.IsGenericMethodDefinition
                && m.GetParameters().Length == 0);
        return method?.MakeGenericMethod(potionType).Invoke(null, null) as PotionModel;
    }

    private static IEnumerable<string> EnumerateExistingKeys(object dynamicVars)
    {
        if (dynamicVars == null)
            yield break;

        var keys = dynamicVars.GetType().GetProperty("Keys")?.GetValue(dynamicVars) as IEnumerable;
        if (keys == null)
            yield break;

        foreach (var key in keys)
        {
            if (key is string s && s.Length > 0)
                yield return s;
        }
    }
}

[HarmonyPatch]
public static class SacredBarkSyncPatches
{
    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterPotionProcured))]
    [HarmonyPostfix]
    public static void AfterPotionProcured(PotionModel potion)
    {
        if (potion?.Owner != null && SacredBarkRelic.PlayerHasBark(potion.Owner))
            SacredBarkRelic.ApplyToPotion(potion);
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.BeforePotionUsed))]
    [HarmonyPrefix]
    public static void BeforePotionUsed(PotionModel potion)
    {
        if (potion?.Owner == null)
            return;

        SacredBarkRelic.SetPotionInUse(potion.Owner, potion);
        if (SacredBarkRelic.PlayerHasBark(potion.Owner))
            SacredBarkRelic.ApplyToPotion(potion);
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterPotionUsed))]
    [HarmonyPostfix]
    public static void AfterPotionUsed(PotionModel potion)
    {
        if (potion?.Owner != null)
            SacredBarkRelic.SetPotionInUse(potion.Owner, null);
    }

    [HarmonyPatch(typeof(Player), nameof(Player.AddRelicInternal))]
    [HarmonyPostfix]
    public static void AfterAddRelic(Player __instance, RelicModel relic)
    {
        if (relic is SacredBarkRelic)
            SacredBarkRelic.ApplyToAllOwnedPotions(__instance);
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardGeneratedForCombat))]
    [HarmonyPostfix]
    public static void AfterChoiceCardGenerated(CardModel card, Player creator)
    {
        var potion = SacredBarkRelic.GetPotionInUse(creator);
        if (potion == null || !SacredBarkRelic.IsCardChoice(potion))
            return;
        if (creator == null || creator != potion.Owner)
            return;

        _ = SacredBarkRelic.DuplicateChoiceCard(card, creator);
    }
}