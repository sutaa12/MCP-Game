using UnityEngine;
using Tetris.Controller;

namespace Tetris.Controller
{
    /// <summary>
    /// テトリスのキーボード入力を処理するクラス
    /// DAS (Delayed Auto Shift) と ARR (Auto Repeat Rate) を実装
    /// </summary>
    public class TetrisInputHandler : MonoBehaviour
    {
        /// <summary>
        /// DAS遅延時間（キーを押してから連続移動が始まるまでの時間、秒）
        /// </summary>
        private const float DAS_DELAY = 0.15f;

        /// <summary>
        /// ARR間隔（連続移動の間隔、秒）
        /// </summary>
        private const float ARR_INTERVAL = 0.03f;

        /// <summary>
        /// 左キーの入力状態
        /// </summary>
        private KeyInputState leftKey = new KeyInputState();

        /// <summary>
        /// 右キーの入力状態
        /// </summary>
        private KeyInputState rightKey = new KeyInputState();

        /// <summary>
        /// 下キーの入力状態
        /// </summary>
        private KeyInputState downKey = new KeyInputState();

        /// <summary>
        /// 入力処理のコールバック
        /// </summary>
        private System.Action<bool> onMoveLeft;
        private System.Action<bool> onMoveRight;
        private System.Action<bool> onMoveDown;
        private System.Action onRotateLeft;
        private System.Action onRotateRight;
        private System.Action onHardDrop;
        private System.Action onHold;
        private System.Action onPause;

        /// <summary>
        /// キー入力の状態を管理する内部クラス
        /// </summary>
        private class KeyInputState
        {
            public bool isPressed;
            public float holdTime;
            public bool hasTriggeredFirst;
            private float lastTriggerTime;

            public void Update(bool currentPress, float deltaTime)
            {
                if (currentPress)
                {
                    if (!isPressed)
                    {
                        // キーが押された瞬間
                        isPressed = true;
                        holdTime = 0f;
                        hasTriggeredFirst = false;
                        lastTriggerTime = 0f;
                    }
                    else
                    {
                        // キーが押し続けられている
                        holdTime += deltaTime;
                    }
                }
                else
                {
                    // キーが離された
                    isPressed = false;
                    holdTime = 0f;
                    hasTriggeredFirst = false;
                    lastTriggerTime = 0f;
                }
            }

            public bool ShouldTrigger(float deltaTime)
            {
                if (!isPressed)
                    return false;

                if (!hasTriggeredFirst)
                {
                    // 最初の押下時は即座にトリガー
                    hasTriggeredFirst = true;
                    lastTriggerTime = holdTime;
                    return true;
                }

                // DAS待機時間が経過した後、ARR間隔ごとにトリガー
                if (holdTime >= DAS_DELAY)
                {
                    float timeSinceLastTrigger = holdTime - lastTriggerTime;
                    if (timeSinceLastTrigger >= ARR_INTERVAL)
                    {
                        lastTriggerTime = holdTime;
                        return true;
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// コールバックを設定
        /// </summary>
        public void SetCallbacks(
            System.Action<bool> onMoveLeft,
            System.Action<bool> onMoveRight,
            System.Action<bool> onMoveDown,
            System.Action onRotateLeft,
            System.Action onRotateRight,
            System.Action onHardDrop,
            System.Action onHold,
            System.Action onPause)
        {
            this.onMoveLeft = onMoveLeft;
            this.onMoveRight = onMoveRight;
            this.onMoveDown = onMoveDown;
            this.onRotateLeft = onRotateLeft;
            this.onRotateRight = onRotateRight;
            this.onHardDrop = onHardDrop;
            this.onHold = onHold;
            this.onPause = onPause;
        }

        /// <summary>
        /// Update処理
        /// </summary>
        private void Update()
        {
            if (onMoveLeft == null || onMoveRight == null || onMoveDown == null)
                return;

            float deltaTime = Time.deltaTime;

            // 左右キーの処理（DAS/ARR対応）
            bool leftPressed = Input.GetKey(KeyCode.LeftArrow);
            bool rightPressed = Input.GetKey(KeyCode.RightArrow);

            leftKey.Update(leftPressed, deltaTime);
            rightKey.Update(rightPressed, deltaTime);

            if (leftKey.ShouldTrigger(deltaTime))
            {
                onMoveLeft(true);
            }
            if (rightKey.ShouldTrigger(deltaTime))
            {
                onMoveRight(true);
            }

            // 下キーの処理（ソフトドロップ、押下中のみ加速）
            bool downPressed = Input.GetKey(KeyCode.DownArrow);
            downKey.Update(downPressed, deltaTime);
            if (downKey.ShouldTrigger(deltaTime))
            {
                onMoveDown(true);
            }

            // 回転キー（Z: 左回転、X: 右回転）
            if (Input.GetKeyDown(KeyCode.Z))
            {
                onRotateLeft?.Invoke();
            }
            if (Input.GetKeyDown(KeyCode.X))
            {
                onRotateRight?.Invoke();
            }

            // ハードドロップ（Space）
            if (Input.GetKeyDown(KeyCode.Space))
            {
                onHardDrop?.Invoke();
            }

            // ホールド（C）
            if (Input.GetKeyDown(KeyCode.C))
            {
                onHold?.Invoke();
            }

            // ポーズ（Esc）
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                onPause?.Invoke();
            }
        }

        /// <summary>
        /// キー入力状態をリセット（ポーズ解除時など）
        /// </summary>
        public void ResetInputState()
        {
            leftKey.isPressed = false;
            leftKey.holdTime = 0f;
            leftKey.hasTriggeredFirst = false;
            rightKey.isPressed = false;
            rightKey.holdTime = 0f;
            rightKey.hasTriggeredFirst = false;
            downKey.isPressed = false;
            downKey.holdTime = 0f;
            downKey.hasTriggeredFirst = false;
        }
    }
}
