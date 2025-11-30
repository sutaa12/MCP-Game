using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Tetris.Core;
using Tetris.Data;

namespace Tetris.UI
{
    /// <summary>
    /// Next/Holdピースを表示するコンポーネント
    /// テトリミノの形状と色を表示
    /// </summary>
    public class NextPieceView : MonoBehaviour
    {
        [Header("設定")]
        /// <summary>
        /// 1ブロックのサイズ
        /// </summary>
        [SerializeField]
        private float blockSize = 20f;

        /// <summary>
        /// ブロックのPrefab
        /// </summary>
        [SerializeField]
        private GameObject blockPrefab;

        /// <summary>
        /// ブロックの親オブジェクト
        /// </summary>
        [SerializeField]
        private Transform blocksParent;

        /// <summary>
        /// 現在表示中のブロックビュー
        /// </summary>
        private List<Image> blockViews = new List<Image>();

        /// <summary>
        /// テトリミノの種類とデータを設定して表示
        /// </summary>
        /// <param name="type">テトリミノの種類</param>
        /// <param name="data">テトリミノのデータ</param>
        public void SetTetrominoType(TetrominoType type, TetrominoData data)
        {
            if (data == null)
            {
                Clear();
                return;
            }

            // 既存のブロックを削除
            Clear();

            // 4x4ローカルグリッドで形状を取得（0度回転）
            var rotationShape = data.GetRotation(0);
            if (rotationShape == null)
                return;

            // ブロックを配置
            for (int localY = 0; localY < 4; localY++)
            {
                for (int localX = 0; localX < 4; localX++)
                {
                    if (rotationShape.HasBlockAt(localX, localY))
                    {
                        CreateBlock(localX, localY, data.color);
                    }
                }
            }
        }

        /// <summary>
        /// ブロックを作成
        /// </summary>
        private void CreateBlock(int localX, int localY, Color color)
        {
            if (blockPrefab == null || blocksParent == null)
                return;

            GameObject blockObj = Instantiate(blockPrefab, blocksParent);
            RectTransform rect = blockObj.GetComponent<RectTransform>();
            if (rect != null)
            {
                // 4x4グリッドの中心を基準に配置
                rect.anchoredPosition = new Vector2(
                    (localX - 1.5f) * blockSize,
                    (1.5f - localY) * blockSize
                );
                rect.sizeDelta = new Vector2(blockSize, blockSize);
            }

            Image image = blockObj.GetComponent<Image>();
            if (image == null)
            {
                image = blockObj.AddComponent<Image>();
            }
            if (image != null)
            {
                image.color = color;
                blockViews.Add(image);
            }
        }

        /// <summary>
        /// 表示をクリア
        /// </summary>
        public void Clear()
        {
            foreach (var view in blockViews)
            {
                if (view != null)
                {
                    Destroy(view.gameObject);
                }
            }
            blockViews.Clear();
        }
    }
}
