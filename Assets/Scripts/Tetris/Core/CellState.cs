using System;

namespace Tetris.Core
{
    /// <summary>
    /// グリッドセルの状態を表す列挙型
    /// </summary>
    public enum CellState
    {
        Empty,          // 空
        Block,          // ブロック（確定済み）
        Clearing        // 消去中（アニメーション中）
    }
}
