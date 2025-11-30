using UnityEngine;
using System;

namespace TetrisGame
{
    /// <summary>
    /// 現在落下中のテトリミノを制御するクラス
    /// 移動、回転、接着(Lock)、ロックディレイなどを担当
    /// </summary>
    public class TetrominoController : MonoBehaviour
    {
        [Header("References")]
        public TetrisBoard Board;
        public TetrominoData Data;
        public TetrisGameManager GameManager;
        public TetrisInputHandler InputHandler;

        // State
        public TetrominoType CurrentType { get; private set; }
        public Vector2Int Position { get; private set; }
        public int RotationIndex { get; private set; } // 0, 1, 2, 3
        public Vector2Int[] CurrentCells { get; private set; } // 現在の回転・形状のセル位置（ローカル）

        // Gravity & Lock
        private float _gravityTimer;
        private float _lockTimer;
        private bool _isLocking;
        
        public float LockDelay = 0.5f;
        public float FallSpeed = 1.0f; // Seconds per line

        // Events
        public event Action OnPieceLocked;
        public event Action OnPieceMoved; // For UI update

        private bool _isActive = false;

        private void Start()
        {
            if (InputHandler != null)
            {
                InputHandler.OnMoveLeft += () => Move(new Vector2Int(-1, 0));
                InputHandler.OnMoveRight += () => Move(new Vector2Int(1, 0));
                InputHandler.OnRotateLeft += () => Rotate(-1);
                InputHandler.OnRotateRight += () => Rotate(1);
                InputHandler.OnHardDrop += HardDrop;
                // SoftDrop is handled in Update
            }
        }

        public void Spawn(TetrominoType type)
        {
            CurrentType = type;
            var def = Data.GetDefinition(type);
            
            RotationIndex = 0;
            CurrentCells = (Vector2Int[])def.Cells.Clone();
            Position = def.InitialOffset;

            _gravityTimer = 0;
            _lockTimer = 0;
            _isLocking = false;
            _isActive = true;

            // Spawn collision check
            if (!Board.IsValidPosition(CurrentCells, Position))
            {
                _isActive = false;
                GameManager.GameOver();
            }
            
            OnPieceMoved?.Invoke();
        }

        private void Update()
        {
            if (!_isActive || Time.timeScale == 0) return;

            // Gravity
            float speed = InputHandler.IsSoftDropping ? FallSpeed * 0.05f : FallSpeed; // Soft drop 20x speed
            _gravityTimer += Time.deltaTime;

            if (_gravityTimer >= speed)
            {
                _gravityTimer = 0;
                if (!Move(new Vector2Int(0, -1)))
                {
                    // Grounded
                    // Lock logic handled in separate check to allow sliding
                }
                else
                {
                    if (InputHandler.IsSoftDropping) GameManager.AddScore(1); // Soft drop score
                }
            }

            // Lock Delay Logic
            if (IsGrounded())
            {
                _lockTimer += Time.deltaTime;
                if (_lockTimer >= LockDelay)
                {
                    Lock();
                }
            }
            else
            {
                _lockTimer = 0;
            }
        }

        private bool IsGrounded()
        {
            return !Board.IsValidPosition(CurrentCells, Position + new Vector2Int(0, -1));
        }

        private bool Move(Vector2Int translation)
        {
            if (!_isActive) return false;

            if (Board.IsValidPosition(CurrentCells, Position + translation))
            {
                Position += translation;
                OnPieceMoved?.Invoke();
                
                // Reset lock timer if moved and grounded (Extended placement logic simplified)
                if (IsGrounded()) _lockTimer = 0; 
                
                return true;
            }
            return false;
        }

        private void Rotate(int direction)
        {
            if (!_isActive) return;

            int oldRotation = RotationIndex;
            int newRotation = (RotationIndex + direction + 4) % 4;

            // 1. Calculate new cell positions based on SRS rotation
            // 4x4 or 3x3 rotation
            // Standard formula: (x,y) -> (y, -x) for 90 deg clockwise?
            // Need to rotate around a pivot.
            // TetrominoData cells are defined for Rotation 0.
            // It's easier to keep "CurrentCells" and rotate them.
            
            // Rotate local cells
            Vector2Int[] newCells = new Vector2Int[CurrentCells.Length];
            for (int i = 0; i < CurrentCells.Length; i++)
            {
                Vector2Int cell = CurrentCells[i];
                // SRS Rotation Math
                // Relative to what?
                // I piece (4x4): Pivot (1.5, 1.5).
                // Others (3x3): Pivot (1, 1).
                // O (2x2): No rotation.
                
                if (CurrentType == TetrominoType.O)
                {
                    newCells[i] = cell;
                    continue;
                }

                // Convert to relative coordinates from pivot, rotate, convert back.
                // But we are using integer coordinates.
                // Super Rotation System uses a specific algorithm.
                // For 3x3 (J, L, S, T, Z), center is (1,1).
                // For 4x4 (I), center is (1.5, 1.5).
                
                Vector2 fCell = new Vector2(cell.x, cell.y);
                Vector2 pivot = (CurrentType == TetrominoType.I) ? new Vector2(1.5f, 1.5f) : new Vector2(1.0f, 1.0f);
                
                Vector2 relative = fCell - pivot;
                Vector2 rotated = Vector2.zero;

                if (direction == 1) // Right (Clockwise)
                {
                    rotated.x = relative.y;
                    rotated.y = -relative.x;
                }
                else // Left (Counter-Clockwise)
                {
                    rotated.x = -relative.y;
                    rotated.y = relative.x;
                }

                Vector2 final = rotated + pivot;
                newCells[i] = new Vector2Int(Mathf.RoundToInt(final.x), Mathf.RoundToInt(final.y));
            }

            // 2. Wall Kicks
            var kicks = SRSTables.GetWallKicks(CurrentType, oldRotation, newRotation);

            foreach (var kick in kicks)
            {
                if (Board.IsValidPosition(newCells, Position + kick))
                {
                    // Success
                    Position += kick;
                    CurrentCells = newCells;
                    RotationIndex = newRotation;
                    OnPieceMoved?.Invoke();
                    if (IsGrounded()) _lockTimer = 0;
                    return;
                }
            }
        }

        private void HardDrop()
        {
            if (!_isActive) return;

            int dropDistance = 0;
            while (Board.IsValidPosition(CurrentCells, Position + new Vector2Int(0, -1)))
            {
                Position += new Vector2Int(0, -1);
                dropDistance++;
            }
            
            GameManager.AddScore(dropDistance * 2); // Hard drop bonus
            OnPieceMoved?.Invoke();
            Lock();
        }

        private void Lock()
        {
            if (!_isActive) return;
            _isActive = false;

            Board.PlaceTetromino(CurrentCells, Position, CurrentType);
            OnPieceLocked?.Invoke();
        }
        
        public void Deactivate()
        {
            _isActive = false;
        }
    }
}
