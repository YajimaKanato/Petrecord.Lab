using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Petrecord.Definition;
using Petrecord.Petria.Definition;
using Petrecord.Petria.Model;

namespace Petrecord.Petri
{
    /// <summary>ペトリ皿の状態を定義したクラス</summary>
    public class PetriModel
    {
        /// <summary>ペトリ皿の大きさ</summary>
        readonly float _radius;

        public float Radius => _radius;
        /// <summary>ペトリアの種別データを管理するコレクション</summary>
        readonly Repository<Species, SpeciesData> _speciesRepository;
        /// <summary>ペトリ皿内のペトリアを管理するコレクション</summary>
        readonly Repository<IndividualID, IndividualModel> _petriaRepository;

        /// <summary>
        /// 読み取り専用のペトリ皿の状況を取得するプロパティ
        /// </summary>
        public IReadOnlyDictionary<IndividualID, IndividualModel> PetriaRepository => _petriaRepository?.Dict;

        public PetriModel(
            float radius,
            Repository<Species, SpeciesData> speciesRepository)
        {
            if (radius == 0 || float.IsNaN(radius) || float.IsInfinity(radius))
                throw new ArgumentOutOfRangeException(nameof(radius));
            if (speciesRepository == null)
                throw new ArgumentNullException(nameof(speciesRepository));
            _radius = MathF.Abs(radius);
            _speciesRepository = speciesRepository;
            _petriaRepository = new();
        }

        /// <summary>
        /// ペトリ皿に新しいペトリアを投入するメソッド
        /// </summary>
        /// <param name="species">新しいペトリアの種類</param>
        /// <param name="position">投入する場所</param>
        /// <returns>投入したペトリアのデータ</returns>
        public async Task<IndividualModel> TryInjection(Species species, Vector2 position)
        {
            // 種が登録されていない
            if (!_speciesRepository.TryGetValue(species, out var speciesData))
                return null;

            // ペトリ皿の範囲外
            if (Vector2.SqrMagnitude(Vector2.Zero, position) > _radius * _radius)
                return null;

            // 新しいIDが生成できるまでループ
            IndividualID id;
            do
            {
                id = IndividualIDGenerator.GenerateID();
                await Task.Yield();
            } while (_petriaRepository.Contains(id));

            // 新しいペトリアを生成
            var model = new IndividualModel(id, species, position, Vector2.Up, new(0));
            return _petriaRepository.TryAdd(id, model) ? model : null;
        }
    }
}
