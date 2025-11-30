using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// プレイヤーキャラクターの操作と射撃を管理するコンポーネント
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float verticalRotationLimit = 80f; // 縦回転の制限角度

    [Header("射撃設定")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint; // 弾の発射位置（カメラの位置を推奨）
    [SerializeField] private float fireRate = 0.2f; // 連射間隔（秒）
    [SerializeField] private Camera playerCamera;

    [Header("HP設定")]
    [SerializeField] private int maxHP = 100;
    [SerializeField] private int currentHP;

    [Header("イベント")]
    /// <summary>
    /// プレイヤーが死亡したときに発火するイベント
    /// </summary>
    public UnityEvent PlayerDied;

    // 内部変数
    private CharacterController characterController;
    private float verticalRotation = 0f;
    private float nextFireTime = 0f;
    private bool isDead = false;

    /// <summary>
    /// 現在のHPを取得
    /// </summary>
    public int CurrentHP => currentHP;

    /// <summary>
    /// 最大HPを取得
    /// </summary>
    public int MaxHP => maxHP;

    /// <summary>
    /// プレイヤーが死亡しているかどうか
    /// </summary>
    public bool IsDead => isDead;

    private void Start()
    {
        // CharacterControllerの取得
        characterController = GetComponent<CharacterController>();

        // カメラが設定されていない場合は、メインカメラを取得
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        // 発射位置が設定されていない場合は、カメラの位置を使用
        if (firePoint == null && playerCamera != null)
        {
            firePoint = playerCamera.transform;
        }

        // HPの初期化
        currentHP = maxHP;

        // カーソルをロックしてマウス操作を有効化
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        // 死亡時は処理を停止
        if (isDead)
        {
            return;
        }

        // 移動処理
        HandleMovement();

        // 視点操作
        HandleMouseLook();

        // 射撃処理
        HandleShooting();
    }

    /// <summary>
    /// W/A/S/Dキーによる移動処理
    /// </summary>
    private void HandleMovement()
    {
        // 入力の取得
        float horizontal = Input.GetAxis("Horizontal"); // A/Dキー
        float vertical = Input.GetAxis("Vertical");     // W/Sキー

        // 移動方向の計算（カメラの向きを考慮）
        Vector3 moveDirection = transform.right * horizontal + transform.forward * vertical;
        moveDirection.Normalize();

        // 移動の実行
        characterController.Move(moveDirection * moveSpeed * Time.deltaTime);
    }

    /// <summary>
    /// マウスによる視点操作
    /// </summary>
    private void HandleMouseLook()
    {
        // マウス入力の取得
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // 横回転（Y軸回転）
        transform.Rotate(0f, mouseX, 0f);

        // 縦回転（X軸回転）- 制限付き
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -verticalRotationLimit, verticalRotationLimit);
        
        if (playerCamera != null)
        {
            playerCamera.transform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        }
    }

    /// <summary>
    /// 左クリックによる射撃処理
    /// </summary>
    private void HandleShooting()
    {
        // 左クリックが押されているか、かつ連射間隔を満たしているか
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            // 弾を発射
            FireBullet();
            
            // 次の発射可能時刻を更新
            nextFireTime = Time.time + fireRate;
        }
    }

    /// <summary>
    /// 弾を発射する
    /// </summary>
    private void FireBullet()
    {
        // プレハブが設定されていない場合は処理を中断
        if (bulletPrefab == null || firePoint == null)
        {
            Debug.LogWarning("BulletPrefabまたはFirePointが設定されていません。");
            return;
        }

        // 弾を生成
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        
        // 弾の方向はカメラの正面方向を使用
        if (playerCamera != null)
        {
            bullet.transform.forward = playerCamera.transform.forward;
        }
    }

    /// <summary>
    /// ダメージを受ける
    /// </summary>
    /// <param name="damage">受けるダメージ量</param>
    public void TakeDamage(int damage)
    {
        // 既に死亡している場合は処理しない
        if (isDead)
        {
            return;
        }

        // HPを減らす
        currentHP -= damage;
        currentHP = Mathf.Max(0, currentHP); // HPが0未満にならないように

        // HPが0以下になったら死亡処理
        if (currentHP <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// プレイヤーの死亡処理
    /// </summary>
    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        
        // 死亡イベントを発火
        PlayerDied?.Invoke();

        // カーソルを表示
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("プレイヤーが死亡しました。");
    }

    /// <summary>
    /// HPを回復する（拡張用）
    /// </summary>
    /// <param name="amount">回復量</param>
    public void Heal(int amount)
    {
        if (isDead)
        {
            return;
        }

        currentHP += amount;
        currentHP = Mathf.Min(maxHP, currentHP); // 最大HPを超えないように
    }
}

/*
使い方：
1. プレイヤー用のGameObjectを作成し、このスクリプトをアタッチ
2. CharacterControllerコンポーネントを追加（自動で追加されます）
3. カメラを子オブジェクトとして配置し、PlayerCameraフィールドに設定
4. BulletPrefabに弾のプレハブを設定
5. FirePointにカメラのTransformを設定（または自動で使用されます）
6. Inspectorで移動速度、マウス感度、HP、射撃間隔などを調整

必要な設定：
- CharacterController: 移動に使用
- Camera: 視点操作と射撃方向の基準
- BulletPrefab: 発射する弾のプレハブ

操作：
- W/A/S/D: 移動
- マウス: 視点操作
- 左クリック: 射撃
*/

