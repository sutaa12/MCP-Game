using UnityEngine;
using System.Collections.Generic;

namespace TetrisGame
{
    /// <summary>
    /// テトリミノの種類
    /// </summary>
    public enum TetrominoType
    {
        I, O, T, S, Z, J, L
    }

    /// <summary>
    /// 回転の状態 (0, 1, 2, 3) = (0, 90, 180, 270)
    /// </summary>
    public enum RotationState
    {
        Deg0 = 0,
        Deg90 = 1,
        Deg180 = 2,
        Deg270 = 3
    }

    /// <summary>
    /// グリッド上のセルの状態
    /// </summary>
    public enum CellType
    {
        Empty,
        Wall,
        Block
    }

    /// <summary>
    /// SRS (Super Rotation System) のキックデータ定義
    /// </summary>
    public static class SRSTables
    {
        // JLSTZ 用のウォールキックデータ
        // [回転前状態, 回転方向(0=左, 1=右)] -> テストケース(5つ)
        // 簡易化のため、(fromState, toState) の辞書、あるいは配列で管理
        
        // オフセットは (x, y)
        // 0->1 (Right): (0,0), (-1,0), (-1,1), (0,-2), (-1,-2)
        // ...
        // ここでは実装を簡単にするため、GetKicks メソッドで返す形にします。

        /// <summary>
        /// 指定した回転変化におけるテストケースを取得します。
        /// </summary>
        /// <param name="type">テトリミノの種類</param>
        /// <param name="from">回転前の状態</param>
        /// <param name="to">回転後の状態</param>
        /// <returns>試行すべきオフセットのリスト</returns>
        public static Vector2Int[] GetWallKicks(TetrominoType type, int from, int to)
        {
            if (type == TetrominoType.O) return new Vector2Int[] { Vector2Int.zero };
            if (type == TetrominoType.I) return GetIKicks(from, to);
            return GetJLSTZKicks(from, to);
        }

        private static Vector2Int[] GetJLSTZKicks(int from, int to)
        {
            // 0->1 (Right)
            if (from == 0 && to == 1) return new[] { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(-1, 1), new Vector2Int(0, -2), new Vector2Int(-1, -2) };
            // 1->0 (Left)
            if (from == 1 && to == 0) return new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, -1), new Vector2Int(0, 2), new Vector2Int(1, 2) };
            
            // 1->2 (Right)
            if (from == 1 && to == 2) return new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, -1), new Vector2Int(0, 2), new Vector2Int(1, 2) };
            // 2->1 (Left)
            if (from == 2 && to == 1) return new[] { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(-1, 1), new Vector2Int(0, -2), new Vector2Int(-1, -2) };

            // 2->3 (Right)
            if (from == 2 && to == 3) return new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(0, -2), new Vector2Int(1, -2) };
            // 3->2 (Left)
            if (from == 3 && to == 2) return new[] { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(-1, -1), new Vector2Int(0, 2), new Vector2Int(-1, 2) };

            // 3->0 (Right)
            if (from == 3 && to == 0) return new[] { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(-1, -1), new Vector2Int(0, 2), new Vector2Int(-1, 2) };
            // 0->3 (Left)
            if (from == 0 && to == 3) return new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(0, -2), new Vector2Int(1, -2) };

            return new[] { Vector2Int.zero };
        }

        private static Vector2Int[] GetIKicks(int from, int to)
        {
            // 0->1
            if (from == 0 && to == 1) return new[] { new Vector2Int(0, 0), new Vector2Int(-2, 0), new Vector2Int(1, 0), new Vector2Int(-2, -1), new Vector2Int(1, 2) };
            // 1->0
            if (from == 1 && to == 0) return new[] { new Vector2Int(0, 0), new Vector2Int(2, 0), new Vector2Int(-1, 0), new Vector2Int(2, 1), new Vector2Int(-1, -2) };

            // 1->2
            if (from == 1 && to == 2) return new[] { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(2, 0), new Vector2Int(-1, 2), new Vector2Int(2, -1) };
            // 2->1
            if (from == 2 && to == 1) return new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-2, 0), new Vector2Int(1, -2), new Vector2Int(-2, 1) };

            // 2->3
            if (from == 2 && to == 3) return new[] { new Vector2Int(0, 0), new Vector2Int(2, 0), new Vector2Int(-1, 0), new Vector2Int(2, 1), new Vector2Int(-1, -2) };
            // 3->2
            if (from == 3 && to == 2) return new[] { new Vector2Int(0, 0), new Vector2Int(-2, 0), new Vector2Int(1, 0), new Vector2Int(-2, -1), new Vector2Int(1, 2) };

            // 3->0
            if (from == 3 && to == 0) return new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-2, 0), new Vector2Int(1, -2), new Vector2Int(-2, 1) };
            // 0->3
            if (from == 0 && to == 3) return new[] { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(2, 0), new Vector2Int(-1, 2), new Vector2Int(2, -1) };

            return new[] { Vector2Int.zero };
        }
    }
}
