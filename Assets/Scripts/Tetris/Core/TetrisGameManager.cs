using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Tetris.Core;
using Tetris.Controller;
using Tetris.Data;
using Tetris.UI;
using Tetris.Visual;

namespace Tetris.Core
{
    /// <summary>
    /// テトリスゲーム全体を管理するクラス
    /// ゲーム状態、スコア、レベル、ライン数、ピース生成、ライン消去などを統括
    /// </summary>
    public class TetrisGameManager : MonoBehaviour
    {
        [Header("設定")]
        /// <summary>
        /// テトリミノデータの配列（7種類すべて）
        /// </summary>
        [SerializeField]
        private TetrominoData[] tetrominoDataArray = new TetrominoData[7];

        /// <summary>
        /// 落下速度のベース間隔（秒）
        /// </summary>
        [SerializeField]
        private float baseFallInterval = 1.0f;

        [Header("UI参照")]
        /// <summary>
        /// UIコントローラーへの参照
        /// </summary>
        [SerializeField]
        private TetrisUIController uiController;

        [Header("盤面レンダラー")]
        /// <summary>
        /// 盤面レンダラーへの参照
        /// </summary>
        [SerializeField]
        private BoardRenderer boardRenderer;

        [Header("オーディオ")]
        /// <summary>
        /// 効果音用のAudioSource
        /// </summary>
        [SerializeField]
        private AudioSource audioSource;

        [Header("効果音")]
        /// <summary>
        /// 落下音
        /// </summary>
        [SerializeField]
        private AudioClip dropSound;

        /// <summary>
        /// ロック音
        /// </summary>
        [SerializeField]
        private AudioClip lockSound;

        /// <summary>
        /// ライン消去音
        /// </summary>
        [SerializeField]
        private AudioClip clearSound;

        /// <summary>
        /// ハードドロップ音
        /// </summary>
        [SerializeField]
        private AudioClip hardDropSound;

        // ゲーム状態管理
        private GameState currentState = GameState.Title;
        private TetrisBoard board;
        private TetrominoController pieceController;
        private TetrisRandomizer randomizer;
        private TetrisHoldController holdController;
        private TetrisInputHandler inputHandler;

        // ゲーム進行
        private float fallTimer = 0f;
        private float currentFallInterval = 1.0f;
        private int score = 0;
        private int level = 1;
        private int linesCleared = 0;
        private bool isSoftDropping = false;

        // ライン消去アニメーション
        private List<int> clearingRows = new List<int>();
        private float clearingAnimationTime = 0f;
        private const float CLEARING_DURATION = 0.5f;

        // イベント
        public event Action<GameState> OnGameStateChanged;
        public event Action<int> OnScoreChanged;
        public event Action<int> OnLevelChanged;
        public event Action<int> OnLinesChanged;

        /// <summary>
        /// 現在のゲーム状態を取得
        /// </summary>
        public GameState CurrentState => currentState;

        /// <summary>
        /// 現在のスコアを取得
        /// </summary>
        public int Score => score;

        /// <summary>
        /// 現在のレベルを取得
        /// </summary>
        public int Level => level;

        /// <summary>
        /// 消去したライン数を取得
        /// </summary>
        public int LinesCleared => linesCleared;

        private void Awake()
        {
            // 入力ハンドラーを取得または作成
            inputHandler = FindObjectOfType<TetrisInputHandler>();
            if (inputHandler == null)
            {
                GameObject inputObj = new GameObject("InputHandler");
                inputHandler = inputObj.AddComponent<TetrisInputHandler>();
            }
        }

        private void Start()
        {
            InitializeGame();
        }

        /// <summary>
        /// ゲームを初期化
        /// </summary>
        private void InitializeGame()
        {
            board = new TetrisBoard();
            pieceController = new TetrominoController(board);
            randomizer = new TetrisRandomizer();
            holdController = new TetrisHoldController();

            // 入力コールバックを設定
            inputHandler.SetCallbacks(
                onMoveLeft: (isFirst) => HandleMoveLeft(),
                onMoveRight: (isFirst) => HandleMoveRight(),
                onMoveDown: (isFirst) => HandleSoftDrop(),
                onRotateLeft: () => HandleRotateLeft(),
                onRotateRight: () => HandleRotateRight(),
                onHardDrop: () => HandleHardDrop(),
                onHold: () => HandleHold(),
                onPause: () => HandlePause()
            );

            ChangeState(GameState.Title);

            // 盤面レンダラーにボードを設定
            if (boardRenderer != null)
            {
                boardRenderer.SetBoard(board);
            }
        }

        /// <summary>
        /// ゲーム状態を変更
        /// </summary>
        private void ChangeState(GameState newState)
        {
            if (currentState == newState)
                return;

            currentState = newState;
            OnGameStateChanged?.Invoke(newState);

            switch (newState)
            {
                case GameState.Title:
                    Time.timeScale = 1f;
                    break;
                case GameState.Playing:
                    Time.timeScale = 1f;
                    break;
                case GameState.Paused:
                    Time.timeScale = 0f;
                    break;
                case GameState.GameOver:
                    Time.timeScale = 1f;
                    break;
            }

            UpdateUI();
        }

        private void Update()
        {
            switch (currentState)
            {
                case GameState.Title:
                    // タイトル画面で何かキーを押したら開始
                    if (Input.anyKeyDown)
                    {
                        StartGame();
                    }
                    break;

                case GameState.Playing:
                    UpdateGameplay();
                    break;

                case GameState.Paused:
                    // ポーズ中は何もしない
                    break;

                case GameState.GameOver:
                    // ゲームオーバー中は何もしない
                    break;
            }
        }

        /// <summary>
        /// ゲームを開始
        /// </summary>
        private void StartGame()
        {
            board.Clear();
            score = 0;
            level = 1;
            linesCleared = 0;
            currentFallInterval = CalculateFallInterval(level);
            fallTimer = 0f;
            clearingRows.Clear();

            holdController.Clear();

            ChangeState(GameState.Playing);
            SpawnNextPiece();
        }

        /// <summary>
        /// ゲームプレイの更新処理
        /// </summary>
        private void UpdateGameplay()
        {
            // ライン消去アニメーション中は処理をスキップ
            if (clearingRows.Count > 0)
            {
                clearingAnimationTime += Time.deltaTime;
                if (clearingAnimationTime >= CLEARING_DURATION)
                {
                    // アニメーション終了、実際にラインを削除
                    board.ClearClearingLines();
                    clearingRows.Clear();
                    clearingAnimationTime = 0f;
                    SpawnNextPiece();
                }
                return;
            }

            // ロックディレイの更新
            if (pieceController.UpdateLockDelay(Time.deltaTime))
            {
                LockCurrentPiece();
            }

            // 自動落下
            fallTimer += Time.deltaTime;
            if (fallTimer >= currentFallInterval)
            {
                fallTimer = 0f;
                if (!pieceController.MoveDown())
                {
                    // 落下できない = 接地
                    // ロックディレイが経過するまで待つ
                }
                UpdateBoardVisual();
            }
        }

        /// <summary>
        /// 次のピースを生成
        /// </summary>
        private void SpawnNextPiece()
        {
            TetrominoType nextType = randomizer.GetNext();
            TetrominoData data = GetTetrominoData(nextType);

            if (data == null)
            {
                Debug.LogError($"Tetromino data not found for type: {nextType}");
                return;
            }

            pieceController.SetTetromino(data);

            // 生成時点でゲームオーバーかチェック
            if (board.IsGameOver())
            {
                ChangeState(GameState.GameOver);
                return;
            }

            // ホールドフラグをリセット
            holdController.OnNewPieceSpawned();

            UpdateUI();
            UpdateBoardVisual();
        }

        /// <summary>
        /// テトリミノタイプからデータを取得
        /// </summary>
        private TetrominoData GetTetrominoData(TetrominoType type)
        {
            foreach (var data in tetrominoDataArray)
            {
                if (data != null && data.type == type)
                {
                    return data;
                }
            }
            return null;
        }

        /// <summary>
        /// テトリミノタイプからデータを取得（外部アクセス用）
        /// </summary>
        /// <param name="type">テトリミノの種類</param>
        /// <returns>テトリミノデータ。見つからない場合はnull</returns>
        public TetrominoData GetTetrominoDataPublic(TetrominoType type)
        {
            return GetTetrominoData(type);
        }

        /// <summary>
        /// 現在のピースをロック（確定）
        /// </summary>
        private void LockCurrentPiece()
        {
            pieceController.LockToBoard();
            PlaySound(lockSound);

            // ライン消去チェック
            List<int> cleared = board.ClearFullLines();
            if (cleared.Count > 0)
            {
                // ライン消去アニメーション開始
                clearingRows = cleared;
                clearingAnimationTime = 0f;
                PlaySound(clearSound);

                // スコア加算
                AddScoreForLines(cleared.Count);
                linesCleared += cleared.Count;

                // レベルアップ判定（10ラインごと）
                int newLevel = (linesCleared / 10) + 1;
                if (newLevel > level)
                {
                    level = newLevel;
                    currentFallInterval = CalculateFallInterval(level);
                    OnLevelChanged?.Invoke(level);
                }

                OnLinesChanged?.Invoke(linesCleared);
            }
            else
            {
                // ライン消去なしならすぐに次のピース
                SpawnNextPiece();
            }

            UpdateBoardVisual();
        }

        /// <summary>
        /// ライン消去によるスコア加算
        /// </summary>
        private void AddScoreForLines(int lineCount)
        {
            int points = 0;
            switch (lineCount)
            {
                case 1:
                    points = 100 * level;
                    break;
                case 2:
                    points = 300 * level;
                    break;
                case 3:
                    points = 500 * level;
                    break;
                case 4:
                    points = 800 * level; // Tetris
                    break;
            }

            score += points;
            OnScoreChanged?.Invoke(score);
        }

        /// <summary>
        /// レベルに応じた落下間隔を計算
        /// </summary>
        private float CalculateFallInterval(int level)
        {
            // レベルが上がるごとに間隔が短くなる（最大レベル29まで）
            float interval = baseFallInterval * Mathf.Pow(0.8f, Mathf.Min(level - 1, 29));
            return Mathf.Max(interval, 0.05f); // 最小間隔は0.05秒
        }

        // 入力ハンドラー
        private void HandleMoveLeft()
        {
            if (currentState != GameState.Playing)
                return;
            pieceController.MoveLeft();
            UpdateBoardVisual();
        }

        private void HandleMoveRight()
        {
            if (currentState != GameState.Playing)
                return;
            pieceController.MoveRight();
            UpdateBoardVisual();
        }

        private void HandleSoftDrop()
        {
            if (currentState != GameState.Playing)
                return;
            if (pieceController.MoveDown())
            {
                score += 1; // ソフトドロップ1マスにつき1点
                OnScoreChanged?.Invoke(score);
                fallTimer = 0f; // タイマーリセット
                UpdateBoardVisual();
            }
        }

        private void HandleRotateLeft()
        {
            if (currentState != GameState.Playing)
                return;
            pieceController.RotateLeft();
            UpdateBoardVisual();
        }

        private void HandleRotateRight()
        {
            if (currentState != GameState.Playing)
                return;
            pieceController.RotateRight();
            UpdateBoardVisual();
        }

        private void HandleHardDrop()
        {
            if (currentState != GameState.Playing)
                return;
            int dropDistance = pieceController.HardDrop();
            if (dropDistance > 0)
            {
                score += dropDistance * 2; // ハードドロップ1マスにつき2点
                OnScoreChanged?.Invoke(score);
                PlaySound(hardDropSound);
                LockCurrentPiece();
            }
        }

        private void HandleHold()
        {
            if (currentState != GameState.Playing)
                return;
            if (!holdController.CanUseHold())
                return;

            TetrominoData currentData = pieceController.GetTetrominoData();
            TetrominoData heldData = holdController.GetHeldTetromino();

            // ホールドと交換
            TetrominoData returnData = holdController.Hold(currentData);
            if (returnData != null)
            {
                pieceController.SetTetromino(returnData);
            }
            else
            {
                // ホールドが空の場合は次のピースを取得
                SpawnNextPiece();
            }

            UpdateUI();
            UpdateBoardVisual();
        }

        private void HandlePause()
        {
            if (currentState == GameState.Playing)
            {
                ChangeState(GameState.Paused);
            }
            else if (currentState == GameState.Paused)
            {
                ChangeState(GameState.Playing);
                inputHandler.ResetInputState();
            }
        }

        /// <summary>
        /// 盤面の視覚表現を更新
        /// </summary>
        private void UpdateBoardVisual()
        {
            if (boardRenderer != null)
            {
                boardRenderer.UpdateVisual(board, pieceController);
            }
        }

        /// <summary>
        /// UIを更新
        /// </summary>
        private void UpdateUI()
        {
            if (uiController != null)
            {
                uiController.UpdateUI(this, randomizer, holdController);
            }
        }

        /// <summary>
        /// 効果音を再生
        /// </summary>
        private void PlaySound(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }

        /// <summary>
        /// リトライ（ゲームオーバーから再開）
        /// </summary>
        public void Retry()
        {
            StartGame();
        }
    }
}
