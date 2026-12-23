using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace App1.App1Code.Relics;

/// <summary>
/// 日晷：每洗牌 Shuffles 次，获得 Energy 点费用。
/// </summary>
[Pool(typeof(SharedRelicPool))]
public class SundialRelic : App1Relic
{
    private bool _isActivating;
    private int _shuffleCount;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override bool ShouldReceiveCombatHooks => true;

    public override bool ShowCounter => true;

    public override int DisplayAmount
    {
        get
        {
            if (IsActivating)
                return DynamicVars["Shuffles"].IntValue;
            return ShuffleCount % DynamicVars["Shuffles"].IntValue;
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Shuffles", 3m),
        new EnergyVar(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.ForEnergy(this)];

    private bool IsActivating
    {
        get => _isActivating;
        set
        {
            AssertMutable();
            _isActivating = value;
            InvokeDisplayAmountChanged();
        }
    }

    [SavedProperty]
    public int ShuffleCount
    {
        get => _shuffleCount;
        set
        {
            AssertMutable();
            _shuffleCount = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override async Task AfterShuffle(
        PlayerChoiceContext choiceContext,
        Player shuffler)
    {
        if (Owner == null || shuffler != Owner)
            return;

        ShuffleCount++;
        int need = DynamicVars["Shuffles"].IntValue;
        if (ShuffleCount % need != 0)
            return;

        TaskHelper.RunSafely(DoActivateVisuals());
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
    }

    private async Task DoActivateVisuals()
    {
        IsActivating = true;
        Flash();
        await Cmd.Wait(1f, false);
        IsActivating = false;
    }
}