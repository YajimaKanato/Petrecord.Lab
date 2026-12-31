using Petrecord.Petria.Model;

namespace Petrecord.Petria.State
{
    /// <summary>誕生ステートの処理を定義したクラス</summary>
    public class BornState : IState
    {
        protected IndividualModel _model;

        public State CurrentState => State.Born;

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

        public State Update(float delta)
        {
            return CurrentState;
        }
    }
}
