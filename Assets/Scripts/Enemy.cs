using UnityEngine;

/// <summary>
/// 敵キャラクターのAI、移動、攻撃、死亡処理を管理するコンポーネント
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Enemy : MonoBehaviour
{
    [Header("敵の設定")]
    [SerializeField] private EnemyData enemyData; // ScriptableObjectからデータを取得
    [SerializeField] private int maxHP = 3; // デフォルト値（EnemyDataが設定されていない場合）
    [SerializeField] private float moveSpeed = 3f; // デフォルト値
    [SerializeField] private int damage = 10; // 自爆時のダメージ
    [SerializeField] private float explosionRange = 1f; // 自爆する距離

    [Header("参照")]
    [SerializeField] private Transform target; // プレイヤーのTransform

    private int currentHP;
    private Rigidbody rb;
    private bool isDead = false;

    /// <summary>
    /// 現在のHPを取得
    /// </summary>
    public int CurrentHP => currentHP;

    /// <summary>
    /// 敵が死亡しているかどうか
    /// </summary>
    public bool IsDead => isDead;

    private void Start()
    {
        // EnemyDataが設定されている場合は、そこから値を取得
        if (enemyData != null)
        {
            maxHP = enemyData.maxHP;
            moveSpeed = enemyData.moveSpeed;
            damage = enemyData.damage;
        }

        // HPの初期化
        currentHP = maxHP;

        // Rigidbodyの取得
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = true;
        }

        // ターゲットが設定されていない場合は、プレイヤーを探す
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }
    }

    private void Update()
    {
        // 死亡時は処理を停止
        if (isDead || target == null)
        {
            return;
        }

        // プレイヤーへの移動
        MoveTowardsPlayer();

        // 自爆判定
        CheckExplosionRange();
    }

    /// <summary>
    /// プレイヤーの方向に向かって移動する
    /// </summary>
    private void MoveTowardsPlayer()
    {
        // プレイヤーへの方向を計算
        Vector3 direction = (target.position - transform.position).normalized;
        direction.y = 0f; // Y軸方向の移動は無視（水平移動のみ）

        // 移動
        transform.position += direction * moveSpeed * Time.deltaTime;

        // プレイヤーの方向を向く
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    /// <summary>
    /// プレイヤーとの距離をチェックして、近すぎたら自爆する
    /// </summary>
    private void CheckExplosionRange()
    {
        if (target == null)
        {
            return;
        }

        // プレイヤーとの距離を計算（Y軸は無視）
        Vector3 toPlayer = target.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        // 距離が一定以下になったら自爆
        if (distance < explosionRange)
        {
            Explode();
        }
    }

    /// <summary>
    /// ダメージを受ける
    /// </summary>
    /// <param name="damageAmount">受けるダメージ量</param>
    public void TakeDamage(int damageAmount)
    {
        // 既に死亡している場合は処理しない
        if (isDead)
        {
            return;
        }

        // HPを減らす
        currentHP -= damageAmount;
        currentHP = Mathf.Max(0, currentHP);

        // HPが0以下になったら死亡処理
        if (currentHP <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// 敵の死亡処理
    /// </summary>
    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        // スコアを加算
        if (GameManager.Instance != null)
        {
            int scoreValue = enemyData != null ? enemyData.scoreValue : 10;
            GameManager.Instance.AddScore(scoreValue);
        }

        // 敵を破壊
        Destroy(gameObject);
    }

    /// <summary>
    /// 自爆処理（プレイヤーに近づきすぎた場合）
    /// </summary>
    private void Explode()
    {
        if (isDead)
        {
            return;
        }

        // プレイヤーにダメージを与える
        if (target != null)
        {
            PlayerController player = target.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
        }

        // 自爆して死亡
        Die();
    }

    /// <summary>
    /// ターゲット（プレイヤー）を設定する（外部から呼び出し可能）
    /// </summary>
    /// <param name="newTarget">新しいターゲットのTransform</param>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}

/*
使い方：
1. 敵用のGameObjectを作成（例：CapsuleやCube）
2. このスクリプトをアタッチ
3. Rigidbodyコンポーネントを追加（自動で追加されます）
4. Colliderを追加（衝突判定用）
5. Tagを「Enemy」に設定
6. プレハブ化して、GameManagerのEnemyPrefabに設定
7. EnemyData（ScriptableObject）を設定すると、パラメータをデータから読み込みます

推奨設定：
- Rigidbody: Use Gravity = true（地面に落ちるように）
- Collider: Is Trigger = false（物理衝突を有効にする）
- Tag: "Enemy"

注意：
- プレイヤーのTagは「Player」に設定してください
- GameManagerから生成される際に、SetTarget()でプレイヤーのTransformが設定されます
- EnemyDataを設定すると、Inspectorの値よりも優先されます
*/

