using System;
using Tetris.Core;
using Tetris.Data;

namespace Tetris.Controller
{
    /// <summary>
    /// ホールド（Hold）機能を管理するクラス
    /// 1ターンに1回だけホールドできる制限を管理
    /// </summary>
    public class TetrisHoldController
    {
        /// <summary>
        /// ホールド中のテトリミノデータ
        /// </summary>
        private TetrominoData heldTetromino;

        /// <summary>
        /// 現在のターンでホールドを使用済みかどうか
        /// </summary>
        private bool hasUsedHoldThisTurn;

        /// <summary>
        /// ホールドされたテトリミノの種類を取得
        /// </summary>
        /// <returns>ホールド中のテトリミノデータ。ない場合はnull</returns>
        public TetrominoData GetHeldTetromino()
        {
            return heldTetromino;
        }

        /// <summary>
        /// ホールドが使用可能かどうか
        /// </summary>
        /// <returns>使用可能ならtrue</returns>
        public bool CanUseHold()
        {
            return !hasUsedHoldThisTurn;
        }

        /// <summary>
        /// ホールドを実行する
        /// </summary>
        /// <param name="currentTetromino">現在のテトリミノ</param>
        /// <returns>ホールドから返されるテトリミノ（ホールドが空の場合はnull）</returns>
        public TetrominoData Hold(TetrominoData currentTetromino)
        {
            if (!CanUseHold() || currentTetromino == null)
                return null;

            TetrominoData returnTetromino = heldTetromino;
            heldTetromino = currentTetromino;
            hasUsedHoldThisTurn = true;

            return returnTetromino;
        }

        /// <summary>
        /// 新しいピースが生成されたときに呼ばれる（ホールド使用フラグをリセット）
        /// </summary>
        public void OnNewPieceSpawned()
        {
            hasUsedHoldThisTurn = false;
        }

        /// <summary>
        /// ホールドをクリアする
        /// </summary>
        public void Clear()
        {
            heldTetromino = null;
            hasUsedHoldThisTurn = false;
        }
    }
}
