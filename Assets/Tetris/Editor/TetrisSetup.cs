using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;
using TMPro;

namespace TetrisGame.Editor
{
    public class TetrisSetup
    {
        [MenuItem("Tetris/Setup Game")]
        public static void Setup()
        {
            // 1. Create Scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/TetrisGame.unity");

            // 2. Create Assets (Sprite & Data)
            EnsureDirectories();
            Sprite blockSprite = CreateBlockSprite();
            TetrominoData data = CreateTetrominoData();
            GameObject blockPrefab = CreateBlockPrefab(blockSprite);
            GameObject blockUIPrefab = CreateBlockUIPrefab(blockSprite);

            // 3. Create Hierarchy
            GameObject gameRoot = new GameObject("GameRoot");
            GameObject boardRoot = new GameObject("BoardRoot");
            
            // UI Setup
            GameObject uiRoot = new GameObject("UI_Canvas");
            Canvas canvas = uiRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            uiRoot.AddComponent<CanvasScaler>();
            uiRoot.AddComponent<GraphicRaycaster>();

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            // 4. Add Components & Configure
            
            // GameRoot
            var gameManager = gameRoot.AddComponent<TetrisGameManager>();
            var inputHandler = gameRoot.AddComponent<TetrisInputHandler>();
            var audioSource = gameRoot.AddComponent<AudioSource>();

            // BoardRoot
            var board = boardRoot.AddComponent<TetrisBoard>();
            var controller = boardRoot.AddComponent<TetrominoController>();
            var renderer = boardRoot.AddComponent<BoardRenderer>();

            // UI Elements
            var uiControllerObj = new GameObject("TetrisUIController");
            uiControllerObj.transform.SetParent(uiRoot.transform, false);
            var uiController = uiControllerObj.AddComponent<TetrisUIController>();

            if (uiController == null)
            {
                Debug.LogError("Failed to add TetrisUIController. Make sure the script compiles correctly.");
                return;
            }

            // Create UI Layout
            var scoreText = CreateText(uiRoot.transform, "ScoreText", "SCORE\n0", new Vector2(-300, 300));
            var levelText = CreateText(uiRoot.transform, "LevelText", "LEVEL\n1", new Vector2(-300, 200));
            var linesText = CreateText(uiRoot.transform, "LinesText", "LINES\n0", new Vector2(-300, 100));
            
            var nextContainer = CreateContainer(uiRoot.transform, "NextContainer", new Vector2(300, 200));
            nextContainer.AddComponent<VerticalLayoutGroup>().spacing = 100;
            
            var holdContainer = CreateContainer(uiRoot.transform, "HoldContainer", new Vector2(-300, 0));

            // Create Panels and capture references
            var gameOverPanelObj = CreatePanel(uiRoot.transform, "GameOverPanel", "GAME OVER", out TextMeshProUGUI gameOverMsg);
            var retryButton = CreateButton(gameOverPanelObj.transform, "RetryButton", "Retry", new Vector2(0, -50));
            gameOverPanelObj.SetActive(false);

            var pausePanelObj = CreatePanel(uiRoot.transform, "PausePanel", "PAUSED", out TextMeshProUGUI pauseMsg);
            pausePanelObj.SetActive(false);

            // 5. Link References
            
            // TetrisGameManager
            gameManager.Board = board;
            gameManager.Controller = controller;
            gameManager.UI = uiController;
            gameManager.InputHandler = inputHandler;
            gameManager.Data = data;
            gameManager.AudioSource = audioSource;

            // TetrisBoard
            board.Data = data;

            // TetrominoController
            controller.Board = board;
            controller.Data = data;
            controller.GameManager = gameManager;
            controller.InputHandler = inputHandler;

            // BoardRenderer
            renderer.Board = board;
            renderer.Controller = controller;
            renderer.Data = data;
            renderer.BlockPrefab = blockPrefab;
            renderer.BoardOrigin = boardRoot.transform;

            // TetrisUIController
            uiController.ScoreText = scoreText;
            uiController.LevelText = levelText;
            uiController.LinesText = linesText;
            uiController.MessageText = gameOverMsg; 
            uiController.GameOverPanel = gameOverPanelObj;
            uiController.PausePanel = pausePanelObj;
            uiController.RetryButton = retryButton;
            uiController.NextContainer = nextContainer.transform;
            uiController.HoldContainer = holdContainer.transform;
            uiController.BlockUIPrefab = blockUIPrefab;
            uiController.Data = data;

            // 6. Camera Setup
            if (Camera.main != null)
            {
                Camera.main.transform.position = new Vector3(4.5f, 10f, -10f);
                Camera.main.orthographic = true;
                Camera.main.orthographicSize = 12f;
                Camera.main.backgroundColor = Color.black;
                Camera.main.clearFlags = CameraClearFlags.SolidColor;
            }

            // Save
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Tetris Setup Complete!");
        }

        private static void EnsureDirectories()
        {
            if (!Directory.Exists("Assets/Tetris/Resources"))
                Directory.CreateDirectory("Assets/Tetris/Resources");
        }

        private static Sprite CreateBlockSprite()
        {
            string path = "Assets/Tetris/Block.png";
            if (!File.Exists(path))
            {
                Texture2D texture = new Texture2D(32, 32);
                Color[] pixels = new Color[32 * 32];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
                texture.SetPixels(pixels);
                texture.Apply();
                byte[] bytes = texture.EncodeToPNG();
                File.WriteAllBytes(path, bytes);
                AssetDatabase.Refresh();
            }
            
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.SaveAndReimport();
            }
            
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static TetrominoData CreateTetrominoData()
        {
            string path = "Assets/Tetris/TetrominoData.asset";
            TetrominoData data = AssetDatabase.LoadAssetAtPath<TetrominoData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<TetrominoData>();
                data.InitializeDefaults();
                AssetDatabase.CreateAsset(data, path);
                AssetDatabase.SaveAssets();
            }
            return data;
        }

        private static GameObject CreateBlockPrefab(Sprite sprite)
        {
            string path = "Assets/Tetris/BlockPrefab.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            GameObject go = new GameObject("BlockPrefab");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateBlockUIPrefab(Sprite sprite)
        {
            string path = "Assets/Tetris/BlockUIPrefab.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            GameObject go = new GameObject("BlockUIPrefab");
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, string content, Vector2 pos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = content;
            tmp.fontSize = 24;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(200, 100);
            
            return tmp;
        }

        private static GameObject CreateContainer(Transform parent, string name, Vector2 pos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = pos;
            return go;
        }

        private static GameObject CreatePanel(Transform parent, string name, string title, out TextMeshProUGUI titleText)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            
            Image img = panel.AddComponent<Image>();
            img.color = new Color(0, 0, 0, 0.8f);
            
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;

            titleText = CreateText(panel.transform, "Title", title, new Vector2(0, 50));
            
            return panel;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 pos)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);
            
            Image img = btnObj.AddComponent<Image>();
            img.color = Color.white;
            
            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = img;
            
            RectTransform rect = btnObj.GetComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(160, 40);

            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform, false);
            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 20;
            tmp.color = Color.black;
            tmp.alignment = TextAlignmentOptions.Center;
            
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            return btn;
        }
    }
}

