using System;
using UnityEngine;
using Tetris.Core;
using Tetris.Data;

namespace Tetris.Controller
{
    /// <summary>
    /// 現在操作中のテトリミノを制御するクラス
    /// 移動、回転、ソフトドロップ、ハードドロップ、ロックディレイを管理
    /// </summary>
    public class TetrominoController
    {
        /// <summary>
        /// 現在のテトリミノデータ
        /// </summary>
        private TetrominoData currentData;

        /// <summary>
        /// 現在の盤面上の位置（左上角）
        /// </summary>
        private Vector2Int position;

        /// <summary>
        /// 現在の回転状態（0-3）
        /// </summary>
        private int currentRotation;

        /// <summary>
        /// 盤面への参照
        /// </summary>
        private TetrisBoard board;

        /// <summary>
        /// ロックディレイのタイマー（底についた後の猶予時間）
        /// </summary>
        private float lockDelayTimer;

        /// <summary>
        /// ロックディレイの最大時間（秒）
        /// </summary>
        private const float MAX_LOCK_DELAY = 0.5f;

        /// <summary>
        /// 前フレームで接地していたかどうか
        /// </summary>
        private bool wasGrounded;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="board">盤面への参照</param>
        public TetrominoController(TetrisBoard board)
        {
            this.board = board;
            position = new Vector2Int(3, 20); // 初期位置（中央上部）
            currentRotation = 0;
            lockDelayTimer = 0f;
            wasGrounded = false;
        }

        /// <summary>
        /// 新しいテトリミノを設定
        /// </summary>
        /// <param name="data">テトリミノのデータ</param>
        public void SetTetromino(TetrominoData data)
        {
            currentData = data;
            position = new Vector2Int(3, 20); // 初期位置（中央上部）
            currentRotation = 0;
            lockDelayTimer = 0f;
            wasGrounded = false;
        }

        /// <summary>
        /// 現在のテトリミノデータを取得
        /// </summary>
        /// <returns>テトリミノデータ</returns>
        public TetrominoData GetTetrominoData()
        {
            return currentData;
        }

        /// <summary>
        /// 現在の位置を取得
        /// </summary>
        /// <returns>盤面上の位置</returns>
        public Vector2Int GetPosition()
        {
            return position;
        }

        /// <summary>
        /// 現在の回転状態を取得
        /// </summary>
        /// <returns>回転状態（0-3）</returns>
        public int GetRotation()
        {
            return currentRotation;
        }

        /// <summary>
        /// 現在の形状データを取得
        /// </summary>
        /// <returns>4x4ローカルグリッドの形状（bool配列）</returns>
        public bool[] GetCurrentShape()
        {
            if (currentData == null)
                return new bool[16];

            var rotationShape = currentData.GetRotation(currentRotation);
            if (rotationShape == null)
                return new bool[16];

            return rotationShape.shape;
        }

        /// <summary>
        /// 左に移動を試みる
        /// </summary>
        /// <returns>移動成功したらtrue</returns>
        public bool MoveLeft()
        {
            return TryMove(new Vector2Int(-1, 0));
        }

        /// <summary>
        /// 右に移動を試みる
        /// </summary>
        /// <returns>移動成功したらtrue</returns>
        public bool MoveRight()
        {
            return TryMove(new Vector2Int(1, 0));
        }

        /// <summary>
        /// 下に移動を試みる（自動落下用）
        /// </summary>
        /// <returns>移動成功したらtrue、失敗（接地）したらfalse</returns>
        public bool MoveDown()
        {
            bool moved = TryMove(new Vector2Int(0, -1));
            if (!moved)
            {
                // 接地した
                if (!wasGrounded)
                {
                    // ロックディレイを開始
                    lockDelayTimer = MAX_LOCK_DELAY;
                }
                wasGrounded = true;
            }
            else
            {
                // 移動成功 = 再び浮いたのでロックディレイをリセット
                wasGrounded = false;
                lockDelayTimer = 0f;
            }
            return moved;
        }

        /// <summary>
        /// 移動を試みる
        /// </summary>
        /// <param name="offset">移動量</param>
        /// <returns>移動成功したらtrue</returns>
        private bool TryMove(Vector2Int offset)
        {
            if (currentData == null)
                return false;

            Vector2Int newPosition = position + offset;
            var shape = GetCurrentShape();

            if (board.CanPlace(shape, newPosition.x, newPosition.y))
            {
                position = newPosition;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 左回転（反時計回り）を試みる
        /// </summary>
        /// <returns>回転成功したらtrue</returns>
        public bool RotateLeft()
        {
            int newRotation = (currentRotation + 3) % 4; // 左回転 = 3回右回転
            return TryRotate(newRotation);
        }

        /// <summary>
        /// 右回転（時計回り）を試みる
        /// </summary>
        /// <returns>回転成功したらtrue</returns>
        public bool RotateRight()
        {
            int newRotation = (currentRotation + 1) % 4;
            return TryRotate(newRotation);
        }

        /// <summary>
        /// 回転を試みる（SRSキック処理含む）
        /// </summary>
        /// <param name="newRotation">回転先の状態</param>
        /// <returns>回転成功したらtrue</returns>
        private bool TryRotate(int newRotation)
        {
            if (currentData == null)
                return false;

            // まず、回転先の形状を取得
            var newShape = currentData.GetRotation(newRotation);
            if (newShape == null)
                return false;

            // キックオフセットを取得
            var kickOffsets = currentData.GetKickOffsets(currentRotation, newRotation);

            // 各キックオフセットを順に試す
            foreach (var offset in kickOffsets)
            {
                Vector2Int newPosition = position + offset;
                if (board.CanPlace(newShape.shape, newPosition.x, newPosition.y))
                {
                    // 回転成功
                    position = newPosition;
                    currentRotation = newRotation;
                    
                    // 回転後、再び浮いた可能性があるのでロックディレイをリセット
                    wasGrounded = false;
                    lockDelayTimer = 0f;
                    
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// ハードドロップ（可能な限り下に落とす）
        /// </summary>
        /// <returns>落下したマス数</returns>
        public int HardDrop()
        {
            if (currentData == null)
                return 0;

            int dropDistance = 0;
            while (MoveDown())
            {
                dropDistance++;
            }

            // ハードドロップ後は即座にロック
            lockDelayTimer = 0f;
            return dropDistance;
        }

        /// <summary>
        /// ロックディレイを更新
        /// </summary>
        /// <param name="deltaTime">前フレームからの経過時間</param>
        /// <returns>ロックタイムが経過したらtrue</returns>
        public bool UpdateLockDelay(float deltaTime)
        {
            if (wasGrounded)
            {
                lockDelayTimer -= deltaTime;
                if (lockDelayTimer <= 0f)
                {
                    return true; // ロックタイム経過
                }
            }
            return false;
        }

        /// <summary>
        /// テトリミノを盤面に確定させる
        /// </summary>
        public void LockToBoard()
        {
            if (currentData == null)
                return;

            var shape = GetCurrentShape();
            board.PlaceTetromino(shape, position.x, position.y, currentData.color);
        }

        /// <summary>
        /// 接地状態をリセット（ホールドや新しいピース生成時）
        /// </summary>
        public void ResetGroundedState()
        {
            wasGrounded = false;
            lockDelayTimer = 0f;
        }
    }
}
