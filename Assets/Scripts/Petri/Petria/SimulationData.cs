namespace Petrecord.Petria.Definition
{
    /// <summary>ペトリアのシミュレーションに関するデータ</summary>
    public readonly struct SimulationData
    {
        /// <summary>移動速度</summary>
        public readonly float MoveSpeed;
        /// <summary>大きさ</summary>
        public readonly float Size;

        public SimulationData(float moveSpeed, float size)
        {
            MoveSpeed = moveSpeed;
            Size = size;
        }
    }
}
