using UnityEngine;
using UnityEditor;
using System.IO;
using Tetris.Data;
using Tetris.Core;

namespace Tetris.Editor
{
    /// <summary>
    /// テトリミノデータのScriptableObjectを自動生成するエディタースクリプト
    /// </summary>
    public class TetrominoDataGenerator : EditorWindow
    {
        [MenuItem("Tetris/Generate Tetromino Data")]
        public static void GenerateAllTetrominoData()
        {
            string folderPath = "Assets/Scripts/Tetris/Data/Resources";
            
            // フォルダが存在しない場合は作成
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                string parentFolder = "Assets/Scripts/Tetris/Data";
                if (!AssetDatabase.IsValidFolder(parentFolder))
                {
                    Directory.CreateDirectory(Application.dataPath + "/Scripts/Tetris/Data");
                    AssetDatabase.Refresh();
                }
                
                AssetDatabase.CreateFolder(parentFolder, "Resources");
            }

            // 7種類のテトリミノデータを生成
            GenerateTetrominoData(TetrominoType.I, folderPath);
            GenerateTetrominoData(TetrominoType.O, folderPath);
            GenerateTetrominoData(TetrominoType.T, folderPath);
            GenerateTetrominoData(TetrominoType.S, folderPath);
            GenerateTetrominoData(TetrominoType.Z, folderPath);
            GenerateTetrominoData(TetrominoType.J, folderPath);
            GenerateTetrominoData(TetrominoType.L, folderPath);

            AssetDatabase.Refresh();
            Debug.Log("All Tetromino Data generated successfully!");
        }

        private static void GenerateTetrominoData(TetrominoType type, string folderPath)
        {
            TetrominoData data = ScriptableObject.CreateInstance<TetrominoData>();
            data.type = type;

            // 形状と色を設定
            SetTetrominoShape(data, type);
            SetTetrominoColor(data, type);
            SetRotationCenter(data, type);
            SetKickOffsets(data, type);

            // アセットとして保存
            string assetPath = $"{folderPath}/TetrominoData_{type}.asset";
            AssetDatabase.CreateAsset(data, assetPath);
        }

        private static void SetTetrominoShape(TetrominoData data, TetrominoType type)
        {
            // 4つの回転状態の形状を定義（4x4グリッド）
            bool[,] shape0 = GetShapeRotation0(type);
            bool[,] shape90 = GetShapeRotation90(type);
            bool[,] shape180 = GetShapeRotation180(type);
            bool[,] shape270 = GetShapeRotation270(type);

            data.rotations.Clear();
            data.rotations.Add(ConvertToRotationShape(shape0));
            data.rotations.Add(ConvertToRotationShape(shape90));
            data.rotations.Add(ConvertToRotationShape(shape180));
            data.rotations.Add(ConvertToRotationShape(shape270));
        }

        private static TetrominoData.RotationShape ConvertToRotationShape(bool[,] shape)
        {
            TetrominoData.RotationShape rotationShape = new TetrominoData.RotationShape();
            rotationShape.shape = new bool[16];
            for (int y = 0; y < 4; y++)
            {
                for (int x = 0; x < 4; x++)
                {
                    rotationShape.shape[y * 4 + x] = shape[y, x];
                }
            }
            return rotationShape;
        }

        private static void SetTetrominoColor(TetrominoData data, TetrominoType type)
        {
            // テトリミノごとの色を設定
            switch (type)
            {
                case TetrominoType.I:
                    data.color = new Color(0f, 1f, 1f); // シアン
                    break;
                case TetrominoType.O:
                    data.color = new Color(1f, 1f, 0f); // 黄色
                    break;
                case TetrominoType.T:
                    data.color = new Color(1f, 0f, 1f); // マゼンタ
                    break;
                case TetrominoType.S:
                    data.color = new Color(0f, 1f, 0f); // 緑
                    break;
                case TetrominoType.Z:
                    data.color = new Color(1f, 0f, 0f); // 赤
                    break;
                case TetrominoType.J:
                    data.color = new Color(0f, 0f, 1f); // 青
                    break;
                case TetrominoType.L:
                    data.color = new Color(1f, 0.5f, 0f); // オレンジ
                    break;
            }
        }

        private static void SetRotationCenter(TetrominoData data, TetrominoType type)
        {
            // 回転中心を設定（I型は特殊）
            if (type == TetrominoType.I)
            {
                data.rotationCenter = new Vector2Int(2, 2); // I型は中央
            }
            else if (type == TetrominoType.O)
            {
                data.rotationCenter = new Vector2Int(1, 1); // O型は回転しないが中心を設定
            }
            else
            {
                data.rotationCenter = new Vector2Int(1, 1); // その他は(1,1)
            }
        }

        private static void SetKickOffsets(TetrominoData data, TetrominoType type)
        {
            // 簡易SRSキックデータを設定
            // 実際のSRSはもっと複雑だが、基本的な壁蹴りを実装
            data.kickOffsets.Clear();

            // 0→1 (0度→90度)
            AddKickData(data, 0, 1, new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(1, 0), new Vector2Int(0, -1), new Vector2Int(-1, -1), new Vector2Int(1, -1));
            // 1→2 (90度→180度)
            AddKickData(data, 1, 2, new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(1, -1));
            // 2→3 (180度→270度)
            AddKickData(data, 2, 3, new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(-1, 1));
            // 3→0 (270度→0度)
            AddKickData(data, 3, 0, new Vector2Int(0, 0), new Vector2Int(0, -1), new Vector2Int(0, 1), new Vector2Int(-1, 0), new Vector2Int(-1, -1), new Vector2Int(-1, 1));

            // 逆方向（1→0, 2→1, 3→2, 0→3）
            AddKickData(data, 1, 0, new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(-1, 1));
            AddKickData(data, 2, 1, new Vector2Int(0, 0), new Vector2Int(0, -1), new Vector2Int(0, 1), new Vector2Int(-1, 0), new Vector2Int(-1, -1), new Vector2Int(-1, 1));
            AddKickData(data, 3, 2, new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(1, 0), new Vector2Int(0, -1), new Vector2Int(-1, -1), new Vector2Int(1, -1));
            AddKickData(data, 0, 3, new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(1, -1));
        }

        private static void AddKickData(TetrominoData data, int from, int to, params Vector2Int[] offsets)
        {
            TetrominoData.KickData kickData = new TetrominoData.KickData();
            kickData.fromRotation = from;
            kickData.toRotation = to;
            kickData.offsets.Clear();
            kickData.offsets.AddRange(offsets);
            data.kickOffsets.Add(kickData);
        }

        // 各テトリミノの形状定義（0度回転）
        private static bool[,] GetShapeRotation0(TetrominoType type)
        {
            bool[,] shape = new bool[4, 4];
            switch (type)
            {
                case TetrominoType.I:
                    // I型: 横一列
                    shape[1, 0] = true; shape[1, 1] = true; shape[1, 2] = true; shape[1, 3] = true;
                    break;
                case TetrominoType.O:
                    // O型: 正方形
                    shape[1, 1] = true; shape[2, 1] = true; shape[1, 2] = true; shape[2, 2] = true;
                    break;
                case TetrominoType.T:
                    // T型
                    shape[1, 1] = true; shape[0, 2] = true; shape[1, 2] = true; shape[2, 2] = true;
                    break;
                case TetrominoType.S:
                    // S型
                    shape[1, 2] = true; shape[2, 2] = true; shape[0, 1] = true; shape[1, 1] = true;
                    break;
                case TetrominoType.Z:
                    // Z型
                    shape[0, 2] = true; shape[1, 2] = true; shape[1, 1] = true; shape[2, 1] = true;
                    break;
                case TetrominoType.J:
                    // J型
                    shape[0, 1] = true; shape[0, 2] = true; shape[1, 2] = true; shape[2, 2] = true;
                    break;
                case TetrominoType.L:
                    // L型
                    shape[2, 1] = true; shape[0, 2] = true; shape[1, 2] = true; shape[2, 2] = true;
                    break;
            }
            return shape;
        }

        // 90度回転
        private static bool[,] GetShapeRotation90(TetrominoType type)
        {
            bool[,] shape0 = GetShapeRotation0(type);
            return RotateMatrix(shape0);
        }

        // 180度回転
        private static bool[,] GetShapeRotation180(TetrominoType type)
        {
            bool[,] shape90 = GetShapeRotation90(type);
            return RotateMatrix(shape90);
        }

        // 270度回転
        private static bool[,] GetShapeRotation270(TetrominoType type)
        {
            bool[,] shape180 = GetShapeRotation180(type);
            return RotateMatrix(shape180);
        }

        // 行列を90度右回転
        private static bool[,] RotateMatrix(bool[,] matrix)
        {
            int n = matrix.GetLength(0);
            bool[,] rotated = new bool[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    rotated[j, n - 1 - i] = matrix[i, j];
                }
            }
            return rotated;
        }
    }
}
