using System.Collections.Generic;
using Petrecord.Definition;

namespace Petrecord.Petria.Definition
{
    /// <summary>種別データを管理するクラス</summary>
    public static class SpeciesDictionary
    {
        static Dictionary<Species, SpeciesData> _speciesDict;

        /// <summary>種別データベースが利用可能かを返すプロパティ</summary>
        static bool IsAvailable => _speciesDict != null;

        /// <summary>
        /// 種族が登録されているかを取得するメソッド
        /// </summary>
        /// <param name="species">登録確認をする種族</param>
        /// <returns>種族が老録されているかどうか</returns>
        public static bool Contains(Species species)
        {
            return IsAvailable && _speciesDict.ContainsKey(species);
        }

        /// <summary>
        /// 種別データを登録するメソッド
        /// </summary>
        /// <param name="species">種族</param>
        /// <param name="data">種別データ</param>
        /// <returns>正常に登録できたかどうか</returns>
        public static bool TryAddSpecies(Species species, SpeciesData data)
        {
            if (!IsAvailable) _speciesDict = new();
            return _speciesDict.TryAdd(species, data);
        }

        /// <summary>
        /// 種別データを取得するメソッド
        /// </summary>
        /// <param name="species">データを取得したい種族</param>
        /// <param name="data">種別データ</param>
        /// <returns>正常に取得できたかどうか</returns>
        public static bool TryGetSpeciesData(Species species, out SpeciesData data)
        {
            data = null;
            return IsAvailable && _speciesDict.TryGetValue(species, out data);
        }

        /// <summary>
        /// 種別データを削除するメソッド
        /// </summary>
        /// <param name="species">削除したい種族</param>
        /// <returns>正常に削除できたか</returns>
        public static bool TryRemoveSpecies(Species species)
        {
            return IsAvailable && _speciesDict.Remove(species);
        }

        /// <summary>
        /// 種別データをすべて削除するメソッド
        /// </summary>
        public static void Clear()
        {
            _speciesDict.Clear();
            _speciesDict = null;
        }
    }
}
