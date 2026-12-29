using System.Collections.Generic;

namespace Petrecord.Petri
{
    /// <summary>辞書の機能を提供するクラス</summary>
    /// <typeparam name="TKey">キーの型パラメータ</typeparam>
    /// <typeparam name="TValue">値の型パラメータ</typeparam>
    public sealed class Repository<TKey, TValue>
    {
        readonly Dictionary<TKey, TValue> _dict = new();

        /// <summary>
        /// 読み取り専用辞書を取得するプロパティ
        /// </summary>
        public IReadOnlyDictionary<TKey, TValue> Dict => _dict;

        /// <summary>
        /// キーが存在するかを返すメソッド
        /// </summary>
        /// <param name="key">キー</param>
        /// <returns>キーが存在するかどうか</returns>
        public bool Contains(TKey key)
        {
            return _dict.ContainsKey(key);
        }

        /// <summary>
        /// 新しいデータを追加するメソッド
        /// </summary>
        /// <param name="key">キー</param>
        /// <param name="value">値</param>
        /// <returns>正常に追加できたか</returns>
        public bool TryAdd(TKey key, TValue value)
        {
            return _dict.TryAdd(key, value);
        }

        /// <summary>
        /// データを取得するメソッド
        /// </summary>
        /// <param name="key">キー</param>
        /// <param name="value">値</param>
        /// <returns>正常に取得できたか</returns>
        public bool TryGetValue(TKey key, out TValue value)
        {
            return _dict.TryGetValue(key, out value);
        }

        /// <summary>
        /// データを削除するメソッド
        /// </summary>
        /// <param name="key">削除するデータのキー</param>
        /// <returns>正常に削除できたか</returns>
        public bool TryRemove(TKey key)
        {
            return _dict.Remove(key);
        }
    }
}
