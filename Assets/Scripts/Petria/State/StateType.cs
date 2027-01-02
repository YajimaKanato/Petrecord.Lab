using UnityEngine;

namespace Petrecord.Petria.State
{
    /// <summary>ペトリアのステートを定義する列挙型</summary>
    /// <remarks>配列のインデックス指定に使用可能</remarks>
    public enum StateType : byte
    {
        [InspectorName("誕生")] Born,
        [InspectorName("移動")] Move,
        [InspectorName("死滅")] Dead,
        [InspectorName("定義されたステートの個数")] Count
    }
}
