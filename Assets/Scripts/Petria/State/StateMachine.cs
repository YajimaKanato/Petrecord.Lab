using System;

namespace Petrecord.Petria.State
{
    /// <summary>ペトリアの行動を管理するステートマシン</summary>
    public sealed class StateMachine
    {
        /// <summary>現在ステート</summary>
        IState _currentState;
        /// <summary>ステートのキャッシュ</summary>
        IState[] _cacheStates;

        public StateMachine(params IState[] caches)
        {
            _cacheStates = caches.Clone() as IState[] 
                ?? throw new InvalidCastException(nameof(caches));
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
        public void ChangeState(StateType next)
        {
            // キャッシュ配列外のステートなら早期return
            if ((int)next >= _cacheStates.Length) return;

            // ステートから出る
            _currentState?.Exit();

            // ステート切り替え
            _currentState = _cacheStates[(int)next];

            // ステートに入る
            _currentState?.Entry();
        }
    }
}
