using System;
using App1.App1Code.Patches;
using BaseLib.Config;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace App1.App1Code;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "App1";
    public const string ResPath = $"res://{ModId}";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        ModConfigRegistry.Register(ModId, new App1Config());

        // 预加载各角色能量图标，避免涅奥选项展示时 HoverTipFactory.ForEnergy 触发未缓存加载崩溃
        PreloadEnergyIcons();

        Harmony harmony = new(ModId);
        harmony.PatchAll();
        AncientSkipPatch.Apply(harmony);

        // 不要再手动 Patch。
        // NeowFourthOptionPatch 上已有 [HarmonyPatch(typeof(AncientEventModel), "GenerateInitialOptionsWrapper")]
        // PatchAll 会挂上。再手动挂一次会让 Postfix 跑两遍。
        Console.WriteLine("[App1] Initialize done, PatchAll applied");
    }

    static void PreloadEnergyIcons()
    {
        string[] candidates =
        {
            "res://images/packed/sprite_fonts/ironclad_energy_icon.png",
            "res://images/packed/sprite_fonts/silent_energy_icon.png",
            "res://images/packed/sprite_fonts/defect_energy_icon.png",
            "res://images/packed/sprite_fonts/necrobinder_energy_icon.png",
            "res://images/packed/sprite_fonts/regent_energy_icon.png",
            "res://images/packed/sprite_fonts/energy_icon.png"
        };

        foreach (var path in candidates)
        {
            try
            {
                if (ResourceLoader.Exists(path))
                {
                    var tex = ResourceLoader.Load(path);
                    Console.WriteLine("[App1] preloaded energy icon: " + path + " -> " + (tex != null));
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("[App1] energy icon preload failed for " + path + ": " + e.Message);
            }
        }
    }
}