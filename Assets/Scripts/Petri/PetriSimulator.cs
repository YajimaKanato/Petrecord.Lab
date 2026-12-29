using System;
using System.Threading.Tasks;
using Petrecord.Definition;
using Petrecord.Petria.Definition;
using Petrecord.Petria.Model;

namespace Petrecord.Petri
{
    public sealed class PetriSimulator
    {
        /// <summary>ペトリ皿の状態</summary>
        readonly PetriModel _petriModel;
        readonly Random _random = new();

        public PetriSimulator(
            float radius,
            params SpeciesData[] speciesArray)
        {
            var speciesDict = new Repository<Species, SpeciesData>();
            foreach (var species in speciesArray)
            {
                if (species == null) continue;
                speciesDict.TryAdd(species.Species, species);
            }

            _petriModel = new(radius, speciesDict);
        }

        /// <summary>
        /// ペトリ皿の初期状態を作るメソッド
        /// </summary>
        /// <param name="individualModels">初期にペトリ皿にいる個体データ配列</param>
        /// <returns>実行タスク</returns>
        public async Task DefaultSetPetri(params IndividualModel[] individualModels)
        {
            foreach (var individual in individualModels)
            {
                if (individual == null) continue;
                await _petriModel.TryInjection(individual.Species, GetRandomInsidePosition());
            }
        }

        /// <summary>
        /// シミュレーションを進めるメソッド
        /// </summary>
        /// <param name="delta">進めた時間</param>
        public void Step(float delta)
        {

        }

        /// <summary>
        /// ペトリ皿内のランダムな座標を返すメソッド
        /// </summary>
        /// <returns>ペトリ皿内のランダムな座標</returns>
        Vector2 GetRandomInsidePosition()
        {
            var degree = _random.NextDouble() * 360.0;
            var radians = degree * (Math.PI / 180.0);

            // 円の面積に対して一様になるように中心からの距離を決める
            var distance = _petriModel.Radius * Math.Sqrt(_random.NextDouble());
            return new Vector2(
                (float)(distance * Math.Cos(radians)),
                (float)(distance * Math.Sin(radians)));
        }
    }
}
