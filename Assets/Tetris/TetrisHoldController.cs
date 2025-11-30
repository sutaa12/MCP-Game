using UnityEngine;

namespace TetrisGame
{
    /// <summary>
    /// ホールド機能を管理するクラス
    /// </summary>
    public class TetrisHoldController
    {
        public TetrominoType? HeldTetromino { get; private set; }
        public bool CanHold { get; set; } = true;

        /// <summary>
        /// ホールドを実行する。
        /// </summary>
        /// <param name="current">現在落下中のテトリミノ</param>
        /// <returns>以前ホールドされていたテトリミノ。なければ null。</returns>
        public TetrominoType? Hold(TetrominoType current)
        {
            if (!CanHold) return current; // ホールド済みなら何もしない（あるいは呼び出し元でチェック）

            TetrominoType? previous = HeldTetromino;
            HeldTetromino = current;
            CanHold = false;

            return previous;
        }

        public void Reset()
        {
            HeldTetromino = null;
            CanHold = true;
        }
    }
}
