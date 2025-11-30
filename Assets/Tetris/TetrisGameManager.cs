using UnityEngine;
using System.Collections;

namespace TetrisGame
{
    public enum GameState
    {
        Title,
        Playing,
        Paused,
        GameOver
    }

    /// <summary>
    /// ゲーム全体のフローと状態を管理するマネージャー
    /// </summary>
    public class TetrisGameManager : MonoBehaviour
    {
        [Header("References")]
        public TetrisBoard Board;
        public TetrominoController Controller;
        public TetrisUIController UI;
        public TetrisInputHandler InputHandler;
        public TetrominoData Data;

        [Header("Audio")]
        public AudioSource AudioSource;
        public AudioClip MoveClip;
        public AudioClip RotateClip;
        public AudioClip DropClip;
        public AudioClip LineClearClip;
        public AudioClip GameOverClip;

        // Logic
        private TetrisRandomizer _randomizer;
        private TetrisHoldController _holdController;
        
        public GameState CurrentState { get; private set; } = GameState.Title;

        // Stats
        public int Score { get; private set; }
        public int Lines { get; private set; }
        public int Level { get; private set; } = 1;

        private void Start()
        {
            // Initialize components
            _randomizer = new TetrisRandomizer();
            _holdController = new TetrisHoldController();
            
            // Setup events
            Controller.OnPieceLocked += HandlePieceLocked;
            Controller.OnPieceMoved += () => PlaySound(MoveClip); // 簡易的に移動音
            
            InputHandler.OnHold += HandleHold;
            
            // UI Setup
            UI.ShowGameOver(0); // Hide initially
            UI.SetPaused(false);
            
            // Start Game Immediately for convenience or wait for input
            StartGame();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        public void StartGame()
        {
            CurrentState = GameState.Playing;
            Score = 0;
            Lines = 0;
            Level = 1;
            
            Board.Initialize();
            _randomizer = new TetrisRandomizer(); // Reset bag
            _holdController.Reset();
            
            UpdateUI();
            
            SpawnNext();
        }

        public void RestartGame()
        {
            UI.GameOverPanel.SetActive(false);
            Time.timeScale = 1;
            StartGame();
        }

        private void SpawnNext()
        {
            TetrominoType next = _randomizer.GetNext();
            Controller.Spawn(next);
            
            // Update Next UI
            UI.UpdateNext(_randomizer.PeekNext(3));
            UI.UpdateHold(_holdController.HeldTetromino);
        }

        private void HandlePieceLocked()
        {
            PlaySound(DropClip);
            
            // Clear Lines
            int cleared = Board.ClearLines();
            if (cleared > 0)
            {
                PlaySound(LineClearClip);
                AddScoreLines(cleared);
                Lines += cleared;
                
                // Level Up Logic (every 10 lines)
                int newLevel = 1 + (Lines / 10);
                if (newLevel > Level)
                {
                    Level = newLevel;
                    // Speed up
                    Controller.FallSpeed = Mathf.Max(0.1f, 1.0f - (Level - 1) * 0.1f);
                }
            }

            _holdController.CanHold = true;
            UpdateUI();

            // Spawn next
            SpawnNext();
        }

        private void HandleHold()
        {
            if (CurrentState != GameState.Playing) return;
            if (!_holdController.CanHold) return;

            TetrominoType? held = _holdController.Hold(Controller.CurrentType);
            Controller.Deactivate(); // Disable current piece logic temporarily

            if (held.HasValue)
            {
                // Swap
                Controller.Spawn(held.Value);
            }
            else
            {
                // First hold, spawn new
                SpawnNext();
            }
            
            UI.UpdateHold(_holdController.HeldTetromino);
        }

        public void AddScore(int amount)
        {
            Score += amount;
            UI.UpdateScore(Score);
        }

        private void AddScoreLines(int linesCleared)
        {
            int baseScore = 0;
            switch (linesCleared)
            {
                case 1: baseScore = 100; break;
                case 2: baseScore = 300; break;
                case 3: baseScore = 500; break;
                case 4: baseScore = 800; break;
            }
            AddScore(baseScore * Level);
        }

        public void GameOver()
        {
            CurrentState = GameState.GameOver;
            PlaySound(GameOverClip);
            UI.ShowGameOver(Score);
        }

        public void TogglePause()
        {
            if (CurrentState == GameState.Playing)
            {
                CurrentState = GameState.Paused;
                Time.timeScale = 0;
                UI.SetPaused(true);
            }
            else if (CurrentState == GameState.Paused)
            {
                CurrentState = GameState.Playing;
                Time.timeScale = 1;
                UI.SetPaused(false);
            }
        }

        private void PlaySound(AudioClip clip)
        {
            if (AudioSource && clip) AudioSource.PlayOneShot(clip);
        }

        private void UpdateUI()
        {
            UI.UpdateScore(Score);
            UI.UpdateLevel(Level);
            UI.UpdateLines(Lines);
        }
    }
}
