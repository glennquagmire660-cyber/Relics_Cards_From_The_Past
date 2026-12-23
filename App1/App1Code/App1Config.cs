using BaseLib.Config;

namespace App1.App1Code;

[ConfigHoverTipsByDefault]
public sealed class App1Config : SimpleModConfig
{
    [ConfigSection("BossRelics")]
    public static bool BossRelicChoiceMode { get; set; } = true;

    [ConfigSection("Cards")]
    public static bool EnableCustomCards { get; set; } = true;

    [ConfigHoverTip]
    public static bool DisableVanillaCards { get; set; } = true;

    [ConfigHoverTip]
    public static bool CardMultiplayerBalance { get; set; } = true;

    [ConfigSection("Ancients")]
    public static bool SkipNonNeowAncients { get; set; } = true;
}

public static class App1HostSync
{
    public static bool? HostSyncedChoiceMode { get; set; }
    public static bool? HostSyncedSkipAncients { get; set; }
    public static bool EffectiveChoiceMode =>
        HostSyncedChoiceMode ?? App1Config.BossRelicChoiceMode;
    public static bool EffectiveSkipAncients =>
        HostSyncedSkipAncients ?? App1Config.SkipNonNeowAncients; 
}