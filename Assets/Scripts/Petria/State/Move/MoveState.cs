namespace Petrecord.Petria.State
{
    /// <summary>移動ステートの処理を定義したクラス</summary>
    public class MoveState : IState
    {
        public StateType CurrentState => StateType.Move;

        public void Entry()
        {
            
        }

        public void Exit()
        {
            
        }

        public StateType Update(float delta)
        {
            return CurrentState;
        }
    }
}
