using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.UI;
using Game;

public class GameSetup : EditorWindow
{
    [MenuItem("Game/Setup Scene")]
    public static void Setup()
    {
        // 1. Folders
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");

        // 2. Enemy Data
        EnemyData enemyData = AssetDatabase.LoadAssetAtPath<EnemyData>("Assets/Resources/DefaultEnemyData.asset");
        if (enemyData == null)
        {
            enemyData = ScriptableObject.CreateInstance<EnemyData>();
            enemyData.MaxHealth = 3;
            enemyData.MoveSpeed = 3.0f;
            enemyData.Damage = 10;
            enemyData.ScoreValue = 100;
            enemyData.SelfDestructDistance = 1.0f;
            AssetDatabase.CreateAsset(enemyData, "Assets/Resources/DefaultEnemyData.asset");
        }

        // 3. Bullet Prefab
        GameObject bulletObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bulletObj.name = "Bullet";
        bulletObj.transform.localScale = Vector3.one * 0.2f;
        
        // Remove default collider to replace or configure
        // SphereCollider sc = bulletObj.GetComponent<SphereCollider>(); // Already exists
        // sc.isTrigger = true; // Bullet script uses OnTriggerEnter, so this should be trigger
        
        Rigidbody bulletRb = bulletObj.AddComponent<Rigidbody>();
        bulletRb.useGravity = false;
        bulletRb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        Bullet bulletScript = bulletObj.AddComponent<Bullet>();
        // Fields are private serialized, so we use SerializedObject to set them if needed, 
        // but default values in script are fine.
        
        // Set Collider to Trigger
        bulletObj.GetComponent<Collider>().isTrigger = true;

        // Create Prefab
        GameObject bulletPrefab = PrefabUtility.SaveAsPrefabAsset(bulletObj, "Assets/Prefabs/Bullet.prefab");
        DestroyImmediate(bulletObj);

        // 4. Enemy Prefab
        GameObject enemyObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        enemyObj.name = "Enemy";
        
        Rigidbody enemyRb = enemyObj.AddComponent<Rigidbody>();
        enemyRb.useGravity = false;
        enemyRb.isKinematic = true; // Moved by transform
        
        enemyObj.GetComponent<Collider>().isTrigger = true; // Trigger for bullet interaction

        Enemy enemyScript = enemyObj.AddComponent<Enemy>();
        
        // Assign Data using SerializedObject
        SerializedObject enemySo = new SerializedObject(enemyScript);
        enemySo.FindProperty("_data").objectReferenceValue = enemyData;
        enemySo.ApplyModifiedProperties();

        GameObject enemyPrefab = PrefabUtility.SaveAsPrefabAsset(enemyObj, "Assets/Prefabs/Enemy.prefab");
        DestroyImmediate(enemyObj);

        // 5. Player
        GameObject playerObj = GameObject.Find("Player");
        if (playerObj == null)
        {
            playerObj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerObj.name = "Player";
            playerObj.transform.position = new Vector3(0, 1, 0);
        }

        // Remove default capsule collider if CharacterController adds its own? 
        // CC acts as collider. But Primitive comes with CapsuleCollider.
        // PlayerController requires CharacterController.
        if (playerObj.GetComponent<CharacterController>() == null)
            playerObj.AddComponent<CharacterController>();
            
        PlayerController playerScript = playerObj.GetComponent<PlayerController>();
        if (playerScript == null) playerScript = playerObj.AddComponent<PlayerController>();

        SerializedObject playerSo = new SerializedObject(playerScript);
        playerSo.FindProperty("_bulletPrefab").objectReferenceValue = bulletPrefab;
        playerSo.ApplyModifiedProperties();

        // Camera Setup
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.transform.SetParent(playerObj.transform);
            mainCam.transform.localPosition = new Vector3(0, 0.6f, 0);
            mainCam.transform.localRotation = Quaternion.identity;
        }

        // 6. UI
        GameObject canvasObj = GameObject.Find("Canvas");
        if (canvasObj == null)
        {
            canvasObj = new GameObject("Canvas");
            canvasObj.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        // Helper to create TMP Text
        TMP_Text CreateText(string name, string content, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, float fontSize, Color color)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(canvasObj.transform, false);
            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = color;
            
            RectTransform rt = textObj.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(300, 50);
            
            return tmp;
        }

        TMP_Text scoreText = CreateText("ScoreText", "Score: 0", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -20), 36, Color.white);
        TMP_Text healthText = CreateText("HealthText", "HP: 100", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -70), 36, Color.green);
        TMP_Text gameOverText = CreateText("GameOverText", "GAME OVER", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 72, Color.red);
        gameOverText.alignment = TextAlignmentOptions.Center;
        gameOverText.gameObject.SetActive(false);

        // 7. GameManager
        GameObject gmObj = GameObject.Find("GameManager");
        if (gmObj == null) gmObj = new GameObject("GameManager");
        
        GameManager gmScript = gmObj.GetComponent<GameManager>();
        if (gmScript == null) gmScript = gmObj.AddComponent<GameManager>();

        SerializedObject gmSo = new SerializedObject(gmScript);
        gmSo.FindProperty("_enemyPrefab").objectReferenceValue = enemyPrefab;
        gmSo.FindProperty("_scoreText").objectReferenceValue = scoreText;
        gmSo.FindProperty("_healthText").objectReferenceValue = healthText;
        gmSo.FindProperty("_gameOverText").objectReferenceValue = gameOverText;
        gmSo.ApplyModifiedProperties();

        AssetDatabase.SaveAssets();
        Debug.Log("Game Setup Complete!");
    }
}
