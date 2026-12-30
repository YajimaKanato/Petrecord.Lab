using System;

namespace Petrecord.Petria.State
{
    /// <summary>ペトリアの行動を管理するステートマシン</summary>
    public sealed class StateMachine
    {
        /// <summary>現在ステート</summary>
        IState _currentState;

        public StateMachine(State startState)
        {
            ChangeState(startState);
        }

        /// <summary>
        /// 継続実行を行うメソッド
        /// </summary>
        /// <param name="delta">経過時間</param>
        public void Update(float delta)
        {
            if (_currentState == null) return;
            var result = _currentState.Update(delta);

            if (result != _currentState.CurrentState)
            {
                ChangeState(result);
            }
        }
        
        /// <summary>
        /// ステートを変更するメソッド
        /// </summary>
        /// <param name="next">次のステート</param>
        void ChangeState(State next)
        {
            _currentState?.Exit();

            // TODO:ステート生成

            _currentState?.Entry();
        }
    }
}
