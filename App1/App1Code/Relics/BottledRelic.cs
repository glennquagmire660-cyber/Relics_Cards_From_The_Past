using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace App1.App1Code.Relics;

[Pool(typeof(SharedRelicPool))]
public class BottledFlameRelic : App1BottleRelic
{
    public BottledFlameRelic() : base((CardType)1) { } // 攻击
}

[Pool(typeof(SharedRelicPool))]
public class BottledLightningRelic : App1BottleRelic
{
    public BottledLightningRelic() : base((CardType)2) { } // 技能，以枚举为准
}

[Pool(typeof(SharedRelicPool))]
public class BottledTornadoRelic : App1BottleRelic
{
    public BottledTornadoRelic() : base((CardType)3) { } // 能力
}