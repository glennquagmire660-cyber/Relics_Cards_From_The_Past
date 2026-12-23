using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Runs; // SavedProperty 所在命名空间以编译为准

namespace App1.App1Code.Relics;

/// <summary>
/// 御守：可抵消若干次获得的诅咒。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class OmamoriRelic : App1Relic
{
    private int _remainingNegates = 2;

    /// <summary>普通品质 → 进原版普通遗物掉落。</summary>
    public override RelicRarity Rarity => RelicRarity.Common;

    public override bool ShowCounter => true;

    public override int DisplayAmount => RemainingNegates;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Negates", 2m)];

    [SavedProperty]
    public int RemainingNegates
    {
        get => _remainingNegates;
        set
        {
            AssertMutable();
            _remainingNegates = value;
            decimal n = Math.Max(0, value);
            DynamicVars["Negates"].BaseValue = n;
            if (CanonicalInstance != null && !ReferenceEquals(CanonicalInstance, this))
                CanonicalInstance.DynamicVars["Negates"].BaseValue = n;

            // 0 次时灰掉（RelicStatus 以游戏枚举为准；2 多为 Disabled）
            Status = n > 0 ? (RelicStatus)0 : (RelicStatus)2;
            InvokeDisplayAmountChanged();
        }
    }

    /// <summary>
    /// 返回 false = 阻止加入牌组（抵消诅咒）。
    /// CardType 5 在 ClassicMode 中为诅咒；若有 CardType.Curse 请改用枚举。
    /// </summary>
    public override bool ShouldAddToDeck(CardModel card)
    {
        if (card.Owner != Owner)
            return true;
        if ((int)card.Type != 5) // Curse
            return true;
        if (RemainingNegates <= 0)
            return true;

        return false;
    }

    public override Task AfterAddToDeckPrevented(CardModel card)
    {
        if (card.Owner != Owner)
            return Task.CompletedTask;
        if ((int)card.Type != 5)
            return Task.CompletedTask;
        if (RemainingNegates <= 0)
            return Task.CompletedTask;

        RemainingNegates--;
        Flash();
        return Task.CompletedTask;
    }
}