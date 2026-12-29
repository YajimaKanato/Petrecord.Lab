using Petrecord.Definition;

namespace Petrecord.Petria.Definition
{
    /// <summary>ペトリアの種別のデータを定義するクラス</summary>
    public class SpeciesData
    {
        /// <summary>種類</summary>
        public readonly Species Species;
        /// <summary>シミュレーションデータ</summary>
        public readonly SimulationData SimulationData;
        /// <summary>投入データ</summary>
        public readonly InjectionData InjectionData;

        public SpeciesData(
            Species species,
            SimulationData simulationData,
            InjectionData injectionData)
        {
            Species = species;
            SimulationData = simulationData;
            InjectionData = injectionData;
        }
    }
}
