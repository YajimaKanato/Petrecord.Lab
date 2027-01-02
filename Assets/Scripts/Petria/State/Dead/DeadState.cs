using Petrecord.Petria.Model;

namespace Petrecord.Petria.State
{
    /// <summary>死滅ステートの処理を定義したクラス</summary>
    public class DeadState : IState
    {
        public StateType OwnState => StateType.Dead;

        public void Entry()
        {
            
        }

        public void Exit()
        {
            
        }

        public StateType Update(float delta)
        {
            return OwnState;
        }
    }
}
