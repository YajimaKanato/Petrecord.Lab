namespace Petrecord.Petria.State
{
    /// <summary>ステートごとの振る舞いの種類を持つデータ</summary>
    public readonly struct Behavior
    {
        public readonly MoveType Move;

        public Behavior(MoveType move)
        {
            Move = move;
        }
    }
}
