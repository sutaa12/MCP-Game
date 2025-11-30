using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// ゲーム全体の管理を行うシングルトンコンポーネント
/// スコア管理、敵のスポーン、UI更新、ゲームオーバー処理を担当
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("シングルトン")]
    public static GameManager Instance { get; private set; }

    [Header("プレハブ設定")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject playerPrefab; // プレイヤーのプレハブ（必要に応じて）

    [Header("スポーン設定")]
    [SerializeField] private float spawnInterval = 2f; // 敵をスポーンする間隔（秒）
    [SerializeField] private float spawnDistance = 10f; // プレイヤーからのスポーン距離
    [SerializeField] private float spawnHeight = 0f; // スポーンの高さ

    [Header("UI設定")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text gameOverText;

    [Header("参照")]
    [SerializeField] private PlayerController playerController;

    // ゲーム状態
    private int score = 0;
    private bool isGameOver = false;
    private Coroutine spawnCoroutine;

    /// <summary>
    /// 現在のスコアを取得
    /// </summary>
    public int Score => score;

    /// <summary>
    /// ゲームが終了しているかどうか
    /// </summary>
    public bool IsGameOver => isGameOver;

    private void Awake()
    {
        // シングルトンの設定
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            // 既にインスタンスが存在する場合は破壊
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // プレイヤーが設定されていない場合は、シーン内のプレイヤーを探す
        if (playerController == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerController = playerObj.GetComponent<PlayerController>();
            }
        }

        // プレイヤーの死亡イベントを購読
        if (playerController != null)
        {
            playerController.PlayerDied.AddListener(OnPlayerDied);
        }

        // UIの初期化
        gameOverText.gameObject.SetActive(false);
        UpdateUI();

        // 敵のスポーンを開始
        StartSpawning();
    }

    private void Update()
    {
        // Rキーでリスタート
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }

        // UIを更新（HPは毎フレーム更新）
        if (!isGameOver && playerController != null)
        {
            UpdateUI();
        }
    }

    /// <summary>
    /// 敵のスポーンを開始する
    /// </summary>
    private void StartSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
        }

        spawnCoroutine = StartCoroutine(SpawnEnemyCoroutine());
    }

    /// <summary>
    /// 敵を定期的にスポーンするコルーチン
    /// </summary>
    private IEnumerator SpawnEnemyCoroutine()
    {
        while (!isGameOver)
        {
            yield return new WaitForSeconds(spawnInterval);
            
            if (!isGameOver)
            {
                SpawnEnemy();
            }
        }
    }

    /// <summary>
    /// 敵をプレイヤーの周囲にランダムにスポーンする
    /// </summary>
    public void SpawnEnemy()
    {
        // プレイヤーが存在しない場合は処理しない
        if (playerController == null || enemyPrefab == null)
        {
            return;
        }

        // プレイヤーの位置を取得
        Vector3 playerPosition = playerController.transform.position;

        // ランダムな角度を決定（0～360度）
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

        // ランダムな距離を決定（スポーン距離の範囲内）
        float distance = Random.Range(spawnDistance * 0.8f, spawnDistance * 1.2f);

        // スポーン位置を計算
        Vector3 spawnPosition = new Vector3(
            playerPosition.x + Mathf.Cos(angle) * distance,
            playerPosition.y + spawnHeight,
            playerPosition.z + Mathf.Sin(angle) * distance
        );

        // 敵を生成
        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        // 敵のターゲット（プレイヤー）を設定
        Enemy enemyScript = enemy.GetComponent<Enemy>();
        if (enemyScript != null && playerController != null)
        {
            enemyScript.SetTarget(playerController.transform);
        }
    }

    /// <summary>
    /// スコアを加算する
    /// </summary>
    /// <param name="points">加算するスコア</param>
    public void AddScore(int points)
    {
        if (isGameOver)
        {
            return;
        }

        score += points;
        UpdateUI();
    }

    /// <summary>
    /// UIを更新する
    /// </summary>
    public void UpdateUI()
    {
        // スコア表示
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }

        // HP表示
        if (healthText != null && playerController != null)
        {
            healthText.text = $"HP: {playerController.CurrentHP} / {playerController.MaxHP}";
        }
    }

    /// <summary>
    /// プレイヤーが死亡したときの処理
    /// </summary>
    private void OnPlayerDied()
    {
        GameOver();
    }

    /// <summary>
    /// ゲームオーバー処理
    /// </summary>
    public void GameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;

        // 敵のスポーンを停止
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }

        // ゲームを一時停止
        Time.timeScale = 0f;

        // ゲームオーバーUIを表示
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "Game Over\nPress R to Restart";
        }

        Debug.Log("ゲームオーバー");
    }

    /// <summary>
    /// ゲームをリスタートする
    /// </summary>
    public void RestartGame()
    {
        // タイムスケールを元に戻す
        Time.timeScale = 1f;

        // シーンをリロード
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    private void OnDestroy()
    {
        // プレイヤーの死亡イベントから購読を解除
        if (playerController != null)
        {
            playerController.PlayerDied.RemoveListener(OnPlayerDied);
        }
    }
}

/*
使い方：
1. 空のGameObjectを作成し、「GameManager」と名前を付ける
2. このスクリプトをアタッチ
3. Inspectorで以下の設定を行う：
   - EnemyPrefab: 敵のプレハブを設定
   - PlayerPrefab: 必要に応じて設定（通常はシーン内のプレイヤーを使用）
   - SpawnInterval: 敵をスポーンする間隔（デフォルト2秒）
   - SpawnDistance: プレイヤーからのスポーン距離
   - PlayerController: プレイヤーのPlayerControllerコンポーネントを設定
   - ScoreText: スコア表示用のTextMeshProコンポーネント
   - HealthText: HP表示用のTextMeshProコンポーネント
   - GameOverText: ゲームオーバー表示用のTextMeshProコンポーネント

UIの設定：
1. Canvasを作成
2. TextMeshProのText要素を3つ作成：
   - ScoreText: スコア表示用（左上など）
   - HealthText: HP表示用（右上など）
   - GameOverText: ゲームオーバー用（中央、最初は非表示）

操作：
- Rキー: ゲームをリスタート（シーンをリロード）

注意：
- このスクリプトはシングルトンなので、シーン内に1つだけ配置してください
- プレイヤーのTagは「Player」に設定してください
- 敵のTagは「Enemy」に設定してください
*/

