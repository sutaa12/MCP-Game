using System;
using System.Collections.Generic;
using UnityEngine;
using Tetris.Core;

namespace Tetris.Core
{
    /// <summary>
    /// テトリスの盤面（グリッド）を管理するクラス
    /// 10列 x 20行のグリッドで、上側にバッファ行を持つ
    /// </summary>
    public class TetrisBoard
    {
        /// <summary>
        /// グリッドの幅（列数）
        /// </summary>
        public const int WIDTH = 10;

        /// <summary>
        /// グリッドの高さ（行数）
        /// </summary>
        public const int VISIBLE_HEIGHT = 20;

        /// <summary>
        /// バッファ行の数（上側に追加）
        /// </summary>
        private const int BUFFER_ROWS = 4;

        /// <summary>
        /// 実際のグリッドの高さ（表示行 + バッファ行）
        /// </summary>
        private const int TOTAL_HEIGHT = VISIBLE_HEIGHT + BUFFER_ROWS;

        /// <summary>
        /// グリッドの状態を保持する2次元配列
        /// [列][行]の順でアクセス
        /// </summary>
        private CellState[,] grid;

        /// <summary>
        /// 各セルの色情報を保持（確定済みブロック用）
        /// </summary>
        private Color[,] cellColors;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TetrisBoard()
        {
            grid = new CellState[WIDTH, TOTAL_HEIGHT];
            cellColors = new Color[WIDTH, TOTAL_HEIGHT];
            Clear();
        }

        /// <summary>
        /// 盤面をクリアする
        /// </summary>
        public void Clear()
        {
            for (int x = 0; x < WIDTH; x++)
            {
                for (int y = 0; y < TOTAL_HEIGHT; y++)
                {
                    grid[x, y] = CellState.Empty;
                    cellColors[x, y] = Color.clear;
                }
            }
        }

        /// <summary>
        /// 指定座標が有効範囲内かチェック
        /// </summary>
        /// <param name="x">列（0-9）</param>
        /// <param name="y">行（0-23、バッファ行含む）</param>
        /// <returns>有効な範囲内ならtrue</returns>
        public bool IsValidPosition(int x, int y)
        {
            return x >= 0 && x < WIDTH && y >= 0 && y < TOTAL_HEIGHT;
        }

        /// <summary>
        /// 指定座標のセル状態を取得
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        /// <returns>セルの状態。範囲外の場合はEmpty</returns>
        public CellState GetCell(int x, int y)
        {
            if (!IsValidPosition(x, y))
                return CellState.Empty;
            return grid[x, y];
        }

        /// <summary>
        /// 指定座標のセルにブロックを配置
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        /// <param name="color">ブロックの色</param>
        public void SetCell(int x, int y, Color color)
        {
            if (IsValidPosition(x, y))
            {
                grid[x, y] = CellState.Block;
                cellColors[x, y] = color;
            }
        }

        /// <summary>
        /// 指定座標のセルを空にする
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        public void ClearCell(int x, int y)
        {
            if (IsValidPosition(x, y))
            {
                grid[x, y] = CellState.Empty;
                cellColors[x, y] = Color.clear;
            }
        }

        /// <summary>
        /// 指定座標のセルの色を取得
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        /// <returns>セルの色</returns>
        public Color GetCellColor(int x, int y)
        {
            if (!IsValidPosition(x, y))
                return Color.clear;
            return cellColors[x, y];
        }

        /// <summary>
        /// テトリミノを配置できるかチェック
        /// </summary>
        /// <param name="shape">テトリミノの形状（4x4ローカルグリッド）</param>
        /// <param name="boardX">盤面上のX座標（左上角）</param>
        /// <param name="boardY">盤面上のY座標（左上角）</param>
        /// <returns>配置可能ならtrue</returns>
        public bool CanPlace(bool[] shape, int boardX, int boardY)
        {
            // 4x4ローカルグリッドをチェック
            for (int localY = 0; localY < 4; localY++)
            {
                for (int localX = 0; localX < 4; localX++)
                {
                    int index = localY * 4 + localX;
                    if (shape[index])
                    {
                        int worldX = boardX + localX;
                        int worldY = boardY + localY;

                        // 範囲外チェック
                        if (worldX < 0 || worldX >= WIDTH || worldY < 0)
                            return false;

                        // 上方向はバッファ行があるのでOK、下方向は範囲外ならNG
                        if (worldY >= TOTAL_HEIGHT)
                            return false;

                        // 既にブロックがある場合は配置不可
                        if (grid[worldX, worldY] == CellState.Block)
                            return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// テトリミノを盤面に配置（確定）
        /// </summary>
        /// <param name="shape">テトリミノの形状</param>
        /// <param name="boardX">盤面上のX座標</param>
        /// <param name="boardY">盤面上のY座標</param>
        /// <param name="color">ブロックの色</param>
        public void PlaceTetromino(bool[] shape, int boardX, int boardY, Color color)
        {
            for (int localY = 0; localY < 4; localY++)
            {
                for (int localX = 0; localX < 4; localX++)
                {
                    int index = localY * 4 + localX;
                    if (shape[index])
                    {
                        int worldX = boardX + localX;
                        int worldY = boardY + localY;

                        if (IsValidPosition(worldX, worldY))
                        {
                            SetCell(worldX, worldY, color);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 埋まった行を検出し、消去する
        /// </summary>
        /// <returns>消去した行数のリスト（複数行同時消去に対応）</returns>
        public List<int> ClearFullLines()
        {
            List<int> clearedRows = new List<int>();

            // 下から上に向かってチェック（バッファ行は除外）
            for (int y = 0; y < VISIBLE_HEIGHT; y++)
            {
                bool isFull = true;
                for (int x = 0; x < WIDTH; x++)
                {
                    if (grid[x, y] != CellState.Block)
                    {
                        isFull = false;
                        break;
                    }
                }

                if (isFull)
                {
                    clearedRows.Add(y);
                }
            }

            // 消去対象の行を削除し、上から詰める
            if (clearedRows.Count > 0)
            {
                // 消去フラグを設定（アニメーション用）
                foreach (int row in clearedRows)
                {
                    for (int x = 0; x < WIDTH; x++)
                    {
                        grid[x, row] = CellState.Clearing;
                    }
                }

                // 実際の削除は外部から呼ばれる（ClearClearingLines）
            }

            return clearedRows;
        }

        /// <summary>
        /// 消去中の行を実際に削除し、上から詰める
        /// </summary>
        public void ClearClearingLines()
        {
            // 消去中の行を削除
            for (int y = 0; y < VISIBLE_HEIGHT; y++)
            {
                if (grid[0, y] == CellState.Clearing)
                {
                    // この行より上の行をすべて下に詰める
                    for (int moveY = y; moveY < TOTAL_HEIGHT - 1; moveY++)
                    {
                        for (int x = 0; x < WIDTH; x++)
                        {
                            grid[x, moveY] = grid[x, moveY + 1];
                            cellColors[x, moveY] = cellColors[x, moveY + 1];
                        }
                    }

                    // 最上部を空にする
                    for (int x = 0; x < WIDTH; x++)
                    {
                        grid[x, TOTAL_HEIGHT - 1] = CellState.Empty;
                        cellColors[x, TOTAL_HEIGHT - 1] = Color.clear;
                    }

                    // 同じ行を再度チェック（連続消去に対応）
                    y--;
                }
            }
        }

        /// <summary>
        /// ゲームオーバーかどうかをチェック
        /// 新しいピースを配置できない位置までブロックが積み上がっている場合
        /// </summary>
        /// <returns>ゲームオーバーならtrue</returns>
        public bool IsGameOver()
        {
            // バッファ行の上部2行をチェック（新しいピースが出てくる位置）
            for (int y = TOTAL_HEIGHT - 2; y < TOTAL_HEIGHT; y++)
            {
                for (int x = 0; x < WIDTH; x++)
                {
                    if (grid[x, y] == CellState.Block)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 盤面の状態を取得（デバッグ用）
        /// </summary>
        /// <returns>盤面の状態を表す文字列</returns>
        public string GetDebugString()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int y = TOTAL_HEIGHT - 1; y >= 0; y--)
            {
                for (int x = 0; x < WIDTH; x++)
                {
                    sb.Append(grid[x, y] == CellState.Block ? "X" : ".");
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
