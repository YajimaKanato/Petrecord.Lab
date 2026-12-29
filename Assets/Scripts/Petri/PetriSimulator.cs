using System;
using System.Threading;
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
        Task _injectTask;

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
                var position = Vector2.RandomNormalizedDirection(_random) * (float)(_petriModel.Radius * Math.Sqrt(_random.NextDouble()));
                await TryInject(individual.Species, position);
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
        /// ペトリアを投入するメソッド
        /// </summary>
        /// <param name="species">種類</param>
        /// <param name="position">座標</param>
        /// <param name="token">キャンセルトークン</param>
        /// <returns>実行タスク</returns>
        /// <exception cref="InvalidOperationException">タスクが実行中</exception>
        public async Task TryInject(
            Species species,
            Vector2 position,
            CancellationToken token = default)
        {
            // タスク実行中
            if (_injectTask is { IsCompleted: false })
            {
                throw new InvalidOperationException();
            }

            _injectTask = InjectWithTimeoutAsync(species, position, token);
            await _injectTask;
        }

        /// <summary>
        /// タイムアウトか投入完了を待つメソッド
        /// </summary>
        /// <param name="species">種類</param>
        /// <param name="position">座標</param>
        /// <param name="token">キャンセルトークン</param>
        /// <returns>実行タスク</returns>
        async Task InjectWithTimeoutAsync(
            Species species,
            Vector2 position,
            CancellationToken token)
        {
            // 使い捨てトークンソースにキャンセル時間を設定
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
            cts.CancelAfter(TimeSpan.FromSeconds(1));

            IndividualModel model = null;
            try
            {
                model = await _petriModel.TryInject(species, position, cts.Token);
            }
            catch (OperationCanceledException oce)
            {

            }
            catch (Exception e)
            {

            }
        }
    }
}
