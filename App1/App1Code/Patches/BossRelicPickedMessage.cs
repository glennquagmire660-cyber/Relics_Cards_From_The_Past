using System.Linq;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.Runs;

namespace App1.App1Code;

public sealed class BossRelicPickedMessage : ICustomMessage
{
    public ulong PlayerNetId;
    public string RelicEntry = "";

    public bool ShouldBroadcast => true;

    public void Serialize(PacketWriter writer)
    {
        writer.WriteULong(PlayerNetId);
        writer.WriteString(RelicEntry);
    }

    public void Deserialize(PacketReader reader)
    {
        PlayerNetId = reader.ReadULong();
        RelicEntry = reader.ReadString();
    }

    public void HandleMessage(ulong senderId)
    {
        TaskHelper.RunSafely(Apply()); // 实参类型 'method group' 不可分配给形参类型 'System.Threading.Tasks.Task'
    }

    async System.Threading.Tasks.Task Apply()
    {
        var run = RunManager.Instance?.DebugOnlyGetState();
        if (run == null)
            return;

        var player = run.Players.FirstOrDefault(p => p.NetId == PlayerNetId);
        if (player == null)
            return;

        if (player.Relics.Any(r => r.Id.Entry.ToString() == RelicEntry))
            return;

        var proto = ModelDb.AllRelics.FirstOrDefault(r => r.Id.Entry.ToString() == RelicEntry);
        if (proto == null)
            return;

        await RelicCmd.Obtain(proto.ToMutable(), player);
    }
}