using System;
using Petrecord.Petria.Model;

namespace Petrecord.Petria.State
{
    /// <summary>移動ステートの処理を定義したクラス</summary>
    public class MoveState : IState
    {
        public event Action OnMove;
        public StateType OwnState => StateType.Move;

        public MoveState(IndividualModel model)
        {
        }

        public void Entry()
        {
            
        }

        public void Exit()
        {
            
        }

        public StateType Update(float delta)
        {
            OnMove?.Invoke();
            return OwnState;
        }
    }
}
