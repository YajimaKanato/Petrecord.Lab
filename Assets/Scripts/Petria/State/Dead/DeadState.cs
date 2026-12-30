namespace Petrecord.Petria.State
{
    /// <summary>死滅ステートの処理を定義したクラス</summary>
    public class DeadState : IState
    {
        public State CurrentState => State.Dead;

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
