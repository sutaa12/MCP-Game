#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Chess.Editor
{
    public static class ChessEditorMenu
    {
        [MenuItem("Chess/Create Chess Scene", false, 1)]
        public static void CreateChessScene()
        {
            // Create a new scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Add chess game manager
            var gameManager = new GameObject("ChessGameManager");
            var manager = gameManager.AddComponent<ChessGameManager>();
            manager.whitePlayer = PlayerType.AI;
            manager.blackPlayer = PlayerType.AI;
            manager.aiDepth = 4;
            manager.aiMoveDelay = 0.5f;

            Debug.Log("[Chess] Created new Chess scene. Press Play to start!");
            
            // Mark scene as dirty so user can save it
            EditorSceneManager.MarkSceneDirty(scene);
        }

        [MenuItem("Chess/Add Chess to Current Scene", false, 2)]
        public static void AddChessToScene()
        {
            // Check if already exists
            if (Object.FindObjectOfType<ChessGameManager>() != null)
            {
                Debug.LogWarning("[Chess] ChessGameManager already exists in the scene!");
                return;
            }

            var gameManager = new GameObject("ChessGameManager");
            var manager = gameManager.AddComponent<ChessGameManager>();
            manager.whitePlayer = PlayerType.AI;
            manager.blackPlayer = PlayerType.AI;
            manager.aiDepth = 4;
            manager.aiMoveDelay = 0.5f;

            Selection.activeGameObject = gameManager;
            
            Debug.Log("[Chess] Added ChessGameManager to current scene. Press Play to start!");
        }

        [MenuItem("Chess/Play Chess (AI vs AI)", false, 20)]
        public static void PlayChessAIvsAI()
        {
            if (!Application.isPlaying)
            {
                EditorApplication.EnterPlaymode();
            }
        }

        [MenuItem("Chess/Documentation", false, 100)]
        public static void OpenDocumentation()
        {
            Debug.Log(@"
=== Chess Game Documentation ===

This is a fully automated chess game with AI players.

QUICK START:
1. Just press Play! The game auto-sets up everything.
2. Both players are AI by default.
3. Use UI buttons to toggle between AI and Human control.

FEATURES:
- Full chess rules (castling, en passant, promotion)
- Minimax AI with alpha-beta pruning
- Automatic 3D visualization
- Move history display
- Check/Checkmate detection

CONTROLS (Human mode):
- Click on a piece to select it
- Click on a valid square to move
- Pawns auto-promote to Queen

CUSTOMIZATION:
- Adjust AI depth in ChessGameManager inspector
- Change piece/board colors in ChessVisualizer
- Modify AI move delay for faster/slower games

================================
");
        }
    }
}
#endif
