using System;
using System.Collections.Generic;
using System.Linq;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;

// CardFactory / CardCreationOptions 命名空间以 ILSpy 为准

namespace App1.App1Code.Relics;

/// <summary>
/// 问号牌：符合条件的卡牌奖励额外增加 1 个选项。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class QuestionCardRelic : App1Relic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override bool TryModifyCardRewardOptions(
        Player player,
        List<CardCreationResult> options,
        CardCreationOptions creationOptions)
    {
        if (player != Owner)
            return false;

        // ClassicMode: 需要 Flags 含 128（多为标准战斗卡牌奖励）
        if (!creationOptions.Flags.HasFlag((CardCreationFlags)128))
            return false;

        var existingIds = options
            .Select(o => o.originalCard.Id)
            .ToHashSet();

        Func<CardModel, bool>? baseFilter = creationOptions.CardPoolFilter;

        var extraOptions = new CardCreationOptions(
            creationOptions.CardPools,
            (CardCreationSource)3,
            creationOptions.RarityOdds,
            c => !existingIds.Contains(c.Id) && (baseFilter?.Invoke(c) ?? true)
        ).WithFlags((CardCreationFlags)26);

        var extra = CardFactory.CreateForReward(player, 1, extraOptions).FirstOrDefault();
        if (extra == null)
            return false;

        options.Add(extra);
        Flash();
        return true;
    }
}