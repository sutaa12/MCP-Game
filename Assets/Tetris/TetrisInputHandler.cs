using UnityEngine;
using System;

namespace TetrisGame
{
    /// <summary>
    /// キーボード入力を処理し、DAS/ARR を考慮した移動イベントを発行するクラス
    /// </summary>
    public class TetrisInputHandler : MonoBehaviour
    {
        public float DAS = 0.15f; // Delayed Auto Shift
        public float ARR = 0.03f; // Auto Repeat Rate

        public event Action OnMoveLeft;
        public event Action OnMoveRight;
        public event Action OnRotateLeft;
        public event Action OnRotateRight;
        public event Action OnHardDrop;
        public event Action OnHold;
        
        // ソフトドロップは状態として管理
        public bool IsSoftDropping { get; private set; }

        private float _dasTimer;
        private float _arrTimer;
        private int _lastDirection = 0; // -1: Left, 1: Right, 0: None

        private void Update()
        {
            if (Time.timeScale == 0) return; // ポーズ中は入力無視

            HandleMovement();
            HandleRotation();
            HandleDrops();
            HandleHold();
        }

        private void HandleMovement()
        {
            int direction = 0;
            if (Input.GetKey(KeyCode.LeftArrow)) direction = -1;
            else if (Input.GetKey(KeyCode.RightArrow)) direction = 1;

            if (direction != _lastDirection)
            {
                // 方向転換またはキー離した瞬間
                _dasTimer = 0;
                _arrTimer = 0;
                _lastDirection = direction;

                if (direction != 0)
                {
                    // 初回移動
                    Move(direction);
                }
            }
            else if (direction != 0)
            {
                // 押しっぱなし
                _dasTimer += Time.deltaTime;
                if (_dasTimer >= DAS)
                {
                    _arrTimer += Time.deltaTime;
                    if (_arrTimer >= ARR)
                    {
                        _arrTimer = 0; // または -= ARR で正確な刻みにする
                        Move(direction);
                    }
                }
            }
        }

        private void Move(int direction)
        {
            if (direction == -1) OnMoveLeft?.Invoke();
            else if (direction == 1) OnMoveRight?.Invoke();
        }

        private void HandleRotation()
        {
            if (Input.GetKeyDown(KeyCode.Z)) OnRotateLeft?.Invoke();
            if (Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.UpArrow)) OnRotateRight?.Invoke();
        }

        private void HandleDrops()
        {
            if (Input.GetKeyDown(KeyCode.Space)) OnHardDrop?.Invoke();
            
            IsSoftDropping = Input.GetKey(KeyCode.DownArrow);
        }

        private void HandleHold()
        {
            if (Input.GetKeyDown(KeyCode.C)) OnHold?.Invoke();
        }
    }
}
