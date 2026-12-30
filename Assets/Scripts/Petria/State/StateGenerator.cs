using UnityEngine;

namespace Petrecord.Petria.State
{
    /// <summary>ステート生成機能を持つクラス</summary>
    public static class StateGenerator
    {
        /// <summary>
        /// ステートのインスタンスを生成するメソッド
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        public static IState GenerateState(State state)
        {
            return new MoveState();
        }
    }
}
