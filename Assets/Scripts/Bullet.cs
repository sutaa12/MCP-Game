using UnityEngine;

/// <summary>
/// プレイヤーが発射する弾丸の動作を管理するコンポーネント
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [Header("弾の設定")]
    [SerializeField] private float speed = 20f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifetime = 3f; // 自動消滅までの時間（秒）

    private Rigidbody rb;
    private float spawnTime;

    private void Start()
    {
        // Rigidbodyの取得と設定
        rb = GetComponent<Rigidbody>();
        
        // 重力を無効化
        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = false;
        }

        // 生成時刻を記録
        spawnTime = Time.time;

        // 前方に速度を設定
        if (rb != null)
        {
            rb.linearVelocity = transform.forward * speed;
        }
    }

    private void Update()
    {
        // 一定時間経過したら自動消滅
        if (Time.time - spawnTime >= lifetime)
        {
            DestroyBullet();
        }
    }

    /// <summary>
    /// 衝突判定（Trigger使用時）
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        // プレイヤー自身や他の弾には当たらないようにする
        if (other.CompareTag("Player") || other.CompareTag("Bullet"))
        {
            return;
        }

        // 敵に当たった場合
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                // 敵にダメージを与える
                enemy.TakeDamage(damage);
            }

            // 弾を破壊
            DestroyBullet();
        }
        else
        {
            // 敵以外のオブジェクト（壁など）に当たった場合も弾を破壊
            DestroyBullet();
        }
    }

    /// <summary>
    /// 弾を破壊する
    /// </summary>
    private void DestroyBullet()
    {
        Destroy(gameObject);
    }

    /// <summary>
    /// 弾のダメージを設定（外部から変更可能）
    /// </summary>
    /// <param name="newDamage">新しいダメージ値</param>
    public void SetDamage(int newDamage)
    {
        damage = newDamage;
    }

    /// <summary>
    /// 弾の速度を設定（外部から変更可能）
    /// </summary>
    /// <param name="newSpeed">新しい速度</param>
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
        if (rb != null)
        {
            rb.linearVelocity = transform.forward * speed;
        }
    }
}

/*
使い方：
1. 弾用のGameObjectを作成（例：SphereやCapsule）
2. このスクリプトをアタッチ
3. Rigidbodyコンポーネントを追加（自動で追加されます）
4. Colliderを追加し、Is Triggerにチェックを入れる
5. Tagを「Bullet」に設定（推奨、衝突判定の最適化のため）
6. プレハブ化して、PlayerControllerのBulletPrefabに設定

推奨設定：
- Rigidbody: Use Gravity = false, Is Kinematic = false
- Collider: Is Trigger = true
- Tag: "Bullet"（任意）

注意：
- 敵のTagは「Enemy」に設定してください
- プレイヤーのTagは「Player」に設定してください
- これにより、適切な衝突判定が行われます
*/

