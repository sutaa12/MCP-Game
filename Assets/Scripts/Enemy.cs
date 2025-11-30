using UnityEngine;

namespace Game
{
    /// <summary>
    /// 敵キャラクターの制御クラス。
    /// プレイヤーに向かって移動し、接触または攻撃を受けて死亡します。
    /// </summary>
    public class Enemy : MonoBehaviour
    {
        [Header("設定データ")]
        [Tooltip("敵のパラメータデータ（ScriptableObject）")]
        [SerializeField] private EnemyData _data;

        // 実行時のステータス
        private int _currentHealth;
        private Transform _target;

        /// <summary>
        /// ターゲット（プレイヤー）を設定します。
        /// </summary>
        /// <param name="target">プレイヤーのTransform</param>
        public void SetTarget(Transform target)
        {
            _target = target;
        }

        private void Start()
        {
            // データが設定されていない場合はデフォルト値を使用または警告
            if (_data != null)
            {
                _currentHealth = _data.MaxHealth;
            }
            else
            {
                Debug.LogError("EnemyData is not assigned!");
                _currentHealth = 3; // フォールバック
            }
        }

        private void Update()
        {
            if (_target == null) return;

            // プレイヤーの方を向く
            transform.LookAt(_target);

            // 移動処理（直進）
            float speed = _data != null ? _data.MoveSpeed : 3f;
            transform.Translate(Vector3.forward * speed * Time.deltaTime);

            // プレイヤーとの距離判定（自爆）
            float distance = Vector3.Distance(transform.position, _target.position);
            float explodeDist = _data != null ? _data.SelfDestructDistance : 1.0f;

            if (distance < explodeDist)
            {
                SelfDestruct();
            }
        }

        /// <summary>
        /// ダメージを受ける処理。
        /// </summary>
        /// <param name="damage">ダメージ量</param>
        public void TakeDamage(int damage)
        {
            _currentHealth -= damage;
            if (_currentHealth <= 0)
            {
                Die();
            }
        }

        /// <summary>
        /// 死亡処理（プレイヤーによる撃破）。
        /// </summary>
        private void Die()
        {
            // スコア加算
            if (GameManager.Instance != null && _data != null)
            {
                GameManager.Instance.AddScore(_data.ScoreValue);
            }

            Destroy(gameObject);
        }

        /// <summary>
        /// 自爆処理（プレイヤーへのダメージ）。
        /// </summary>
        private void SelfDestruct()
        {
            // プレイヤーにダメージを与える
            var player = _target.GetComponent<PlayerController>();
            if (player != null && _data != null)
            {
                player.TakeDamage(_data.Damage);
            }

            // エフェクトなどがあればここで再生
            Destroy(gameObject);
        }
    }
}
