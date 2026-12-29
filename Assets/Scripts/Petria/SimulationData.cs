using Petrecord.Definition;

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

        public SimulationData(float moveSpeed, float size, LifeTime lifeTime)
        {
            MoveSpeed = moveSpeed;
            Size = size;
            LifeTime = lifeTime;
        }
    }
}
