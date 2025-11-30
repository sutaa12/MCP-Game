using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 昼と夜の空を切り替える機能を提供するスクリプト
/// デバッグ機能付きでエディタからも切り替え可能
/// </summary>
public class DayNightCycleController : MonoBehaviour
{
    [System.Serializable]
    public class SkySettings
    {
        [Header("Skybox設定")]
        [Tooltip("Skyboxマテリアル（nullの場合は現在の設定を維持）")]
        public Material skyboxMaterial;
        
        [Header("Directional Light設定")]
        [Tooltip("Directional Lightの色")]
        public Color lightColor = Color.white;
        
        [Tooltip("Directional Lightの強度")]
        [Range(0f, 8f)]
        public float lightIntensity = 1f;
        
        [Tooltip("Directional Lightの回転（オイラー角）")]
        public Vector3 lightRotation = Vector3.zero;
        
        [Header("アンビエントライト設定")]
        [Tooltip("アンビエントスカイカラー")]
        public Color ambientSkyColor = new Color(0.212f, 0.227f, 0.259f, 1f);
        
        [Tooltip("アンビエント赤道カラー")]
        public Color ambientEquatorColor = new Color(0.114f, 0.125f, 0.133f, 1f);
        
        [Tooltip("アンビエントグラウンドカラー")]
        public Color ambientGroundColor = new Color(0.047f, 0.043f, 0.035f, 1f);
        
        [Tooltip("アンビエント強度")]
        [Range(0f, 2f)]
        public float ambientIntensity = 1f;
        
        [Header("フォグ設定（オプション）")]
        [Tooltip("フォグを有効にするか")]
        public bool enableFog = false;
        
        [Tooltip("フォグカラー")]
        public Color fogColor = Color.gray;
        
        [Tooltip("フォグ密度")]
        [Range(0f, 0.1f)]
        public float fogDensity = 0.01f;
    }
    
    [Header("設定")]
    [Tooltip("昼の設定")]
    public SkySettings daySettings = new SkySettings
    {
        lightColor = new Color(1f, 0.956f, 0.839f, 1f), // 暖かい太陽の色
        lightIntensity = 1.5f,
        lightRotation = new Vector3(50f, -30f, 0f),
        ambientSkyColor = new Color(0.5f, 0.6f, 0.7f, 1f),
        ambientEquatorColor = new Color(0.4f, 0.4f, 0.4f, 1f),
        ambientGroundColor = new Color(0.2f, 0.2f, 0.2f, 1f),
        ambientIntensity = 1f,
        enableFog = false
    };
    
    [Tooltip("夜の設定")]
    public SkySettings nightSettings = new SkySettings
    {
        lightColor = new Color(0.3f, 0.4f, 0.6f, 1f), // 冷たい月の色
        lightIntensity = 0.3f,
        lightRotation = new Vector3(-30f, -30f, 0f),
        ambientSkyColor = new Color(0.05f, 0.05f, 0.1f, 1f),
        ambientEquatorColor = new Color(0.03f, 0.03f, 0.05f, 1f),
        ambientGroundColor = new Color(0.01f, 0.01f, 0.02f, 1f),
        ambientIntensity = 0.3f,
        enableFog = false
    };
    
    [Header("参照")]
    [Tooltip("Directional Light（自動検出されるが手動で設定も可能）")]
    public Light directionalLight;
    
    [Header("デバッグ設定")]
    [Tooltip("現在の状態（昼/夜）")]
    public bool isDayTime = true;
    
    [Tooltip("切り替え時の補間時間（秒）")]
    [Range(0f, 5f)]
    public float transitionDuration = 1f;
    
    [Tooltip("デバッグ用：キーボードで切り替え可能にする")]
    public bool enableKeyboardToggle = true;
    
    [Tooltip("切り替えキー（デフォルト：Space）")]
    public KeyCode toggleKey = KeyCode.Space;
    
    // 内部変数
    private SkySettings currentSettings;
    private SkySettings targetSettings;
    private float transitionTimer = 0f;
    private bool isTransitioning = false;
    
    void Start()
    {
        // Directional Lightを自動検出
        if (directionalLight == null)
        {
            Light[] lights = FindObjectsOfType<Light>();
            foreach (Light light in lights)
            {
                if (light.type == LightType.Directional)
                {
                    directionalLight = light;
                    break;
                }
            }
        }
        
        // 初期設定を適用
        currentSettings = isDayTime ? daySettings : nightSettings;
        ApplySettings(currentSettings);
    }
    
    void Update()
    {
        // デバッグ用キーボード切り替え
        if (enableKeyboardToggle && Input.GetKeyDown(toggleKey))
        {
            ToggleDayNight();
        }
        
        // 補間処理
        if (isTransitioning)
        {
            transitionTimer += Time.deltaTime;
            float t = Mathf.Clamp01(transitionTimer / transitionDuration);
            
            // スムーズな補間（イージング）
            t = SmoothStep(t);
            
            // 設定を補間
            SkySettings lerpedSettings = LerpSettings(currentSettings, targetSettings, t);
            ApplySettings(lerpedSettings);
            
            // 補間完了
            if (t >= 1f)
            {
                currentSettings = targetSettings;
                isTransitioning = false;
            }
        }
    }
    
    /// <summary>
    /// 昼と夜を切り替える
    /// </summary>
    public void ToggleDayNight()
    {
        isDayTime = !isDayTime;
        SwitchToTimeOfDay(isDayTime);
    }
    
    /// <summary>
    /// 指定した時間帯に切り替える
    /// </summary>
    /// <param name="isDay">true=昼、false=夜</param>
    public void SwitchToTimeOfDay(bool isDay)
    {
        isDayTime = isDay;
        targetSettings = isDay ? daySettings : nightSettings;
        
        if (transitionDuration > 0f)
        {
            isTransitioning = true;
            transitionTimer = 0f;
        }
        else
        {
            currentSettings = targetSettings;
            ApplySettings(targetSettings);
        }
    }
    
    /// <summary>
    /// 設定を適用する
    /// </summary>
    private void ApplySettings(SkySettings settings)
    {
        // Skyboxマテリアルを設定
        if (settings.skyboxMaterial != null)
        {
            RenderSettings.skybox = settings.skyboxMaterial;
        }
        
        // Directional Lightを設定
        if (directionalLight != null)
        {
            directionalLight.color = settings.lightColor;
            directionalLight.intensity = settings.lightIntensity;
            directionalLight.transform.rotation = Quaternion.Euler(settings.lightRotation);
        }
        
        // アンビエントライトを設定
        RenderSettings.ambientSkyColor = settings.ambientSkyColor;
        RenderSettings.ambientEquatorColor = settings.ambientEquatorColor;
        RenderSettings.ambientGroundColor = settings.ambientGroundColor;
        RenderSettings.ambientIntensity = settings.ambientIntensity;
        
        // フォグを設定
        RenderSettings.fog = settings.enableFog;
        if (settings.enableFog)
        {
            RenderSettings.fogColor = settings.fogColor;
            RenderSettings.fogDensity = settings.fogDensity;
        }
    }
    
    /// <summary>
    /// 2つの設定を補間する
    /// </summary>
    private SkySettings LerpSettings(SkySettings from, SkySettings to, float t)
    {
        SkySettings result = new SkySettings();
        
        // Skyboxマテリアルは補間しない（切り替え時のみ変更）
        result.skyboxMaterial = t > 0.5f ? to.skyboxMaterial : from.skyboxMaterial;
        
        // 色と値を補間
        result.lightColor = Color.Lerp(from.lightColor, to.lightColor, t);
        result.lightIntensity = Mathf.Lerp(from.lightIntensity, to.lightIntensity, t);
        result.lightRotation = Vector3.Lerp(from.lightRotation, to.lightRotation, t);
        
        result.ambientSkyColor = Color.Lerp(from.ambientSkyColor, to.ambientSkyColor, t);
        result.ambientEquatorColor = Color.Lerp(from.ambientEquatorColor, to.ambientEquatorColor, t);
        result.ambientGroundColor = Color.Lerp(from.ambientGroundColor, to.ambientGroundColor, t);
        result.ambientIntensity = Mathf.Lerp(from.ambientIntensity, to.ambientIntensity, t);
        
        result.enableFog = t > 0.5f ? to.enableFog : from.enableFog;
        result.fogColor = Color.Lerp(from.fogColor, to.fogColor, t);
        result.fogDensity = Mathf.Lerp(from.fogDensity, to.fogDensity, t);
        
        return result;
    }
    
    /// <summary>
    /// スムーズな補間関数
    /// </summary>
    private float SmoothStep(float t)
    {
        return t * t * (3f - 2f * t);
    }
    
    /// <summary>
    /// 現在の時間帯を取得
    /// </summary>
    public bool IsDayTime()
    {
        return isDayTime;
    }
    
    /// <summary>
    /// 補間中かどうかを取得
    /// </summary>
    public bool IsTransitioning()
    {
        return isTransitioning;
    }
    
    // デバッグ用：エディタから呼び出し可能
    [ContextMenu("昼に切り替え")]
    private void SwitchToDay()
    {
        SwitchToTimeOfDay(true);
    }
    
    [ContextMenu("夜に切り替え")]
    private void SwitchToNight()
    {
        SwitchToTimeOfDay(false);
    }
    
    [ContextMenu("切り替え")]
    private void Toggle()
    {
        ToggleDayNight();
    }
}
