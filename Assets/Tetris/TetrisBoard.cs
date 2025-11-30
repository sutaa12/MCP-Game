using UnityEngine;
using System.Collections.Generic;

namespace TetrisGame
{
    /// <summary>
    /// テトリスの盤面状態を管理するクラス
    /// 10x24 のグリッドを持つ (縦20 + バッファ4)
    /// </summary>
    public class TetrisBoard : MonoBehaviour
    {
        public int Width = 10;
        public int Height = 24; // 20 visible + 4 buffer
        public int VisibleHeight = 20;

        // 0 = Empty, >0 = (TetrominoType + 1)
        private int[,] _grid;

        public TetrominoData Data; // Inspectorで設定、またはManagerから渡す

        private void Awake()
        {
            _grid = new int[Width, Height];
        }

        public void Initialize()
        {
            _grid = new int[Width, Height];
        }

        /// <summary>
        /// 指定位置が有効（空いている）か確認する
        /// </summary>
        public bool IsValidPosition(Vector2Int[] cells, Vector2Int position)
        {
            foreach (var cell in cells)
            {
                Vector2Int pos = cell + position;

                // 境界チェック
                if (pos.x < 0 || pos.x >= Width || pos.y < 0)
                {
                    return false;
                }

                // 上部はバッファなので、y >= Height は許容しない（通常ありえないが）
                if (pos.y >= Height)
                {
                    // 画面外の上側は、壁ではないが、配置できない場所とするか？
                    // 通常はスポーン時にチェックする。
                    // ここでは単に範囲外ならfalse
                    return false;
                }

                // 既にブロックがあるか
                if (_grid[pos.x, pos.y] != 0)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// テトリミノを盤面に固定する
        /// </summary>
        public void PlaceTetromino(Vector2Int[] cells, Vector2Int position, TetrominoType type)
        {
            int typeIndex = (int)type + 1;
            foreach (var cell in cells)
            {
                Vector2Int pos = cell + position;
                if (pos.x >= 0 && pos.x < Width && pos.y >= 0 && pos.y < Height)
                {
                    _grid[pos.x, pos.y] = typeIndex;
                }
            }
        }

        /// <summary>
        /// 揃ったラインを消去し、消去したライン数を返す
        /// </summary>
        public int ClearLines()
        {
            int linesCleared = 0;

            // 下から順にチェック
            for (int y = 0; y < Height; y++)
            {
                if (IsLineFull(y))
                {
                    ClearLine(y);
                    ShiftRowsDown(y);
                    linesCleared++;
                    y--; // 同じ行を再チェック（落ちてきた行）
                }
            }

            return linesCleared;
        }

        private bool IsLineFull(int y)
        {
            for (int x = 0; x < Width; x++)
            {
                if (_grid[x, y] == 0) return false;
            }
            return true;
        }

        private void ClearLine(int y)
        {
            for (int x = 0; x < Width; x++)
            {
                _grid[x, y] = 0;
            }
        }

        private void ShiftRowsDown(int startY)
        {
            for (int y = startY; y < Height - 1; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    _grid[x, y] = _grid[x, y + 1];
                }
            }
            // 最上段を空にする
            for (int x = 0; x < Width; x++)
            {
                _grid[x, Height - 1] = 0;
            }
        }

        /// <summary>
        /// ゲームオーバー判定（スポーン位置が埋まっている、あるいはロック後にバッファエリアを超えているなど）
        /// ここでは簡易的に、ロックされたブロックが可視領域を超えて溢れているかを判定するロジックはManagerで行う想定。
        /// </summary>
        public bool IsGameOver()
        {
            // バッファエリア（20行目以上）にブロックがあるか？
            // ただし、通常のテトリスでは「新しいピースが置けない」時がゲームオーバー。
            // ここでは単純に「最上部付近まで埋まっているか」を返すか、
            // ManagerがIsValidPositionで判定する。
            // なのでこのメソッドは一旦使わないかもしれないが、念のため用意。
            return false;
        }

        public int GetCell(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height) return 0;
            return _grid[x, y];
        }
    }
}
