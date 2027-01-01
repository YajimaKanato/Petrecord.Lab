using Petrecord.Definition;

namespace Petrecord.Petria.Model
{
    /// <summary>ペトリアの個体ごとのModel</summary>
    public class IndividualModel
    {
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
        }

        /// <summary>
        /// 誕生を行うメソッド
        /// </summary>
        public void Born()
        {

        }

        /// <summary>
        /// 移動を行うメソッド
        /// </summary>
        /// <param name="position">更新後座標</param>
        /// <param name="direction">更新後正面ベクトル</param>
        public void Move(Vector2 position, Vector2 direction)
        {
            Position = position;
            Direction = direction;
        }

        /// <summary>
        /// 死滅を行うメソッド
        /// </summary>
        public void Dead()
        {

        }
    }   
}
