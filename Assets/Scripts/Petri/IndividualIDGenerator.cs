using Petrecord.Definition;

namespace Petrecord.Petri
{
    /// <summary>個体別IDを生成する機能を持つクラス</summary>
    public static class IndividualIDGenerator
    {
        static uint _id = 0;

        /// <summary>
        /// 個体別IDを生成するメソッド
        /// </summary>
        /// <returns>個体別ID</returns>
        public static IndividualID GenerateID()
        {
            return new IndividualID(_id++);
        }
    }
}
