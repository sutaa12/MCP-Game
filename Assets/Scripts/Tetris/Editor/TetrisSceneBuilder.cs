using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using Tetris.Core;
using Tetris.Data;
using Tetris.Visual;
using Tetris.UI;
using Tetris.Controller;

namespace Tetris.Editor
{
    /// <summary>
    /// テトリスゲームのシーンを自動構築するエディタースクリプト
    /// </summary>
    public class TetrisSceneBuilder : EditorWindow
    {
        [MenuItem("Tetris/Build Scene")]
        private static void BuildScene()
        {
            // 新しいシーンを作成
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = "TetrisGame";

            // 既存のGameObjectをクリア
            GameObject[] allObjects = Object.FindObjectsOfType<GameObject>();
            foreach (GameObject obj in allObjects)
            {
                if (obj.GetComponent<Camera>() == null && obj.GetComponent<Light>() == null && obj.name != "Main Camera" && obj.name != "Directional Light")
                {
                    Object.DestroyImmediate(obj);
                }
            }

            // カメラとライトの設定
            SetupCameraAndLight();

            // GameRoot作成
            GameObject gameRoot = CreateGameRoot();
            
            // BoardRoot作成
            GameObject boardRoot = CreateBoardRoot();
            
            // UIRoot作成
            GameObject uiRoot = CreateUIRoot();

            // EventSystem作成
            CreateEventSystem();

            // 参照を設定
            SetupReferences(gameRoot, boardRoot, uiRoot);

            // シーンを保存
            string scenePath = "Assets/Scenes/TetrisGame.unity";
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }
            EditorSceneManager.SaveScene(scene, scenePath);

            AssetDatabase.Refresh();
            Debug.Log("Tetris scene built successfully! Scene saved to: " + scenePath);
        }

        private static void SetupCameraAndLight()
        {
            // カメラを2D用に設定
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                mainCamera.orthographic = true;
                mainCamera.orthographicSize = 5f;
                mainCamera.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
            }
        }

        private static GameObject CreateGameRoot()
        {
            GameObject gameRoot = new GameObject("GameRoot");
            
            // TetrisGameManagerを追加
            TetrisGameManager manager = gameRoot.AddComponent<TetrisGameManager>();
            
            // TetrisInputHandlerを追加
            gameRoot.AddComponent<TetrisInputHandler>();
            
            // AudioSourceを追加
            AudioSource audioSource = gameRoot.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;

            return gameRoot;
        }

        private static GameObject CreateBoardRoot()
        {
            GameObject boardRoot = new GameObject("BoardRoot");
            
            // BoardRendererを追加
            BoardRenderer boardRenderer = boardRoot.AddComponent<BoardRenderer>();
            
            // BoardBlocks子オブジェクト
            GameObject boardBlocks = new GameObject("BoardBlocks");
            boardBlocks.transform.SetParent(boardRoot.transform);
            RectTransform boardBlocksRect = boardBlocks.AddComponent<RectTransform>();
            boardBlocksRect.anchoredPosition = Vector2.zero;
            boardBlocksRect.sizeDelta = new Vector2(300, 600);
            boardBlocksRect.anchorMin = new Vector2(0.5f, 0.5f);
            boardBlocksRect.anchorMax = new Vector2(0.5f, 0.5f);
            boardBlocksRect.pivot = new Vector2(0.5f, 0.5f);
            
            // CurrentPiece子オブジェクト
            GameObject currentPiece = new GameObject("CurrentPiece");
            currentPiece.transform.SetParent(boardRoot.transform);
            RectTransform currentPieceRect = currentPiece.AddComponent<RectTransform>();
            currentPieceRect.anchoredPosition = Vector2.zero;
            currentPieceRect.sizeDelta = new Vector2(300, 600);
            currentPieceRect.anchorMin = new Vector2(0.5f, 0.5f);
            currentPieceRect.anchorMax = new Vector2(0.5f, 0.5f);
            currentPieceRect.pivot = new Vector2(0.5f, 0.5f);

            return boardRoot;
        }

        private static GameObject CreateUIRoot()
        {
            // Canvas作成
            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            // TetrisUIControllerを追加
            TetrisUIController uiController = canvasObj.AddComponent<TetrisUIController>();

            // スコアテキスト
            GameObject scoreTextObj = CreateTextObject("ScoreText", "Score: 0", 24);
            scoreTextObj.transform.SetParent(canvasObj.transform);
            RectTransform scoreRect = scoreTextObj.GetComponent<RectTransform>();
            scoreRect.anchoredPosition = new Vector2(-800, 400);
            
            // レベルテキスト
            GameObject levelTextObj = CreateTextObject("LevelText", "Level: 1", 24);
            levelTextObj.transform.SetParent(canvasObj.transform);
            RectTransform levelRect = levelTextObj.GetComponent<RectTransform>();
            levelRect.anchoredPosition = new Vector2(-800, 350);
            
            // ラインテキスト
            GameObject linesTextObj = CreateTextObject("LinesText", "Lines: 0", 24);
            linesTextObj.transform.SetParent(canvasObj.transform);
            RectTransform linesRect = linesTextObj.GetComponent<RectTransform>();
            linesRect.anchoredPosition = new Vector2(-800, 300);

            // NextPanel
            GameObject nextPanel = CreatePanel("NextPanel", new Vector2(700, 400));
            nextPanel.transform.SetParent(canvasObj.transform);
            RectTransform nextPanelRect = nextPanel.GetComponent<RectTransform>();
            nextPanelRect.anchoredPosition = new Vector2(800, 300);

            // HoldPanel
            GameObject holdPanel = CreatePanel("HoldPanel", new Vector2(150, 150));
            holdPanel.transform.SetParent(canvasObj.transform);
            RectTransform holdPanelRect = holdPanel.GetComponent<RectTransform>();
            holdPanelRect.anchoredPosition = new Vector2(800, -200);

            // TitleMessage
            GameObject titleMessage = CreateTextObject("TitleMessage", "TETRIS\nPress any key to start", 48);
            titleMessage.transform.SetParent(canvasObj.transform);
            RectTransform titleRect = titleMessage.GetComponent<RectTransform>();
            titleRect.anchoredPosition = Vector2.zero;
            
            // PauseMessage
            GameObject pauseMessage = CreateTextObject("PauseMessage", "PAUSED\nPress ESC to resume", 48);
            pauseMessage.transform.SetParent(canvasObj.transform);
            RectTransform pauseRect = pauseMessage.GetComponent<RectTransform>();
            pauseRect.anchoredPosition = Vector2.zero;
            pauseMessage.SetActive(false);
            
            // GameOverMessage
            GameObject gameOverMessage = CreateTextObject("GameOverMessage", "GAME OVER", 48);
            gameOverMessage.transform.SetParent(canvasObj.transform);
            RectTransform gameOverRect = gameOverMessage.GetComponent<RectTransform>();
            gameOverRect.anchoredPosition = new Vector2(0, 100);
            gameOverMessage.SetActive(false);

            // RetryButton
            GameObject retryButtonObj = CreateButton("RetryButton", "Retry");
            retryButtonObj.transform.SetParent(canvasObj.transform);
            RectTransform retryRect = retryButtonObj.GetComponent<RectTransform>();
            retryRect.anchoredPosition = new Vector2(0, -100);
            retryButtonObj.SetActive(false);

            return canvasObj;
        }

        private static void CreateEventSystem()
        {
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        private static GameObject CreateTextObject(string name, string text, int fontSize)
        {
            GameObject textObj = new GameObject(name);
            TextMeshProUGUI textComp = textObj.AddComponent<TextMeshProUGUI>();
            textComp.text = text;
            textComp.fontSize = fontSize;
            textComp.color = Color.white;
            textComp.alignment = TextAlignmentOptions.Center;

            RectTransform rect = textObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(400, 100);
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);

            return textObj;
        }

        private static GameObject CreatePanel(string name, Vector2 size)
        {
            GameObject panelObj = new GameObject(name);
            Image image = panelObj.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.2f, 0.5f);

            RectTransform rect = panelObj.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);

            return panelObj;
        }

        private static GameObject CreateButton(string name, string buttonText)
        {
            GameObject buttonObj = new GameObject(name);
            Image image = buttonObj.AddComponent<Image>();
            image.color = new Color(0.2f, 0.6f, 0.2f);

            Button button = buttonObj.AddComponent<Button>();

            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(buttonObj.transform);
            TextMeshProUGUI textComp = textObj.AddComponent<TextMeshProUGUI>();
            textComp.text = buttonText;
            textComp.fontSize = 24;
            textComp.color = Color.white;
            textComp.alignment = TextAlignmentOptions.Center;

            RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
            buttonRect.sizeDelta = new Vector2(200, 60);
            buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
            buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
            buttonRect.pivot = new Vector2(0.5f, 0.5f);

            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.sizeDelta = buttonRect.sizeDelta;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            return buttonObj;
        }

        private static void SetupReferences(GameObject gameRoot, GameObject boardRoot, GameObject uiRoot)
        {
            TetrisGameManager manager = gameRoot.GetComponent<TetrisGameManager>();
            BoardRenderer boardRenderer = boardRoot.GetComponent<BoardRenderer>();
            TetrisUIController uiController = uiRoot.GetComponent<TetrisUIController>();

            // シリアライズされたフィールドにアクセスするためにリフレクションを使用
            var managerType = typeof(TetrisGameManager);
            var uiControllerField = managerType.GetField("uiController", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var boardRendererField = managerType.GetField("boardRenderer", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            if (uiControllerField != null)
            {
                uiControllerField.SetValue(manager, uiController);
            }
            if (boardRendererField != null)
            {
                boardRendererField.SetValue(manager, boardRenderer);
            }

            // AudioSourceを設定
            var audioSourceField = managerType.GetField("audioSource", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (audioSourceField != null)
            {
                audioSourceField.SetValue(manager, gameRoot.GetComponent<AudioSource>());
            }

            // BoardRendererの設定
            var boardRendererType = typeof(BoardRenderer);
            var boardBlocksParentField = boardRendererType.GetField("boardBlocksParent", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var currentPieceParentField = boardRendererType.GetField("currentPieceParent", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            Transform boardBlocks = boardRoot.transform.Find("BoardBlocks");
            Transform currentPiece = boardRoot.transform.Find("CurrentPiece");

            if (boardBlocksParentField != null && boardBlocks != null)
            {
                boardBlocksParentField.SetValue(boardRenderer, boardBlocks);
            }
            if (currentPieceParentField != null && currentPiece != null)
            {
                currentPieceParentField.SetValue(boardRenderer, currentPiece);
            }

            // UIControllerの設定（後でPrefabを設定する必要がある）
            SetupUIControllerReferences(uiController, uiRoot);
        }

        private static void SetupUIControllerReferences(TetrisUIController uiController, GameObject uiRoot)
        {
            var uiControllerType = typeof(TetrisUIController);
            
            // テキスト参照を設定
            SetFieldValue(uiController, uiControllerType, "scoreText", uiRoot.transform.Find("ScoreText")?.GetComponent<TextMeshProUGUI>());
            SetFieldValue(uiController, uiControllerType, "levelText", uiRoot.transform.Find("LevelText")?.GetComponent<TextMeshProUGUI>());
            SetFieldValue(uiController, uiControllerType, "linesText", uiRoot.transform.Find("LinesText")?.GetComponent<TextMeshProUGUI>());
            
            // パネル参照を設定
            SetFieldValue(uiController, uiControllerType, "nextPiecesParent", uiRoot.transform.Find("NextPanel"));
            SetFieldValue(uiController, uiControllerType, "holdPieceParent", uiRoot.transform.Find("HoldPanel"));
            
            // メッセージ参照を設定
            SetFieldValue(uiController, uiControllerType, "titleMessage", uiRoot.transform.Find("TitleMessage")?.gameObject);
            SetFieldValue(uiController, uiControllerType, "pauseMessage", uiRoot.transform.Find("PauseMessage")?.gameObject);
            SetFieldValue(uiController, uiControllerType, "gameOverMessage", uiRoot.transform.Find("GameOverMessage")?.gameObject);
            SetFieldValue(uiController, uiControllerType, "retryButton", uiRoot.transform.Find("RetryButton")?.GetComponent<Button>());
        }

        private static void SetFieldValue(object obj, System.Type type, string fieldName, object value)
        {
            var field = type.GetField(fieldName, 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null && value != null)
            {
                field.SetValue(obj, value);
            }
        }

        [MenuItem("Tetris/Create Block Prefabs")]
        private static void CreateBlockPrefabs()
        {
            // Prefabsフォルダを作成
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            {
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            }

            // BlockPrefab（盤面用、30x30）
            GameObject blockPrefab = new GameObject("BlockPrefab");
            Image blockImage = blockPrefab.AddComponent<Image>();
            blockImage.color = Color.white;
            blockImage.raycastTarget = false;
            
            BlockView blockView = blockPrefab.AddComponent<BlockView>();
            
            RectTransform rect = blockPrefab.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(30, 30);

            string blockPrefabPath = "Assets/Prefabs/BlockPrefab.prefab";
            PrefabUtility.SaveAsPrefabAsset(blockPrefab, blockPrefabPath);
            Object.DestroyImmediate(blockPrefab);

            // NextBlockPrefab（Next表示用、20x20）
            GameObject nextBlockPrefab = new GameObject("NextBlockPrefab");
            Image nextBlockImage = nextBlockPrefab.AddComponent<Image>();
            nextBlockImage.color = Color.white;
            nextBlockImage.raycastTarget = false;
            
            BlockView nextBlockView = nextBlockPrefab.AddComponent<BlockView>();
            
            RectTransform nextRect = nextBlockPrefab.GetComponent<RectTransform>();
            nextRect.sizeDelta = new Vector2(20, 20);

            string nextBlockPrefabPath = "Assets/Prefabs/NextBlockPrefab.prefab";
            PrefabUtility.SaveAsPrefabAsset(nextBlockPrefab, nextBlockPrefabPath);
            Object.DestroyImmediate(nextBlockPrefab);

            // NextPiecePrefab
            GameObject nextPiecePrefab = new GameObject("NextPiecePrefab");
            NextPieceView nextPieceView = nextPiecePrefab.AddComponent<NextPieceView>();
            RectTransform nextPieceRect = nextPiecePrefab.AddComponent<RectTransform>();
            nextPieceRect.sizeDelta = new Vector2(80, 80);

            string nextPiecePrefabPath = "Assets/Prefabs/NextPiecePrefab.prefab";
            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(nextPiecePrefab, nextPiecePrefabPath);
            Object.DestroyImmediate(nextPiecePrefab);

            // Prefabに対してSerializedObjectを使ってフィールドを設定
            UnityEditor.SerializedObject serializedObject = new UnityEditor.SerializedObject(savedPrefab);
            NextPieceView prefabNextPieceView = savedPrefab.GetComponent<NextPieceView>();
            UnityEditor.SerializedObject prefabSerialized = new UnityEditor.SerializedObject(prefabNextPieceView);
            
            GameObject nextBlockPrefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(nextBlockPrefabPath);
            prefabSerialized.FindProperty("blockPrefab").objectReferenceValue = nextBlockPrefabAsset;
            prefabSerialized.FindProperty("blocksParent").objectReferenceValue = savedPrefab.transform;
            prefabSerialized.FindProperty("blockSize").floatValue = 20f;
            prefabSerialized.ApplyModifiedProperties();
            
            // Prefabを再保存
            PrefabUtility.SaveAsPrefabAsset(savedPrefab, nextPiecePrefabPath);

            AssetDatabase.Refresh();
            Debug.Log("Block prefabs created successfully!");
        }

        private static void SetupPrefabReferences()
        {
            // シーンが開かれている場合、Prefab参照を設定
            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.IsValid() && activeScene.isLoaded)
            {
                // BoardRendererにPrefabを設定
                BoardRenderer boardRenderer = Object.FindObjectOfType<BoardRenderer>();
                if (boardRenderer != null)
                {
                    GameObject blockPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/BlockPrefab.prefab");
                    var boardRendererType = typeof(BoardRenderer);
                    var blockPrefabField = boardRendererType.GetField("blockPrefab", 
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (blockPrefabField != null && blockPrefab != null)
                    {
                        blockPrefabField.SetValue(boardRenderer, blockPrefab);
                    }
                }

                // UIControllerにPrefabを設定
                TetrisUIController uiController = Object.FindObjectOfType<TetrisUIController>();
                if (uiController != null)
                {
                    GameObject nextPiecePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/NextPiecePrefab.prefab");
                    var uiControllerType = typeof(TetrisUIController);
                    var nextPiecePrefabField = uiControllerType.GetField("nextPiecePrefab", 
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (nextPiecePrefabField != null && nextPiecePrefab != null)
                    {
                        nextPiecePrefabField.SetValue(uiController, nextPiecePrefab);
                    }
                }

                EditorSceneManager.MarkSceneDirty(activeScene);
                Debug.Log("Prefab references set in scene!");
            }
        }

        [MenuItem("Tetris/Complete Setup")]
        private static void CompleteSetup()
        {
            Debug.Log("Starting complete Tetris setup...");

            // 1. テトリミノデータを生成
            Debug.Log("Step 1/5: Generating Tetromino Data...");
            TetrominoDataGenerator.GenerateAllTetrominoData();

            // 2. Prefabを作成
            Debug.Log("Step 2/5: Creating Block Prefabs...");
            CreateBlockPrefabs();

            // 3. シーンを構築
            Debug.Log("Step 3/5: Building Scene...");
            BuildScene();

            // 4. Prefab参照を設定
            Debug.Log("Step 4/5: Setting up Prefab References...");
            SetupPrefabReferences();

            // 5. テトリミノデータ配列を設定
            Debug.Log("Step 5/5: Setting up Tetromino Data Array...");
            SetupTetrominoDataArray();

            Debug.Log("=== Complete setup finished! Scene is ready to play. ===");
            Debug.Log("Press Play button to start the game!");
        }

        private static void SetupTetrominoDataArray()
        {
            // アクティブなシーンからTetrisGameManagerを取得
            TetrisGameManager manager = Object.FindObjectOfType<TetrisGameManager>();
            if (manager == null)
            {
                Debug.LogWarning("TetrisGameManager not found in scene. Please run 'Tetris/Build Scene' first.");
                return;
            }

            // テトリミノデータをロード
            TetrominoData[] tetrominoDataArray = new TetrominoData[7];
            string dataFolder = "Assets/Scripts/Tetris/Data/Resources";
            
            tetrominoDataArray[0] = AssetDatabase.LoadAssetAtPath<TetrominoData>($"{dataFolder}/TetrominoData_I.asset");
            tetrominoDataArray[1] = AssetDatabase.LoadAssetAtPath<TetrominoData>($"{dataFolder}/TetrominoData_O.asset");
            tetrominoDataArray[2] = AssetDatabase.LoadAssetAtPath<TetrominoData>($"{dataFolder}/TetrominoData_T.asset");
            tetrominoDataArray[3] = AssetDatabase.LoadAssetAtPath<TetrominoData>($"{dataFolder}/TetrominoData_S.asset");
            tetrominoDataArray[4] = AssetDatabase.LoadAssetAtPath<TetrominoData>($"{dataFolder}/TetrominoData_Z.asset");
            tetrominoDataArray[5] = AssetDatabase.LoadAssetAtPath<TetrominoData>($"{dataFolder}/TetrominoData_J.asset");
            tetrominoDataArray[6] = AssetDatabase.LoadAssetAtPath<TetrominoData>($"{dataFolder}/TetrominoData_L.asset");

            // すべてのデータがロードされているか確認
            bool allLoaded = true;
            for (int i = 0; i < 7; i++)
            {
                if (tetrominoDataArray[i] == null)
                {
                    Debug.LogWarning($"TetrominoData at index {i} could not be loaded. Please run 'Tetris/Generate Tetromino Data' first.");
                    allLoaded = false;
                }
            }

            if (allLoaded)
            {
                // リフレクションを使って配列を設定
                var managerType = typeof(TetrisGameManager);
                var arrayField = managerType.GetField("tetrominoDataArray", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                
                if (arrayField != null)
                {
                    arrayField.SetValue(manager, tetrominoDataArray);
                    EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
                    Debug.Log("Tetromino Data Array set successfully!");
                }
                else
                {
                    Debug.LogError("Could not find tetrominoDataArray field in TetrisGameManager.");
                }
            }
        }
    }
}
