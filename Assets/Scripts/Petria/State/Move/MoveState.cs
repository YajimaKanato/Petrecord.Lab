namespace Petrecord.Petria.State
{
    /// <summary>移動ステートの処理を定義したクラス</summary>
    public class MoveState : IState
    {
        public State CurrentState => State.Move;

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
