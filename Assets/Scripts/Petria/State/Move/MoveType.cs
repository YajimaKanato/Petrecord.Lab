using UnityEngine;

namespace Petrecord.Petria.State
{
    /// <summary>移動方法の種類を定義した列挙型</summary>
    public enum MoveType : byte
    {
        [InspectorName("直進")] Straight,
        [InspectorName("曲線")] Curve,
        [InspectorName("蛇行")] Meandering,
    }
}
