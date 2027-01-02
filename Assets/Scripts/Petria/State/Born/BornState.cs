using Petrecord.Petria.Model;

namespace Petrecord.Petria.State
{
    /// <summary>誕生ステートの処理を定義したクラス</summary>
    public class BornState : IState
    {
        public StateType OwnState => StateType.Born;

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
