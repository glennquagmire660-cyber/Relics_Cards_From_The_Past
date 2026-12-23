using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace App1.App1Code.Rewards;

public sealed class BossRelicChoiceReward(Player player) : CustomReward(player)
{
    public List<RelicModel> Options { get; set; } = new();

    // 始终使用通用遗物奖励图标，避免原版遗物 PackedIconPath 在奖励槽失效
    protected override string IconPath =>
        "res://images/ui/reward_screen/reward_icon_relic.png";

    // 强制返回本地化描述，避免被原版遗物覆盖
    public override LocString Description
    {
        get
        {
            var loc = new LocString("gameplay_ui", "APP1-BOSS_RELIC_CHOICE");
            return loc;
        }
    }

    [CustomEnum] public static RewardType BossRelicChoice;

    protected override RewardType RewardType => BossRelicChoice;

    public override int RewardsSetIndex => 6;

    public override bool IsPopulated => Options.Count > 0;

    public override void Populate() { }

    public override void MarkContentAsSeen() { }

    public override SerializableReward ToSerializable()
    {
        return new SerializableReward
        {
            RewardType = BossRelicChoice
        };
    }

    public static BossRelicChoiceReward CreateFromSerializable(SerializableReward save, Player player)
    {
        return new BossRelicChoiceReward(player);
    }

    public override CreateRewardFromSave<CustomReward> DeserializeMethod => CreateFromSerializable;

    protected override async Task<bool> OnSelect()
    {
        var me = LocalContext.GetMe(Player.RunState);
        if (me != Player)
            return false;

        if (Options.Count == 0)
            return false;

        PreloadChoiceUi();

        var screen = NChooseARelicSelection.ShowScreen(Options);
        if (screen == null)
            return false;

        IEnumerable<RelicModel> selected;
        try
        {
            selected = await screen.RelicsSelected();
        }
        catch (TaskCanceledException)
        {
            return false;
        }

        var chosen = selected?.FirstOrDefault();
        if (chosen == null)
            return false;

        await RelicCmd.Obtain(chosen, Player);

        CustomMessageWrapper.Send(new BossRelicPickedMessage
        {
            PlayerNetId = Player.NetId,
            RelicEntry = chosen.Id.Entry.ToString()
        });

        return true;
    }

    static void PreloadChoiceUi()
    {
        ResourceLoader.Load("res://scenes/screens/choose_a_relic_selection_screen.tscn");
        ResourceLoader.Load("res://scenes/relics/relic_basic_holder.tscn");
        ResourceLoader.Load("res://scenes/ui/card_hover_tip.tscn");
    }
}