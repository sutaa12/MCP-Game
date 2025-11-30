using UnityEngine;
using UnityEngine.UI;

namespace Tetris.Visual
{
    /// <summary>
    /// 1つのブロックセルの視覚表現を管理するクラス
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class BlockView : MonoBehaviour
    {
        /// <summary>
        /// ブロックの色を表示するImageコンポーネント
        /// </summary>
        private Image blockImage;

        private void Awake()
        {
            blockImage = GetComponent<Image>();
            if (blockImage == null)
            {
                blockImage = gameObject.AddComponent<Image>();
            }
        }

        /// <summary>
        /// ブロックの色を設定
        /// </summary>
        /// <param name="color">設定する色</param>
        public void SetColor(Color color)
        {
            if (blockImage != null)
            {
                blockImage.color = color;
                blockImage.enabled = color.a > 0f;
            }
        }

        /// <summary>
        /// ブロックの表示/非表示を切り替え
        /// </summary>
        /// <param name="visible">表示する場合はtrue</param>
        public void SetVisible(bool visible)
        {
            if (blockImage != null)
            {
                blockImage.enabled = visible;
            }
        }
    }
}
