using Petrecord.Definition;

namespace Petrecord.Petria.Definition
{
    /// <summary>投入に関するデータ</summary>
    public readonly struct InjectionData
    {
        /// <summary>投入にかかるコスト</summary>
        public readonly Petrin Cost;

        public InjectionData(Petrin cost)
        {
            Cost = cost;
        }
    }
}
