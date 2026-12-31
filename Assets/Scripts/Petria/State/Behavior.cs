namespace Petrecord.Petria.State
{
    /// <summary>ステートごとの振る舞いの種類を持つデータ</summary>
    public readonly struct Behavior
    {
        public readonly BornType Born;
        public readonly MoveType Move;
        public readonly DeadType Dead;

        public Behavior(
            BornType born,
            MoveType move,
            DeadType dead)
        {
            Born = born;
            Move = move;
            Dead = dead;
        }
    }
}
