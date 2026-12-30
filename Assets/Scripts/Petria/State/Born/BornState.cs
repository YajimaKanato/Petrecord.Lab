namespace Petrecord.Petria.State
{
    /// <summary>誕生ステートの処理を定義したクラス</summary>
    public sealed class BornState : IState
    {
        public State CurrentState => State.Born;

        public void Entry()
        {
            
        }

        public void Exit()
        {
            
        }

        public State Update(float delta)
        {
            return CurrentState;
        }
    }
}
