using UnityEngine;
using TMPro; // TextMeshProを使用
using UnityEngine.UI;
using System.Collections.Generic;

namespace TetrisGame
{
    /// <summary>
    /// UI表示を管理するクラス
    /// スコア、レベル、Next/Hold、ゲームオーバー/ポーズ画面の制御
    /// </summary>
    public class TetrisUIController : MonoBehaviour
    {
        [Header("Text Components")]
        public TextMeshProUGUI ScoreText;
        public TextMeshProUGUI LevelText;
        public TextMeshProUGUI LinesText;
        public TextMeshProUGUI MessageText; // For Game Over / Pause

        [Header("Panels")]
        public GameObject GameOverPanel;
        public GameObject PausePanel;
        public Button RetryButton;

        [Header("Next/Hold Containers")]
        public Transform NextContainer; // Vertical layout group or similar
        public Transform HoldContainer;

        [Header("Piece Rendering")]
        public GameObject BlockUIPrefab; // UI Image prefab for blocks
        public TetrominoData Data;

        private List<GameObject> _nextPieceObjects = new List<GameObject>();
        private GameObject _holdPieceObject;

        private void Start()
        {
            if (RetryButton != null)
            {
                RetryButton.onClick.AddListener(() => FindObjectOfType<TetrisGameManager>().RestartGame());
            }
            
            GameOverPanel.SetActive(false);
            PausePanel.SetActive(false);
        }

        public void UpdateScore(int score)
        {
            if (ScoreText) ScoreText.text = $"SCORE\n{score}";
        }

        public void UpdateLevel(int level)
        {
            if (LevelText) LevelText.text = $"LEVEL\n{level}";
        }

        public void UpdateLines(int lines)
        {
            if (LinesText) LinesText.text = $"LINES\n{lines}";
        }

        public void UpdateNext(TetrominoType[] nextTypes)
        {
            // Clear existing
            foreach (var obj in _nextPieceObjects) Destroy(obj);
            _nextPieceObjects.Clear();

            // Render new
            foreach (var type in nextTypes)
            {
                GameObject pieceRoot = CreatePieceUI(type, NextContainer);
                _nextPieceObjects.Add(pieceRoot);
            }
        }

        public void UpdateHold(TetrominoType? type)
        {
            if (_holdPieceObject != null) Destroy(_holdPieceObject);

            if (type.HasValue)
            {
                _holdPieceObject = CreatePieceUI(type.Value, HoldContainer);
            }
        }

        public void ShowGameOver(int finalScore)
        {
            GameOverPanel.SetActive(true);
            if (MessageText) MessageText.text = "GAME OVER";
        }

        public void SetPaused(bool isPaused)
        {
            PausePanel.SetActive(isPaused);
            if (MessageText) MessageText.text = isPaused ? "PAUSED" : "";
        }

        private GameObject CreatePieceUI(TetrominoType type, Transform parent)
        {
            // Create a container for the piece
            GameObject container = new GameObject($"Piece_{type}");
            container.transform.SetParent(parent, false);
            RectTransform rect = container.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(100, 80); // Arbitrary size

            var def = Data.GetDefinition(type);
            
            // Draw blocks
            foreach (var cell in def.Cells)
            {
                GameObject block = Instantiate(BlockUIPrefab, container.transform);
                Image img = block.GetComponent<Image>();
                img.color = def.Color;

                RectTransform blockRect = block.GetComponent<RectTransform>();
                // Adjust position to center in UI
                // Assuming 20x20 blocks
                blockRect.anchoredPosition = new Vector2(cell.x * 20, cell.y * 20);
            }
            
            // Center the piece visually
            // Calculate bounds
            float minX = float.MaxValue, maxX = float.MinValue;
            float minY = float.MaxValue, maxY = float.MinValue;
            foreach (var cell in def.Cells)
            {
                minX = Mathf.Min(minX, cell.x * 20);
                maxX = Mathf.Max(maxX, cell.x * 20);
                minY = Mathf.Min(minY, cell.y * 20);
                maxY = Mathf.Max(maxY, cell.y * 20);
            }
            
            Vector2 center = new Vector2((minX + maxX) / 2, (minY + maxY) / 2);
            foreach (Transform child in container.transform)
            {
                child.GetComponent<RectTransform>().anchoredPosition -= center;
            }

            return container;
        }
    }
}
