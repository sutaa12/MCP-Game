using UnityEngine;

namespace Game
{
    /// <summary>
    /// プレイヤーが発射する弾丸を制御するクラス。
    /// 前方に直進し、敵に当たるとダメージを与えて消滅します。
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public class Bullet : MonoBehaviour
    {
        [Header("弾丸設定")]
        [Tooltip("弾丸の移動速度")]
        [SerializeField] private float _speed = 20f;

        [Tooltip("敵に与えるダメージ量")]
        [SerializeField] private int _damage = 1;

        [Tooltip("自動消滅までの時間（秒）")]
        [SerializeField] private float _lifeTime = 3f;

        private Rigidbody _rb;

        /// <summary>
        /// 初期化処理。
        /// </summary>
        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            // 重力を無効化
            _rb.useGravity = false;
            // トリガーモード推奨だが、Rigidbody移動のためIsTriggerはCollider側で設定することを想定
            // ここでは念のためCollisionDetectionModeを設定
            _rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        /// <summary>
        /// 生成時に直進を開始し、寿命設定を行います。
        /// </summary>
        private void Start()
        {
            // カメラ正面（生成時の向き）に向かって速度を設定
            _rb.linearVelocity = transform.forward * _speed;

            // 一定時間後に自動消滅
            Destroy(gameObject, _lifeTime);
        }

        /// <summary>
        /// 衝突判定。
        /// ColliderがTrigger設定の場合はOnTriggerEnterを使用します。
        /// </summary>
        /// <param name="other">衝突した相手のCollider</param>
        private void OnTriggerEnter(Collider other)
        {
            // 敵キャラクターへのダメージ処理
            // Enemyクラスが存在することを前提としています
            var enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(_damage);
                Destroy(gameObject);
            }
            // 壁など、敵以外に当たった場合も消滅させる場合は以下を有効化
            // else if (!other.CompareTag("Player")) { Destroy(gameObject); }
        }
    }
}
