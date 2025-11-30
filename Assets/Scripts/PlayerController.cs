using UnityEngine;
using System;

namespace Game
{
    /// <summary>
    /// プレイヤーの移動、視点操作、射撃、HP管理を行うクラス。
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("移動設定")]
        [Tooltip("移動速度")]
        [SerializeField] private float _moveSpeed = 5.0f;
        [Tooltip("視点回転速度（マウス感度）")]
        [SerializeField] private float _mouseSensitivity = 2.0f;
        [Tooltip("上方向の視点制限角度")]
        [SerializeField] private float _lookUpLimit = 60f;
        [Tooltip("下方向の視点制限角度")]
        [SerializeField] private float _lookDownLimit = -60f;

        [Header("ステータス")]
        [Tooltip("最大HP")]
        [SerializeField] private int _maxHealth = 100;

        [Header("射撃設定")]
        [Tooltip("弾丸のプレハブ")]
        [SerializeField] private GameObject _bulletPrefab;
        [Tooltip("弾丸の発射位置（カメラ位置など）")]
        [SerializeField] private Transform _firePoint;

        // 実行時のHP
        private int _currentHealth;
        // カメラの垂直回転角度
        private float _xRotation = 0f;
        // コンポーネント参照
        private CharacterController _characterController;
        private Camera _playerCamera;

        /// <summary>
        /// プレイヤー死亡時に発火するイベント
        /// </summary>
        public event Action OnPlayerDied;

        /// <summary>
        /// 現在のHPを取得するプロパティ
        /// </summary>
        public int CurrentHealth => _currentHealth;

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
            // 子オブジェクトのカメラを取得（なければMainCameraを使う）
            _playerCamera = GetComponentInChildren<Camera>();
            if (_playerCamera == null)
            {
                _playerCamera = Camera.main;
            }
            
            // 発射位置が未設定ならカメラの位置をデフォルトにする
            if (_firePoint == null && _playerCamera != null)
            {
                _firePoint = _playerCamera.transform;
            }

            _currentHealth = _maxHealth;
        }

        private void Start()
        {
            // カーソルをロックして非表示にする
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            // 死亡していたら操作を受け付けない（簡易的な制御）
            if (_currentHealth <= 0) return;

            HandleMovement();
            HandleLook();
            HandleShooting();
        }

        /// <summary>
        /// 移動処理（W/A/S/D）
        /// </summary>
        private void HandleMovement()
        {
            // Input Manager (Legacy) を使用
            float moveX = Input.GetAxis("Horizontal");
            float moveZ = Input.GetAxis("Vertical");

            // カメラの向き基準ではなく、プレイヤーの体基準で移動方向を決定
            Vector3 move = transform.right * moveX + transform.forward * moveZ;

            // CharacterControllerで移動（重力は簡易的に無視、必要なら追加）
            _characterController.Move(move * _moveSpeed * Time.deltaTime);
        }

        /// <summary>
        /// 視点操作（マウス）
        /// </summary>
        private void HandleLook()
        {
            float mouseX = Input.GetAxis("Mouse X") * _mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * _mouseSensitivity;

            // 左右回転はプレイヤー本体を回転させる
            transform.Rotate(Vector3.up * mouseX);

            // 上下回転はカメラのみ回転させる（制限付き）
            _xRotation -= mouseY;
            _xRotation = Mathf.Clamp(_xRotation, _lookDownLimit, _lookUpLimit);

            if (_playerCamera != null)
            {
                _playerCamera.transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
            }
        }

        /// <summary>
        /// 射撃処理（左クリック）
        /// </summary>
        private void HandleShooting()
        {
            if (Input.GetButtonDown("Fire1"))
            {
                if (_bulletPrefab != null && _firePoint != null)
                {
                    Instantiate(_bulletPrefab, _firePoint.position, _firePoint.rotation);
                }
            }
        }

        /// <summary>
        /// ダメージを受ける処理
        /// </summary>
        /// <param name="damage">受けるダメージ量</param>
        public void TakeDamage(int damage)
        {
            if (_currentHealth <= 0) return;

            _currentHealth -= damage;
            Debug.Log($"Player Took Damage: {damage}. Current HP: {_currentHealth}");

            if (_currentHealth <= 0)
            {
                Die();
            }
        }

        /// <summary>
        /// 死亡処理
        /// </summary>
        private void Die()
        {
            _currentHealth = 0;
            Debug.Log("Player Died!");
            
            // イベント発火
            OnPlayerDied?.Invoke();

            // カーソルロック解除
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
