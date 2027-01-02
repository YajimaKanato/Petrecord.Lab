using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Petrecord.Definition;
using Petrecord.Petria.Definition;
using Petrecord.Petria.Model;

namespace Petrecord.Petri
{
    /// <summary>ペトリ皿の状態を定義したクラス</summary>
    public class PetriModel
    {
        readonly Random _random = new();
        /// <summary>ペトリ皿内のペトリアを管理するコレクション</summary>
        readonly Dictionary<IndividualID, IndividualModel> _petriaRepository;
        /// <summary>ペトリ皿の大きさ</summary>
        public float Radius { get; private set; }

        public PetriModel(float radius)
        {
            if (radius == 0 || float.IsNaN(radius) || float.IsInfinity(radius))
                throw new ArgumentOutOfRangeException(nameof(radius));
            Radius = MathF.Abs(radius);
            _petriaRepository = new();
        }

        /// <summary>
        /// ペトリ皿に新しいペトリアを投入するメソッド
        /// </summary>
        /// <param name="species">新しいペトリアの種類</param>
        /// <param name="position">投入する場所</param>
        /// <returns>投入したペトリアのデータ</returns>
        public async Task<IndividualModel> TryInject(Species species, Vector2 position, CancellationToken token)
        {
            // 種が登録されていない
            if (!SpeciesDictionary.TryGetSpeciesData(species, out var speciesData))
                return null;

            // ペトリ皿の範囲外
            if (Vector2.SqrMagnitude(Vector2.Zero, position) > Radius * Radius)
                return null;

            // 新しいIDが生成できるまでループ
            IndividualID id;
            while (true)
            {
                // キャンセル
                token.ThrowIfCancellationRequested();

                // 重複なしIDを生成
                id = IndividualIDGenerator.GenerateID();
                if (!_petriaRepository.ContainsKey(id)) break;

                // キャンセル
                token.ThrowIfCancellationRequested();
                await Task.Yield();
            }

            // 新しいペトリアを生成
            var direction = Vector2.RandomNormalizedDirection(_random);
            var model = new IndividualModel(id, species, position, direction, new(0));
            return _petriaRepository.TryAdd(id, model) ? model : null;
        }

        public async void Update(float delta)
        {
            foreach(var model in _petriaRepository.Values)
            {
                model?.Update(delta);
            }
        }
    }
}
