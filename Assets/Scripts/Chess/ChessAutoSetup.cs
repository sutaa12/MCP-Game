using UnityEngine;
using UnityEngine.SceneManagement;

namespace Chess
{
    /// <summary>
    /// Automatically sets up the chess game when any scene loads.
    /// No manual setup required - just enter Play mode!
    /// </summary>
    public static class ChessAutoSetup
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoSetup()
        {
            // Check if ChessGameManager already exists
            if (Object.FindObjectOfType<ChessGameManager>() != null)
            {
                Debug.Log("[Chess] ChessGameManager already exists, skipping auto-setup.");
                return;
            }

            Debug.Log("[Chess] Auto-setting up chess game...");

            // Create the game manager - it will set up everything else
            var gameManager = new GameObject("ChessGameManager");
            var manager = gameManager.AddComponent<ChessGameManager>();

            // Configure defaults
            manager.whitePlayer = PlayerType.AI;
            manager.blackPlayer = PlayerType.AI;
            manager.aiDepth = 4;
            manager.aiMoveDelay = 0.5f;
            manager.squareSize = 1f;

            Debug.Log("[Chess] Chess game setup complete! Both players are AI by default.");
            Debug.Log("[Chess] Use the UI buttons to toggle between AI and Human control.");
        }
    }
}
