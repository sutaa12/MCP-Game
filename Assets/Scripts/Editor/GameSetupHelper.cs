using UnityEngine;
using UnityEditor;
using TMPro;

/// <summary>
/// ゲームセットアップを自動化するエディタスクリプト
/// メニューから「Game Setup/Setup Game Scene」を選択して実行
/// </summary>
public class GameSetupHelper : EditorWindow
{
    [MenuItem("Game Setup/Setup Game Scene")]
    public static void SetupGameScene()
    {
        // タグの作成
        CreateTags();

        // プレハブの作成と設定
        SetupPrefabs();

        // プレイヤーの設定
        SetupPlayer();

        // UIの設定（GameManagerの設定より先に実行）
        SetupUI();

        // GameManagerの設定（UI作成後に実行）
        SetupGameManager();

        Debug.Log("ゲームセットアップが完了しました！");
    }

    private static void CreateTags()
    {
        // タグが存在しない場合は作成
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        string[] requiredTags = { "Player", "Enemy", "Bullet" };

        foreach (string tag in requiredTags)
        {
            bool exists = false;
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                SerializedProperty t = tagsProp.GetArrayElementAtIndex(i);
                if (t.stringValue.Equals(tag))
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
                SerializedProperty newTag = tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1);
                newTag.stringValue = tag;
                tagManager.ApplyModifiedProperties();
                Debug.Log($"Tag '{tag}' を作成しました。");
            }
        }
    }

    private static void SetupPrefabs()
    {
        // プレハブフォルダが存在しない場合は作成
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        // 弾のプレハブ
        GameObject bulletPrefab = GameObject.Find("BulletPrefab");
        if (bulletPrefab != null)
        {
            // Bulletスクリプトをアタッチ
            if (bulletPrefab.GetComponent<Bullet>() == null)
            {
                bulletPrefab.AddComponent<Bullet>();
            }

            // Tagを設定
            bulletPrefab.tag = "Bullet";

            // Rigidbodyを追加
            Rigidbody bulletRb = bulletPrefab.GetComponent<Rigidbody>();
            if (bulletRb == null)
            {
                bulletRb = bulletPrefab.AddComponent<Rigidbody>();
            }
            bulletRb.useGravity = false;

            // ColliderをTriggerに設定
            Collider bulletCollider = bulletPrefab.GetComponent<Collider>();
            if (bulletCollider != null)
            {
                bulletCollider.isTrigger = true;
            }

            // プレハブとして保存
            string bulletPath = "Assets/Prefabs/BulletPrefab.prefab";
            PrefabUtility.SaveAsPrefabAsset(bulletPrefab, bulletPath);
            Debug.Log("BulletPrefabを作成しました。");
        }

        // 敵のプレハブ
        GameObject enemyPrefab = GameObject.Find("EnemyPrefab");
        if (enemyPrefab != null)
        {
            // Enemyスクリプトをアタッチ
            if (enemyPrefab.GetComponent<Enemy>() == null)
            {
                enemyPrefab.AddComponent<Enemy>();
            }

            // Tagを設定
            enemyPrefab.tag = "Enemy";

            // Rigidbodyを追加
            Rigidbody enemyRb = enemyPrefab.GetComponent<Rigidbody>();
            if (enemyRb == null)
            {
                enemyRb = enemyPrefab.AddComponent<Rigidbody>();
            }
            enemyRb.useGravity = true;

            // プレハブとして保存
            string enemyPath = "Assets/Prefabs/EnemyPrefab.prefab";
            PrefabUtility.SaveAsPrefabAsset(enemyPrefab, enemyPath);
            Debug.Log("EnemyPrefabを作成しました。");
        }
    }

    private static void SetupPlayer()
    {
        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            // PlayerControllerをアタッチ
            PlayerController playerController = player.GetComponent<PlayerController>();
            if (playerController == null)
            {
                playerController = player.AddComponent<PlayerController>();
            }

            // Tagを設定
            player.tag = "Player";

            // CharacterControllerを追加（RequireComponentで自動追加されるが、念のため）
            if (player.GetComponent<CharacterController>() == null)
            {
                player.AddComponent<CharacterController>();
            }

            // カメラを子に設定（既に設定されている場合はスキップ）
            Camera mainCamera = Camera.main;
            if (mainCamera != null && mainCamera.transform.parent != player.transform)
            {
                mainCamera.transform.SetParent(player.transform);
                mainCamera.transform.localPosition = new Vector3(0, 0.5f, 0);
            }

            // 弾のプレハブを設定
            string bulletPrefabPath = "Assets/Prefabs/BulletPrefab.prefab";
            GameObject bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(bulletPrefabPath);
            if (bulletPrefab != null)
            {
                SerializedObject serializedPlayer = new SerializedObject(playerController);
                SerializedProperty bulletPrefabProp = serializedPlayer.FindProperty("bulletPrefab");
                if (bulletPrefabProp != null)
                {
                    bulletPrefabProp.objectReferenceValue = bulletPrefab;
                }
                serializedPlayer.ApplyModifiedProperties();
            }

            // カメラとFirePointを設定
            if (mainCamera != null)
            {
                SerializedObject serializedPlayer = new SerializedObject(playerController);
                SerializedProperty playerCameraProp = serializedPlayer.FindProperty("playerCamera");
                SerializedProperty firePointProp = serializedPlayer.FindProperty("firePoint");
                
                if (playerCameraProp != null)
                {
                    playerCameraProp.objectReferenceValue = mainCamera;
                }
                if (firePointProp != null)
                {
                    firePointProp.objectReferenceValue = mainCamera.transform;
                }
                serializedPlayer.ApplyModifiedProperties();
            }

            Debug.Log("Playerを設定しました（BulletPrefab、Camera、FirePointを自動設定）。");
        }
    }

    private static void SetupGameManager()
    {
        GameObject gameManagerObj = GameObject.Find("GameManager");
        if (gameManagerObj != null)
        {
            // GameManagerスクリプトをアタッチ
            GameManager gameManager = gameManagerObj.GetComponent<GameManager>();
            if (gameManager == null)
            {
                gameManager = gameManagerObj.AddComponent<GameManager>();
            }

            // SerializedObjectを使って設定を自動化
            SerializedObject serializedGameManager = new SerializedObject(gameManager);

            // 敵のプレハブを設定
            GameObject enemyPrefabObj = GameObject.Find("EnemyPrefab");
            if (enemyPrefabObj != null)
            {
                // プレハブが既に保存されている場合はそれを取得、なければシーン内のオブジェクトをプレハブ化
                string enemyPrefabPath = "Assets/Prefabs/EnemyPrefab.prefab";
                GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(enemyPrefabPath);
                
                if (enemyPrefab == null)
                {
                    // プレハブが存在しない場合は作成
                    enemyPrefab = PrefabUtility.SaveAsPrefabAsset(enemyPrefabObj, enemyPrefabPath);
                }

                SerializedProperty enemyPrefabProp = serializedGameManager.FindProperty("enemyPrefab");
                if (enemyPrefabProp != null)
                {
                    enemyPrefabProp.objectReferenceValue = enemyPrefab;
                }
            }

            // プレイヤーのPlayerControllerを設定
            GameObject player = GameObject.Find("Player");
            if (player != null)
            {
                PlayerController playerController = player.GetComponent<PlayerController>();
                if (playerController == null)
                {
                    playerController = player.AddComponent<PlayerController>();
                }

                SerializedProperty playerControllerProp = serializedGameManager.FindProperty("playerController");
                if (playerControllerProp != null)
                {
                    playerControllerProp.objectReferenceValue = playerController;
                }
            }

            // UI要素を設定
            Canvas canvas = Object.FindObjectOfType<Canvas>();
            if (canvas != null)
            {
                // スコア表示
                Transform scoreTextTransform = canvas.transform.Find("ScoreText");
                if (scoreTextTransform != null)
                {
                    TextMeshProUGUI scoreText = scoreTextTransform.GetComponent<TextMeshProUGUI>();
                    SerializedProperty scoreTextProp = serializedGameManager.FindProperty("scoreText");
                    if (scoreTextProp != null)
                    {
                        scoreTextProp.objectReferenceValue = scoreText;
                    }
                }

                // HP表示
                Transform healthTextTransform = canvas.transform.Find("HealthText");
                if (healthTextTransform != null)
                {
                    TextMeshProUGUI healthText = healthTextTransform.GetComponent<TextMeshProUGUI>();
                    SerializedProperty healthTextProp = serializedGameManager.FindProperty("healthText");
                    if (healthTextProp != null)
                    {
                        healthTextProp.objectReferenceValue = healthText;
                    }
                }

                // ゲームオーバー表示
                Transform gameOverTextTransform = canvas.transform.Find("GameOverText");
                if (gameOverTextTransform != null)
                {
                    TextMeshProUGUI gameOverText = gameOverTextTransform.GetComponent<TextMeshProUGUI>();
                    SerializedProperty gameOverTextProp = serializedGameManager.FindProperty("gameOverText");
                    if (gameOverTextProp != null)
                    {
                        gameOverTextProp.objectReferenceValue = gameOverText;
                    }
                }
            }

            // 変更を適用
            serializedGameManager.ApplyModifiedProperties();

            Debug.Log("GameManagerの設定を完了しました（プレハブ、プレイヤー、UI要素を自動設定）。");
        }
    }

    private static void SetupUI()
    {
        // Canvasが存在しない場合は作成
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }

        // スコア表示
        if (canvas.transform.Find("ScoreText") == null)
        {
            GameObject scoreTextObj = new GameObject("ScoreText");
            scoreTextObj.transform.SetParent(canvas.transform, false);
            TextMeshProUGUI scoreText = scoreTextObj.AddComponent<TextMeshProUGUI>();
            scoreText.text = "Score: 0";
            scoreText.fontSize = 36;
            scoreText.alignment = TextAlignmentOptions.TopLeft;
            RectTransform scoreRect = scoreTextObj.GetComponent<RectTransform>();
            scoreRect.anchorMin = new Vector2(0, 1);
            scoreRect.anchorMax = new Vector2(0, 1);
            scoreRect.anchoredPosition = new Vector2(50, -50);
        }

        // HP表示
        if (canvas.transform.Find("HealthText") == null)
        {
            GameObject healthTextObj = new GameObject("HealthText");
            healthTextObj.transform.SetParent(canvas.transform, false);
            TextMeshProUGUI healthText = healthTextObj.AddComponent<TextMeshProUGUI>();
            healthText.text = "HP: 100 / 100";
            healthText.fontSize = 36;
            healthText.alignment = TextAlignmentOptions.TopRight;
            RectTransform healthRect = healthTextObj.GetComponent<RectTransform>();
            healthRect.anchorMin = new Vector2(1, 1);
            healthRect.anchorMax = new Vector2(1, 1);
            healthRect.anchoredPosition = new Vector2(-50, -50);
        }

        // ゲームオーバー表示
        if (canvas.transform.Find("GameOverText") == null)
        {
            GameObject gameOverTextObj = new GameObject("GameOverText");
            gameOverTextObj.transform.SetParent(canvas.transform, false);
            gameOverTextObj.SetActive(false); // 最初は非表示
            TextMeshProUGUI gameOverText = gameOverTextObj.AddComponent<TextMeshProUGUI>();
            gameOverText.text = "Game Over\nPress R to Restart";
            gameOverText.fontSize = 48;
            gameOverText.alignment = TextAlignmentOptions.Center;
            gameOverText.color = Color.red;
            RectTransform gameOverRect = gameOverTextObj.GetComponent<RectTransform>();
            gameOverRect.anchorMin = new Vector2(0.5f, 0.5f);
            gameOverRect.anchorMax = new Vector2(0.5f, 0.5f);
            gameOverRect.anchoredPosition = Vector2.zero;
        }

        Debug.Log("UIを設定しました。");
    }
}

