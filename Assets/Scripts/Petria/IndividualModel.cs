using System;
using Petrecord.Definition;
using Petrecord.Petria.State;

namespace Petrecord.Petria.Model
{
    /// <summary>ペトリアの個体ごとのModel</summary>
    public class IndividualModel
    {
        readonly StateMachine _stateMachine;
        /// <summary>識別ID</summary>
        public IndividualID IndividualID { get; }
        /// <summary>種別ID</summary>
        public Species Species { get; }
        /// <summary>現在座標</summary>
        public Vector2 Position { get; private set; }
        /// <summary>正面ベクトル</summary>
        public Vector2 Direction { get; private set; }
        /// <summary>生存時間</summary>
        public LifeTime LifeTimeElapsed { get; private set; }

        public IndividualModel(
            IndividualID individualID,
            Species species,
            Vector2 position,
            Vector2 direction,
            LifeTime lifeTimeElapsed)
        {

            IndividualID = individualID;
            Species = species;
            Position = position;
            Direction = direction;
            LifeTimeElapsed = lifeTimeElapsed;

            _stateMachine = StateMachineGenerator.GenerateStateMachine(this)
                ?? throw new InvalidOperationException();
        }

        /// <summary>
        /// 継続実行するメソッド
        /// </summary>
        /// <param name="delta">経過時間</param>
        public void Update(float delta)
        {
            _stateMachine?.Update(delta);
        }
    }   
}
