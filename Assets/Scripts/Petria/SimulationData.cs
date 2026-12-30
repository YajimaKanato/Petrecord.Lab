using Petrecord.Definition;
using Petrecord.Petria.State;

namespace Petrecord.Petria.Definition
{
    /// <summary>ペトリアのシミュレーションに関するデータ</summary>
    public readonly struct SimulationData
    {
        /// <summary>移動速度</summary>
        public readonly float MoveSpeed;
        /// <summary>大きさ</summary>
        public readonly float Size;
        /// <summary>寿命</summary>
        public readonly LifeTime LifeTime;
        /// <summary>振る舞い</summary>
        public readonly Behavior Behavior;

        public SimulationData(
            float moveSpeed,
            float size,
            LifeTime lifeTime,
            Behavior behavior)
        {
            MoveSpeed = moveSpeed;
            Size = size;
            LifeTime = lifeTime;
            Behavior = behavior;
        }
    }
}
