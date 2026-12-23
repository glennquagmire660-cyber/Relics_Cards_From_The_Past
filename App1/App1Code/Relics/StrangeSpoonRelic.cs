using System.Collections.Generic;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace App1.App1Code.Relics;

/// <summary>
/// 奇怪的勺子：消耗时有 Chance% 概率改为弃牌。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class StrangeSpoonRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Chance", 50m)];

    public override CardLocation ModifyCardPlayResultLocation(
        CardModel card,
        bool isAutoPlay,
        ResourceInfo resources,
        CardLocation cardLocation)
    {
        if (Owner == null || card.Owner != Owner)
            return cardLocation;

        // 只处理「将要进消耗堆」
        if ((int)cardLocation.pileType != 4)
            return cardLocation;

        // ★ 不要在这里 Flash()
        // ★ 不要在这里 NextInt（钩子可能被调用多次）

        if (!ShouldRedirectExhaust(card))
            return cardLocation;

        cardLocation.pileType = (PileType)3; // 弃牌
        return cardLocation;
    }

    private bool ShouldRedirectExhaust(CardModel card)
    {
        int chance = DynamicVars["Chance"].IntValue;
        if (chance <= 0) return false;
        if (chance >= 100) return true;

        string cardKey = card.Id.Entry;
        int act = Owner!.RunState.CurrentActIndex;
        int round = 0;
        try
        {
            round = Owner.Creature.CombatState?.RoundNumber ?? 0;
        }
        catch
        {
            // ignore
        }

        int seed = StableHash(cardKey);
        seed = Mix(seed, act);
        seed = Mix(seed, round);

        int roll = (seed & 0x7FFFFFFF) % 100;
        return roll < chance;
    }

    private static int StableHash(string? s)
    {
        if (string.IsNullOrEmpty(s))
            return 0;

        unchecked
        {
            int h = (int)2166136261u; // ★ 显式转 int，消除 CS0266
            foreach (char c in s)
                h = (h * 16777619) ^ c;
            return h;
        }
    }

    private static int Mix(int a, int b)
    {
        unchecked
        {
            return (a * 16777619) ^ b;
        }
    }
   
    }
