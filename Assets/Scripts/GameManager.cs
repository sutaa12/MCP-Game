using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

namespace Game
{
    /// <summary>
    /// ゲーム全体を管理するシングルトンクラス。
    /// スコア管理、敵のスポーン、UI更新、ゲームオーバー処理を担当します。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("ゲーム設定")]
        [Tooltip("敵のプレハブ")]
        [SerializeField] private GameObject _enemyPrefab;
        [Tooltip("敵のスポーン間隔（秒）")]
        [SerializeField] private float _spawnInterval = 2.0f;
        [Tooltip("敵のスポーン距離（プレイヤーからの半径）")]
        [SerializeField] private float _spawnRadius = 20.0f;

        [Header("UI設定")]
        [Tooltip("スコア表示用のテキスト")]
        [SerializeField] private TMP_Text _scoreText;
        [Tooltip("HP表示用のテキスト")]
        [SerializeField] private TMP_Text _healthText;
        [Tooltip("ゲームオーバー表示用のテキスト")]
        [SerializeField] private TMP_Text _gameOverText;

        private int _score;
        private bool _isGameOver;
        private PlayerController _player;

        private void Awake()
        {
            // シングルトンパターンの実装
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            _score = 0;
            _isGameOver = false;
            Time.timeScale = 1.0f;

            // UI初期化
            UpdateUI();
            if (_gameOverText != null) _gameOverText.gameObject.SetActive(false);

            // プレイヤーの取得とイベント購読
            _player = FindAnyObjectByType<PlayerController>();
            if (_player != null)
            {
                _player.OnPlayerDied += GameOver;
            }
            else
            {
                Debug.LogWarning("PlayerController not found in the scene!");
            }

            // 敵のスポーン開始
            StartCoroutine(SpawnRoutine());
        }

        private void Update()
        {
            // UIの常時更新（HPなど変動するため）
            // イベントベースにするのが最適ですが、簡易実装としてUpdateで監視またはメソッド呼び出し
            if (!_isGameOver && _player != null)
            {
                // HPの更新はここで行うか、PlayerControllerからイベントを受け取るのが良い
                // ここでは簡易的にUpdateUIを呼び出す（最適化の余地あり）
                UpdateUI();
            }

            // リスタート処理
            if (_isGameOver && Input.GetKeyDown(KeyCode.R))
            {
                RestartGame();
            }
        }

        /// <summary>
        /// 敵を定期的にスポーンさせるコルーチン
        /// </summary>
        private IEnumerator SpawnRoutine()
        {
            while (!_isGameOver)
            {
                SpawnEnemy();
                yield return new WaitForSeconds(_spawnInterval);
            }
        }

        /// <summary>
        /// 敵を生成する処理
        /// </summary>
        private void SpawnEnemy()
        {
            if (_player == null || _enemyPrefab == null) return;

            // プレイヤーの周囲のランダムな位置を計算
            Vector2 randomCircle = Random.insideUnitCircle.normalized * _spawnRadius;
            Vector3 spawnPos = _player.transform.position + new Vector3(randomCircle.x, 0, randomCircle.y);

            // 敵を生成
            GameObject enemyObj = Instantiate(_enemyPrefab, spawnPos, Quaternion.identity);
            Enemy enemy = enemyObj.GetComponent<Enemy>();
            
            // ターゲットをセット
            if (enemy != null)
            {
                enemy.SetTarget(_player.transform);
            }
        }

        /// <summary>
        /// スコアを加算します。
        /// </summary>
        /// <param name="amount">加算量</param>
        public void AddScore(int amount)
        {
            if (_isGameOver) return;
            _score += amount;
            UpdateUI();
        }

        /// <summary>
        /// UIの表示を更新します。
        /// </summary>
        private void UpdateUI()
        {
            if (_scoreText != null)
            {
                _scoreText.text = $"Score: {_score}";
            }

            if (_healthText != null && _player != null)
            {
                _healthText.text = $"HP: {_player.CurrentHealth}";
            }
        }

        /// <summary>
        /// ゲームオーバー処理
        /// </summary>
        private void GameOver()
        {
            if (_isGameOver) return;

            _isGameOver = true;
            Debug.Log("Game Over!");

            if (_gameOverText != null)
            {
                _gameOverText.text = "GAME OVER\nPress 'R' to Restart";
                _gameOverText.gameObject.SetActive(true);
            }

            // 時間停止
            Time.timeScale = 0f;
        }

        /// <summary>
        /// ゲームを再起動します。
        /// </summary>
        private void RestartGame()
        {
            // 時間を戻す
            Time.timeScale = 1.0f;
            // 現在のシーンをリロード
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void OnDestroy()
        {
            // イベント購読解除
            if (_player != null)
            {
                _player.OnPlayerDied -= GameOver;
            }
        }
    }
}
