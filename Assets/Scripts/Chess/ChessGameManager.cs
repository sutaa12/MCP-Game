using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Chess
{
    public enum PlayerType { Human, AI }

    public class ChessGameManager : MonoBehaviour
    {
        [Header("Game Settings")]
        public PlayerType whitePlayer = PlayerType.AI;
        public PlayerType blackPlayer = PlayerType.AI;
        public int aiDepth = 4;
        public float aiMoveDelay = 0.5f;

        [Header("Visual Settings")]
        public float squareSize = 1f;

        [Header("References (Auto-created if null)")]
        public ChessVisualizer visualizer;
        public Camera mainCamera;
        public Canvas uiCanvas;

        // UI Elements
        private Text statusText;
        private Text moveHistoryText;
        private Button restartButton;
        private Button toggleWhiteAIButton;
        private Button toggleBlackAIButton;

        // Game state
        private ChessBoard board;
        private ChessAI whiteAI;
        private ChessAI blackAI;
        private bool isGameOver;
        private bool isThinking;

        private void Start()
        {
            SetupGame();
        }

        private void SetupGame()
        {
            // Create chess board logic
            board = new ChessBoard();
            whiteAI = new ChessAI(aiDepth);
            blackAI = new ChessAI(aiDepth);

            // Setup camera if needed
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
                if (mainCamera == null)
                {
                    var camObj = new GameObject("Main Camera");
                    mainCamera = camObj.AddComponent<Camera>();
                    camObj.AddComponent<AudioListener>();
                    camObj.tag = "MainCamera";
                }
            }
            PositionCamera();

            // Create visualizer
            if (visualizer == null)
            {
                var visObj = new GameObject("ChessVisualizer");
                visualizer = visObj.AddComponent<ChessVisualizer>();
            }
            visualizer.squareSize = squareSize;
            visualizer.Initialize(board);

            // Create lighting
            SetupLighting();

            // Create UI
            SetupUI();

            // Subscribe to events
            board.OnMoveMade += OnMoveMade;
            board.OnGameOver += OnGameOver;

            // Start game
            isGameOver = false;
            isThinking = false;
            UpdateUI();

            // If first player is AI, start thinking
            StartCoroutine(GameLoop());
        }

        private void PositionCamera()
        {
            // Position camera to see the whole board
            float boardCenter = 3.5f * squareSize;
            mainCamera.transform.position = new Vector3(boardCenter, 10f * squareSize, -3f * squareSize);
            mainCamera.transform.LookAt(new Vector3(boardCenter, 0, boardCenter));
            mainCamera.fieldOfView = 45f;
            mainCamera.backgroundColor = new Color(0.15f, 0.15f, 0.2f);
        }

        private void SetupLighting()
        {
            // Find or create directional light
            var existingLight = FindObjectOfType<Light>();
            if (existingLight == null || existingLight.type != LightType.Directional)
            {
                var lightObj = new GameObject("Directional Light");
                var light = lightObj.AddComponent<Light>();
                light.type = LightType.Directional;
                light.transform.position = new Vector3(5, 10, -5);
                light.transform.rotation = Quaternion.Euler(50, -30, 0);
                light.intensity = 1f;
                light.shadows = LightShadows.Soft;
                light.color = new Color(1f, 0.97f, 0.9f);
            }

            // Add ambient light
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.4f, 0.4f, 0.45f);
        }

        private void SetupUI()
        {
            // Create canvas if needed
            if (uiCanvas == null)
            {
                var canvasObj = new GameObject("Chess UI Canvas");
                uiCanvas = canvasObj.AddComponent<Canvas>();
                uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // Create UI panel
            var panel = CreateUIPanel();

            // Status text
            var statusObj = CreateUIText("StatusText", panel.transform, new Vector2(0, -20), "White's Turn");
            statusText = statusObj.GetComponent<Text>();
            statusText.fontSize = 28;
            statusText.fontStyle = FontStyle.Bold;

            // Move history
            var historyLabel = CreateUIText("HistoryLabel", panel.transform, new Vector2(0, -60), "Move History:");
            historyLabel.GetComponent<Text>().fontSize = 18;

            var historyObj = CreateUIText("MoveHistory", panel.transform, new Vector2(0, -160), "");
            moveHistoryText = historyObj.GetComponent<Text>();
            moveHistoryText.fontSize = 14;
            moveHistoryText.alignment = TextAnchor.UpperLeft;
            var historyRect = historyObj.GetComponent<RectTransform>();
            historyRect.sizeDelta = new Vector2(280, 180);

            // Buttons
            restartButton = CreateUIButton("Restart", panel.transform, new Vector2(0, -280), "New Game", OnRestartClicked);
            toggleWhiteAIButton = CreateUIButton("ToggleWhite", panel.transform, new Vector2(0, -330), "White: AI", OnToggleWhiteAI);
            toggleBlackAIButton = CreateUIButton("ToggleBlack", panel.transform, new Vector2(0, -380), "Black: AI", OnToggleBlackAI);

            UpdateButtonLabels();
        }

        private GameObject CreateUIPanel()
        {
            var panel = new GameObject("Panel");
            panel.transform.SetParent(uiCanvas.transform);

            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(1, 1);
            rect.anchoredPosition = new Vector2(-20, -20);
            rect.sizeDelta = new Vector2(300, 420);

            var image = panel.AddComponent<Image>();
            image.color = new Color(0.1f, 0.1f, 0.15f, 0.9f);

            return panel;
        }

        private GameObject CreateUIText(string name, Transform parent, Vector2 position, string text)
        {
            var textObj = new GameObject(name);
            textObj.transform.SetParent(parent);

            var rect = textObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1);
            rect.anchorMax = new Vector2(0.5f, 1);
            rect.pivot = new Vector2(0.5f, 1);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(280, 30);

            var textComp = textObj.AddComponent<Text>();
            textComp.text = text;
            textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (textComp.font == null)
            {
                textComp.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }
            textComp.fontSize = 20;
            textComp.color = Color.white;
            textComp.alignment = TextAnchor.MiddleCenter;

            return textObj;
        }

        private Button CreateUIButton(string name, Transform parent, Vector2 position, string text, UnityEngine.Events.UnityAction onClick)
        {
            var buttonObj = new GameObject(name);
            buttonObj.transform.SetParent(parent);

            var rect = buttonObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1);
            rect.anchorMax = new Vector2(0.5f, 1);
            rect.pivot = new Vector2(0.5f, 1);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(200, 40);

            var image = buttonObj.AddComponent<Image>();
            image.color = new Color(0.3f, 0.3f, 0.4f);

            var button = buttonObj.AddComponent<Button>();
            button.targetGraphic = image;

            var colors = button.colors;
            colors.normalColor = new Color(0.3f, 0.3f, 0.4f);
            colors.highlightedColor = new Color(0.4f, 0.4f, 0.5f);
            colors.pressedColor = new Color(0.2f, 0.2f, 0.3f);
            button.colors = colors;

            button.onClick.AddListener(onClick);

            // Button text
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(buttonObj.transform);

            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var textComp = textObj.AddComponent<Text>();
            textComp.text = text;
            textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (textComp.font == null)
            {
                textComp.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }
            textComp.fontSize = 18;
            textComp.color = Color.white;
            textComp.alignment = TextAnchor.MiddleCenter;

            return button;
        }

        private IEnumerator GameLoop()
        {
            while (!isGameOver)
            {
                var currentPlayer = board.CurrentTurn == PieceColor.White ? whitePlayer : blackPlayer;

                if (currentPlayer == PlayerType.AI && !isThinking)
                {
                    isThinking = true;
                    yield return new WaitForSeconds(aiMoveDelay);

                    if (!isGameOver)
                    {
                        var ai = board.CurrentTurn == PieceColor.White ? whiteAI : blackAI;
                        var move = ai.GetBestMove(board);

                        if (move.HasValue)
                        {
                            board.MakeMove(move.Value);
                        }
                    }
                    isThinking = false;
                }

                yield return null;
            }
        }

        private void OnMoveMade(Move move)
        {
            // Clear selection when a move is made
            selectedSquare = null;
            currentLegalMoves = null;
            if (visualizer != null)
            {
                visualizer.ClearSelection();
            }
            UpdateUI();
        }

        private void OnGameOver(PieceColor winner)
        {
            isGameOver = true;
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (statusText == null) return;

            if (isGameOver)
            {
                board.IsGameOver(out PieceColor winner);
                if (winner == PieceColor.None)
                {
                    statusText.text = "Draw!";
                }
                else
                {
                    statusText.text = $"{winner} Wins!";
                }
                statusText.color = new Color(1f, 0.8f, 0.2f);
            }
            else
            {
                string turn = board.CurrentTurn == PieceColor.White ? "White" : "Black";
                string thinking = isThinking ? " (thinking...)" : "";
                statusText.text = $"{turn}'s Turn{thinking}";
                statusText.color = Color.white;

                if (board.IsInCheck(board.CurrentTurn))
                {
                    statusText.text += " - CHECK!";
                    statusText.color = new Color(1f, 0.4f, 0.4f);
                }
            }

            // Update move history
            if (moveHistoryText != null)
            {
                string history = "";
                for (int i = 0; i < board.MoveHistory.Count; i++)
                {
                    if (i % 2 == 0)
                    {
                        history += $"{i / 2 + 1}. ";
                    }
                    history += board.MoveHistory[i].ToString() + " ";
                    if (i % 2 == 1)
                    {
                        history += "\n";
                    }
                }
                moveHistoryText.text = history;
            }
        }

        private void UpdateButtonLabels()
        {
            if (toggleWhiteAIButton != null)
            {
                var text = toggleWhiteAIButton.GetComponentInChildren<Text>();
                if (text != null)
                {
                    text.text = $"White: {whitePlayer}";
                }
            }

            if (toggleBlackAIButton != null)
            {
                var text = toggleBlackAIButton.GetComponentInChildren<Text>();
                if (text != null)
                {
                    text.text = $"Black: {blackPlayer}";
                }
            }
        }

        private void OnRestartClicked()
        {
            StopAllCoroutines();
            board.OnMoveMade -= OnMoveMade;
            board.OnGameOver -= OnGameOver;

            board.InitializeBoard();
            visualizer.RefreshBoard();

            board.OnMoveMade += OnMoveMade;
            board.OnGameOver += OnGameOver;

            isGameOver = false;
            isThinking = false;
            UpdateUI();

            StartCoroutine(GameLoop());
        }

        private void OnToggleWhiteAI()
        {
            whitePlayer = whitePlayer == PlayerType.AI ? PlayerType.Human : PlayerType.AI;
            UpdateButtonLabels();
        }

        private void OnToggleBlackAI()
        {
            blackPlayer = blackPlayer == PlayerType.AI ? PlayerType.Human : PlayerType.AI;
            UpdateButtonLabels();
        }

        // Handle human player input
        private void Update()
        {
            if (isGameOver || isThinking) return;

            var currentPlayer = board.CurrentTurn == PieceColor.White ? whitePlayer : blackPlayer;
            if (currentPlayer != PlayerType.Human) return;

            // Mouse click to select/move pieces
            if (Input.GetMouseButtonDown(0))
            {
                HandleMouseClick();
            }
        }

        private Vector2Int? selectedSquare;
        private System.Collections.Generic.List<Move> currentLegalMoves;

        private void HandleMouseClick()
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            Plane boardPlane = new Plane(Vector3.up, Vector3.zero);

            if (boardPlane.Raycast(ray, out float distance))
            {
                Vector3 point = ray.GetPoint(distance);
                int x = Mathf.RoundToInt(point.x / squareSize);
                int y = Mathf.RoundToInt(point.z / squareSize);

                if (x >= 0 && x < 8 && y >= 0 && y < 8)
                {
                    var clickedSquare = new Vector2Int(x, y);
                    var piece = board.GetPiece(clickedSquare);

                    if (selectedSquare.HasValue)
                    {
                        // Try to make a move
                        var move = new Move(selectedSquare.Value, clickedSquare);
                        
                        // Check for pawn promotion
                        var movingPiece = board.GetPiece(selectedSquare.Value);
                        if (movingPiece.Type == PieceType.Pawn)
                        {
                            int promotionRow = movingPiece.Color == PieceColor.White ? 7 : 0;
                            if (clickedSquare.y == promotionRow)
                            {
                                move.Promotion = PieceType.Queen; // Auto-promote to queen
                            }
                        }

                        if (board.MakeMove(move))
                        {
                            selectedSquare = null;
                            currentLegalMoves = null;
                            visualizer.ClearSelection();
                            return;
                        }
                    }

                    // Select piece
                    if (!piece.IsEmpty && piece.Color == board.CurrentTurn)
                    {
                        selectedSquare = clickedSquare;
                        currentLegalMoves = board.GetLegalMovesForPiece(clickedSquare);
                        visualizer.ShowSelection(selectedSquare, currentLegalMoves);
                    }
                    else
                    {
                        selectedSquare = null;
                        currentLegalMoves = null;
                        visualizer.ClearSelection();
                    }
                }
            }
        }

        private void OnDestroy()
        {
            if (board != null)
            {
                board.OnMoveMade -= OnMoveMade;
                board.OnGameOver -= OnGameOver;
            }
        }
    }
}
