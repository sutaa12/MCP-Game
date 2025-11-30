using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Tetris.Core;
using Tetris.Controller;
using Tetris.Data;

namespace Tetris.UI
{
    /// <summary>
    /// テトリスゲームのUI表示を管理するクラス
    /// スコア、レベル、ライン数、Next、Holdなどの表示を更新
    /// </summary>
    public class TetrisUIController : MonoBehaviour
    {
        [Header("基本情報")]
        /// <summary>
        /// スコア表示用のText
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI scoreText;

        /// <summary>
        /// レベル表示用のText
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI levelText;

        /// <summary>
        /// ライン数表示用のText
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI linesText;

        [Header("Next表示")]
        /// <summary>
        /// Nextピース表示用の親オブジェクト
        /// </summary>
        [SerializeField]
        private Transform nextPiecesParent;

        /// <summary>
        /// Nextピース用のPrefab
        /// </summary>
        [SerializeField]
        private GameObject nextPiecePrefab;

        /// <summary>
        /// Next表示用のピースビュー
        /// </summary>
        private List<NextPieceView> nextPieceViews = new List<NextPieceView>();

        [Header("Hold表示")]
        /// <summary>
        /// Holdピース表示用の親オブジェクト
        /// </summary>
        [SerializeField]
        private Transform holdPieceParent;

        /// <summary>
        /// Holdピース用のPrefab
        /// </summary>
        [SerializeField]
        private GameObject holdPiecePrefab;

        /// <summary>
        /// Hold表示用のピースビュー
        /// </summary>
        private NextPieceView holdPieceView;

        [Header("メッセージ")]
        /// <summary>
        /// タイトルメッセージ
        /// </summary>
        [SerializeField]
        private GameObject titleMessage;

        /// <summary>
        /// ポーズメッセージ
        /// </summary>
        [SerializeField]
        private GameObject pauseMessage;

        /// <summary>
        /// ゲームオーバーメッセージ
        /// </summary>
        [SerializeField]
        private GameObject gameOverMessage;

        /// <summary>
        /// リトライボタン
        /// </summary>
        [SerializeField]
        private Button retryButton;

        /// <summary>
        /// ゲームマネージャーへの参照
        /// </summary>
        private TetrisGameManager gameManager;

        private void Awake()
        {
            gameManager = FindObjectOfType<TetrisGameManager>();
            
            if (gameManager != null)
            {
                gameManager.OnGameStateChanged += OnGameStateChanged;
                gameManager.OnScoreChanged += OnScoreChanged;
                gameManager.OnLevelChanged += OnLevelChanged;
                gameManager.OnLinesChanged += OnLinesChanged;
            }

            if (retryButton != null)
            {
                retryButton.onClick.AddListener(OnRetryButtonClicked);
            }

            // Next表示を初期化
            InitializeNextPieces();
            
            // Hold表示を初期化
            InitializeHoldPiece();
        }

        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnGameStateChanged -= OnGameStateChanged;
                gameManager.OnScoreChanged -= OnScoreChanged;
                gameManager.OnLevelChanged -= OnLevelChanged;
                gameManager.OnLinesChanged -= OnLinesChanged;
            }
        }

        /// <summary>
        /// Next表示を初期化
        /// </summary>
        private void InitializeNextPieces()
        {
            if (nextPiecesParent == null || nextPiecePrefab == null)
                return;

            // 既存のビューを削除
            foreach (var view in nextPieceViews)
            {
                if (view != null)
                {
                    Destroy(view.gameObject);
                }
            }
            nextPieceViews.Clear();

            // 3つのNextピースビューを作成
            for (int i = 0; i < 3; i++)
            {
                GameObject obj = Instantiate(nextPiecePrefab, nextPiecesParent);
                NextPieceView view = obj.GetComponent<NextPieceView>();
                if (view == null)
                {
                    view = obj.AddComponent<NextPieceView>();
                }
                nextPieceViews.Add(view);
            }
        }

        /// <summary>
        /// Hold表示を初期化
        /// </summary>
        private void InitializeHoldPiece()
        {
            if (holdPieceParent == null || holdPiecePrefab == null)
                return;

            if (holdPieceView != null)
            {
                Destroy(holdPieceView.gameObject);
            }

            GameObject obj = Instantiate(holdPiecePrefab, holdPieceParent);
            holdPieceView = obj.GetComponent<NextPieceView>();
            if (holdPieceView == null)
            {
                holdPieceView = obj.AddComponent<NextPieceView>();
            }
        }

        /// <summary>
        /// UI全体を更新
        /// </summary>
        /// <param name="manager">ゲームマネージャー</param>
        /// <param name="randomizer">ランダマイザー</param>
        /// <param name="holdController">ホールドコントローラー</param>
        public void UpdateUI(TetrisGameManager manager, TetrisRandomizer randomizer, TetrisHoldController holdController)
        {
            if (manager == null)
                return;

            // スコア、レベル、ライン数を更新
            UpdateScore(manager.Score);
            UpdateLevel(manager.Level);
            UpdateLines(manager.LinesCleared);

            // Next表示を更新
            if (randomizer != null && nextPieceViews.Count >= 3)
            {
                for (int i = 0; i < 3; i++)
                {
                    var type = randomizer.PeekNext(i);
                    nextPieceViews[i].SetTetrominoType(type, GetTetrominoData(manager, type));
                }
            }

            // Hold表示を更新
            if (holdController != null && holdPieceView != null)
            {
                var heldData = holdController.GetHeldTetromino();
                if (heldData != null)
                {
                    holdPieceView.SetTetrominoType(heldData.type, heldData);
                }
                else
                {
                    holdPieceView.Clear();
                }
            }

            // ゲーム状態に応じたメッセージ表示
            UpdateGameStateMessages(manager.CurrentState);
        }

        /// <summary>
        /// スコア表示を更新
        /// </summary>
        private void UpdateScore(int score)
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {score:N0}";
            }
        }

        /// <summary>
        /// レベル表示を更新
        /// </summary>
        private void UpdateLevel(int level)
        {
            if (levelText != null)
            {
                levelText.text = $"Level: {level}";
            }
        }

        /// <summary>
        /// ライン数表示を更新
        /// </summary>
        private void UpdateLines(int lines)
        {
            if (linesText != null)
            {
                linesText.text = $"Lines: {lines}";
            }
        }

        /// <summary>
        /// ゲーム状態に応じたメッセージを更新
        /// </summary>
        private void UpdateGameStateMessages(GameState state)
        {
            if (titleMessage != null)
            {
                titleMessage.SetActive(state == GameState.Title);
            }
            if (pauseMessage != null)
            {
                pauseMessage.SetActive(state == GameState.Paused);
            }
            if (gameOverMessage != null)
            {
                gameOverMessage.SetActive(state == GameState.GameOver);
            }
            if (retryButton != null)
            {
                retryButton.gameObject.SetActive(state == GameState.GameOver);
            }
        }

        /// <summary>
        /// テトリミノタイプからデータを取得（ヘルパーメソッド）
        /// </summary>
        private TetrominoData GetTetrominoData(TetrisGameManager manager, TetrominoType type)
        {
            if (manager == null)
                return null;

            return manager.GetTetrominoDataPublic(type);
        }

        // イベントハンドラー
        private void OnGameStateChanged(GameState state)
        {
            UpdateGameStateMessages(state);
        }

        private void OnScoreChanged(int score)
        {
            UpdateScore(score);
        }

        private void OnLevelChanged(int level)
        {
            UpdateLevel(level);
        }

        private void OnLinesChanged(int lines)
        {
            UpdateLines(lines);
        }

        private void OnRetryButtonClicked()
        {
            if (gameManager != null)
            {
                gameManager.Retry();
            }
        }
    }
}
