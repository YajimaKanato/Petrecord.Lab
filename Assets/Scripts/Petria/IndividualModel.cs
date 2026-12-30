using System;
using Petrecord.Definition;
using Petrecord.Petria.State;

namespace Petrecord.Petria.Model
{
    /// <summary>ペトリアの個体ごとのModel</summary>
    public class IndividualModel
    {
        /// <summary>個体識別番号</summary>
        readonly IndividualID _individualID;
        /// <summary>ペトリアの種類</summary>
        readonly Species _species;
        /// <summary>状態管理オブジェクト</summary>
        readonly StateMachine _stateMachine;
        /// <summary>座標</summary>
        Vector2 _position;
        /// <summary>正面ベクトル</summary>
        Vector2 _direction;
        /// <summary>生存時間</summary>
        LifeTime _lifeTimeElapsed;

        #region プロパティ
        public IndividualID IndividualID => _individualID;
        public Species Species => _species;
        public Vector2 Position => _position;
        public Vector2 Direction => _direction;
        public LifeTime LifeTimeElapsed => _lifeTimeElapsed;
        #endregion

        public IndividualModel(
            IndividualID individualID,
            Species species,
            Vector2 position,
            Vector2 direction,
            LifeTime lifeTimeElapsed)
        {
            // if (stateMachine == null) throw new ArgumentNullException(nameof(stateMachine));

            _individualID = individualID;
            _species = species;
            // _stateMachine = stateMachine;
            _position = position;
            _direction = direction;
            _lifeTimeElapsed = lifeTimeElapsed;
        }

        /// <summary>
        /// 移動を行うメソッド
        /// </summary>
        /// <param name="position">更新後座標</param>
        /// <param name="direction">更新後正面ベクトル</param>
        public void Move(Vector2 position, Vector2 direction)
        {
            _position = position;
            _direction = direction;
        }
    }   
}
