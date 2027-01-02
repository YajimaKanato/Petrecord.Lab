using System;
using Petrecord.Petria.Definition;
using Petrecord.Petria.Model;

namespace Petrecord.Petria.State
{
    /// <summary>ステート生成機能を持つクラス</summary>
    public static class StateMachineGenerator
    {
        /// <summary>
        /// ステートマシンを生成するメソッド
        /// </summary>
        /// <param name="model">生成するステートマシンを利用するペトリア個体</param>
        /// <returns>ステートマシン</returns>
        public static StateMachine GenerateStateMachine(IndividualModel model)
        {
            StateMachine stateMachine = null;
            if (model != null && SpeciesDictionary.TryGetSpeciesData(model.Species, out var data))
            {
                // 振る舞いを取得
                var behavior = data.SimulationData.Behavior;

                // IStateの配列を作成
                var states = new IState[(int)StateType.Count];
                foreach (var state in Enum.GetValues(typeof(StateType)) as StateType[])
                {
                    if (state == StateType.Count) continue;

                    var index = (int)state;
                    switch (state)
                    {
                        case StateType.Born:
                            states[index] = GenerateBornState(behavior.Born, model);
                            break;
                        case StateType.Move:
                            states[index] = GenerateMoveState(behavior.Move, model);
                            break;
                        case StateType.Dead:
                            states[index] = GenerateDeadState(behavior.Dead, model);
                            break;
                        default:
                            break;
                    }
                }
            }

            return stateMachine;
        }

        /// <summary>
        /// 誕生ステートを生成するメソッド
        /// </summary>
        /// <param name="type">誕生方法</param>
        /// <param name="model">ペトリア個体</param>
        /// <returns>誕生ステート</returns>
        static IState GenerateBornState(BornType type, IndividualModel model)
        {
            return type switch
            {
                BornType.Basic => new BornState(),
                _ => null
            };
        }

        /// <summary>
        /// 移動ステートを生成するメソッド
        /// </summary>
        /// <param name="type">移動方法</param>
        /// <param name="model">ペトリア個体</param>
        /// <returns>移動ステート</returns>
        static IState GenerateMoveState(MoveType type, IndividualModel model)
        {
            var move = new MoveState(model);
            switch(type)
            {
                case MoveType.Straight:
                    break;
                case MoveType.Curve:
                    break;
                case MoveType.Meandering:
                    break;
                default:
                    return null;
            };
            return move;
        }

        /// <summary>
        /// 死滅ステートを生成するメソッド
        /// </summary>
        /// <param name="type">死滅方法</param>
        /// <param name="model">ペトリア個体</param>
        /// <returns>死滅ステート</returns>
        static IState GenerateDeadState(DeadType type, IndividualModel model)
        {
            return type switch
            {
                DeadType.Basic => new DeadState(),
                _ => null
            };
        }
    }
}
