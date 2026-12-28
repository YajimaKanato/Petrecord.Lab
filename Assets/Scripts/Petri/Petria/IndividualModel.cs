using Petrecord.Petria.Definition;

namespace Petrecord.Petria.Model
{
    /// <summary>ペトリアの個体ごとのModel</summary>
    public class IndividualModel
    {
        /// <summary>個体識別番号</summary>
        IndividualID _individualID;
        /// <summary>ペトリアの種類</summary>
        Species _species;
        /// <summary>座標</summary>
        Vector2 _position;
        /// <summary>正面ベクトル</summary>
        Vector2 _direction;
        /// <summary>生存時間</summary>
        LifeTime _lifeTime;

        public IndividualModel(
            IndividualID individualID,
            Species species,
            Vector2 position,
            Vector2 direction,
            LifeTime lifeTime)
        {
            _individualID = individualID;
            _species = species;
            _position = position;
            _direction = direction;
            _lifeTime = lifeTime;
        }
    }   
}
