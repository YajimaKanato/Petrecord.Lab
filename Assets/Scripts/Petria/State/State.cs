using UnityEngine;

namespace Petrecord.Petria.State
{
    /// <summary>ペトリアのステートを定義する列挙型</summary>
    public enum State : byte
    {
        [InspectorName("誕生")] Born,
        [InspectorName("移動")] Move,
        [InspectorName("死滅")] Dead
    }
}
