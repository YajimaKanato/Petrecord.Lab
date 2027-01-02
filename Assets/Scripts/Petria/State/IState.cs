namespace Petrecord.Petria.State
{
    /// <summary>ステートの基本機能を定義するインターフェース</summary>
    public interface IState
    {
        /// <summary>自身のステートを取得するプロパティ</summary>
        StateType OwnState { get; }
        /// <summary>このステートに入った時の処理を実行するメソッド</summary>
        void Entry();
        /// <summary>継続的に実行されるメソッド</summary>
        /// <param name="delta">経過時間</param>
        /// <returns>次のステート</returns>
        StateType Update(float delta);
        /// <summary>このステートを出る時の処理を実行するメソッド</summary>
        void Exit();
    }
}
