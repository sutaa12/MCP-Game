using System;
using System.Collections.Generic;
using UnityEngine;
using Tetris.Core;

namespace Tetris.Data
{
    /// <summary>
    /// テトリミノの形状、色、回転データを定義するScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "TetrominoData", menuName = "Tetris/Tetromino Data")]
    public class TetrominoData : ScriptableObject
    {
        [Header("基本設定")]
        /// <summary>
        /// テトリミノの種類
        /// </summary>
        public TetrominoType type;

        /// <summary>
        /// テトリミノの色
        /// </summary>
        public Color color = Color.white;

        [Header("形状データ")]
        /// <summary>
        /// 4x4ローカルグリッドでの形状定義（4つの回転状態）
        /// 各要素は4x4のbool配列で、trueがブロックの位置
        /// [0] = 0度、[1] = 90度右回転、[2] = 180度、[3] = 270度右回転
        /// </summary>
        public List<RotationShape> rotations = new List<RotationShape>();

        [Header("回転中心")]
        /// <summary>
        /// 回転の中心点（ローカル座標、4x4グリッド内）
        /// </summary>
        public Vector2Int rotationCenter = new Vector2Int(1, 1);

        [Header("SRSキックデータ")]
        /// <summary>
        /// SRS（Super Rotation System）のキックオフセット
        /// [現在の回転状態][回転先][試行番号] = オフセット
        /// </summary>
        public List<KickData> kickOffsets = new List<KickData>();

        /// <summary>
        /// 回転状態ごとの形状データ
        /// </summary>
        [Serializable]
        public class RotationShape
        {
            /// <summary>
            /// 4x4グリッドでの形状（16要素のbool配列、行優先順）
            /// </summary>
            public bool[] shape = new bool[16];

            /// <summary>
            /// 指定されたローカル座標にブロックがあるかどうか
            /// </summary>
            /// <param name="localX">ローカルX座標（0-3）</param>
            /// <param name="localY">ローカルY座標（0-3）</param>
            /// <returns>ブロックがある場合はtrue</returns>
            public bool HasBlockAt(int localX, int localY)
            {
                if (localX < 0 || localX >= 4 || localY < 0 || localY >= 4)
                    return false;
                int index = localY * 4 + localX;
                return shape[index];
            }
        }

        /// <summary>
        /// キックデータ（回転時の位置補正用）
        /// </summary>
        [Serializable]
        public class KickData
        {
            /// <summary>
            /// 現在の回転状態（0-3）
            /// </summary>
            public int fromRotation;

            /// <summary>
            /// 回転先の状態（0-3）
            /// </summary>
            public int toRotation;

            /// <summary>
            /// 試行するオフセットのリスト（複数の候補を順に試す）
            /// </summary>
            public List<Vector2Int> offsets = new List<Vector2Int>();
        }

        /// <summary>
        /// 指定された回転状態での形状を取得
        /// </summary>
        /// <param name="rotationIndex">回転状態のインデックス（0-3）</param>
        /// <returns>形状データ</returns>
        public RotationShape GetRotation(int rotationIndex)
        {
            if (rotationIndex < 0 || rotationIndex >= rotations.Count)
                return null;
            return rotations[rotationIndex];
        }

        /// <summary>
        /// 指定された回転間のキックオフセットを取得
        /// </summary>
        /// <param name="fromRotation">現在の回転状態</param>
        /// <param name="toRotation">回転先の状態</param>
        /// <returns>試行するオフセットのリスト</returns>
        public List<Vector2Int> GetKickOffsets(int fromRotation, int toRotation)
        {
            foreach (var kickData in kickOffsets)
            {
                if (kickData.fromRotation == fromRotation && kickData.toRotation == toRotation)
                {
                    return new List<Vector2Int>(kickData.offsets);
                }
            }
            // デフォルト: オフセットなし
            return new List<Vector2Int> { Vector2Int.zero };
        }
    }
}
