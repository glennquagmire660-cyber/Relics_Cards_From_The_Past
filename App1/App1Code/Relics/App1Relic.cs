using BaseLib.Abstracts;
using BaseLib.Extensions;
using App1.App1Code.Extensions;

namespace App1.App1Code.Relics;

/// <summary>
/// This is the base class for your mod's relics.
/// </summary>
public abstract class App1Relic : CustomRelicModel
{
    public override string PackedIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();

    protected override string BigIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}