using Petrecord.Petria.Model;

namespace Petrecord.Petria.State
{
    /// <summary>誕生ステートの処理を定義したクラス</summary>
    public class BornState : IState
    {
        protected IndividualModel _model;

        public StateType CurrentState => StateType.Born;

        public BornState(IndividualModel model)
        {
            _model = model;
        }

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
