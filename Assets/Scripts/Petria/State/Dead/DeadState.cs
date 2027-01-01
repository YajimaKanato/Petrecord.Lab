namespace Petrecord.Petria.State
{
    /// <summary>死滅ステートの処理を定義したクラス</summary>
    public class DeadState : IState
    {
        public StateType CurrentState => StateType.Dead;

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
