using UnityEngine;
using System.Collections.Generic;

namespace TetrisGame
{
    [CreateAssetMenu(fileName = "TetrominoData", menuName = "Tetris/TetrominoData")]
    public class TetrominoData : ScriptableObject
    {
        [System.Serializable]
        public class TetrominoDefinition
        {
            public TetrominoType Type;
            public Color Color;
            // 0度の時のブロック位置 (4つ)
            // 3x3 の場合は (1,1) が中心
            // 4x4 (Iのみ) の場合は (1.5, 1.5) が中心だが、int座標系では回転ロジックで補正が必要
            public Vector2Int[] Cells; 
            public Vector2Int InitialOffset; // スポーン時のオフセット
        }

        public List<TetrominoDefinition> Definitions;

        /// <summary>
        /// 定義データを取得。データがない場合はデフォルト値を返す。
        /// </summary>
        public TetrominoDefinition GetDefinition(TetrominoType type)
        {
            if (Definitions == null || Definitions.Count == 0)
            {
                InitializeDefaults();
            }
            return Definitions.Find(d => d.Type == type);
        }

        private void OnEnable()
        {
            if (Definitions == null || Definitions.Count == 0)
            {
                InitializeDefaults();
            }
        }

        public void InitializeDefaults()
        {
            Definitions = new List<TetrominoDefinition>();

            // I (Cyan)
            Definitions.Add(new TetrominoDefinition
            {
                Type = TetrominoType.I,
                Color = Color.cyan,
                // SRS: I spawns in row 20 (just above visible), horizontally.
                // 4x4 grid.
                // . . . .
                // X X X X
                // . . . .
                // . . . .
                // Cells relative to local 4x4 grid (0,0 top-left? No, usually 0,0 bottom-left).
                // Let's use (x,y) where y is up.
                // Row 1: (0,1), (1,1), (2,1), (3,1)
                Cells = new Vector2Int[] { new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(2, 1), new Vector2Int(3, 1) },
                InitialOffset = new Vector2Int(3, 20) // 盤面中央付近
            });

            // J (Blue)
            Definitions.Add(new TetrominoDefinition
            {
                Type = TetrominoType.J,
                Color = Color.blue,
                // X . .
                // X X X
                // . . .
                // Center is (1,1)
                Cells = new Vector2Int[] { new Vector2Int(0, 2), new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(2, 1) },
                InitialOffset = new Vector2Int(3, 20)
            });

            // L (Orange)
            Definitions.Add(new TetrominoDefinition
            {
                Type = TetrominoType.L,
                Color = new Color(1f, 0.64f, 0f), // Orange
                // . . X
                // X X X
                // . . .
                Cells = new Vector2Int[] { new Vector2Int(2, 2), new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(2, 1) },
                InitialOffset = new Vector2Int(3, 20)
            });

            // O (Yellow)
            Definitions.Add(new TetrominoDefinition
            {
                Type = TetrominoType.O,
                Color = Color.yellow,
                // . X X
                // . X X
                // . . .
                // O doesn't rotate, so position is static relative to "center"
                Cells = new Vector2Int[] { new Vector2Int(1, 2), new Vector2Int(2, 2), new Vector2Int(1, 1), new Vector2Int(2, 1) },
                InitialOffset = new Vector2Int(3, 20)
            });

            // S (Green)
            Definitions.Add(new TetrominoDefinition
            {
                Type = TetrominoType.S,
                Color = Color.green,
                // . X X
                // X X .
                // . . .
                Cells = new Vector2Int[] { new Vector2Int(1, 2), new Vector2Int(2, 2), new Vector2Int(0, 1), new Vector2Int(1, 1) },
                InitialOffset = new Vector2Int(3, 20)
            });

            // T (Purple)
            Definitions.Add(new TetrominoDefinition
            {
                Type = TetrominoType.T,
                Color = new Color(0.5f, 0f, 0.5f), // Purple
                // . X .
                // X X X
                // . . .
                Cells = new Vector2Int[] { new Vector2Int(1, 2), new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(2, 1) },
                InitialOffset = new Vector2Int(3, 20)
            });

            // Z (Red)
            Definitions.Add(new TetrominoDefinition
            {
                Type = TetrominoType.Z,
                Color = Color.red,
                // X X .
                // . X X
                // . . .
                Cells = new Vector2Int[] { new Vector2Int(0, 2), new Vector2Int(1, 2), new Vector2Int(1, 1), new Vector2Int(2, 1) },
                InitialOffset = new Vector2Int(3, 20)
            });
        }
    }
}
