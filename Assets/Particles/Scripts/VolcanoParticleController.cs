using UnityEngine;

/// <summary>
/// 火山のパーティクルエフェクトを制御するスクリプト
/// 煙、灰、溶岩粒子の強度や色を動的に調整できます
/// </summary>
public class VolcanoParticleController : MonoBehaviour
{
    [Header("パーティクルシステム参照")]
    [Tooltip("メインの煙と灰のパーティクルシステム")]
    public ParticleSystem mainParticleSystem;
    
    [Tooltip("溶岩/炎のパーティクルシステム（オプション）")]
    public ParticleSystem lavaParticleSystem;
    
    [Header("エフェクト強度")]
    [Range(0f, 1f)]
    [Tooltip("エフェクトの全体的な強度（0=停止、1=最大）")]
    public float intensity = 1f;
    
    [Header("動的調整")]
    [Tooltip("強度を時間とともに変化させるか")]
    public bool animateIntensity = false;
    
    [Tooltip("強度の変化速度")]
    public float intensitySpeed = 0.5f;
    
    [Tooltip("強度の最小値")]
    [Range(0f, 1f)]
    public float minIntensity = 0.3f;
    
    [Tooltip("強度の最大値")]
    [Range(0f, 1f)]
    public float maxIntensity = 1f;
    
    private ParticleSystem.MainModule mainModule;
    private ParticleSystem.EmissionModule emissionModule;
    private ParticleSystem.MainModule lavaMainModule;
    private ParticleSystem.EmissionModule lavaEmissionModule;
    
    private float baseEmissionRate;
    private float baseLavaEmissionRate;
    private float baseStartSize;
    private float baseLavaStartSize;
    
    void Start()
    {
        InitializeParticleSystems();
    }
    
    void InitializeParticleSystems()
    {
        if (mainParticleSystem != null)
        {
            mainModule = mainParticleSystem.main;
            emissionModule = mainParticleSystem.emission;
            
            // ベース値を保存
            if (emissionModule.rateOverTime.constant > 0)
            {
                baseEmissionRate = emissionModule.rateOverTime.constant;
            }
            else if (emissionModule.rateOverTime.constantMin > 0)
            {
                baseEmissionRate = emissionModule.rateOverTime.constantMin;
            }
            
            baseStartSize = mainModule.startSize.constant;
        }
        
        if (lavaParticleSystem != null)
        {
            lavaMainModule = lavaParticleSystem.main;
            lavaEmissionModule = lavaParticleSystem.emission;
            
            // ベース値を保存
            if (lavaEmissionModule.rateOverTime.constant > 0)
            {
                baseLavaEmissionRate = lavaEmissionModule.rateOverTime.constant;
            }
            else if (lavaEmissionModule.rateOverTime.constantMin > 0)
            {
                baseLavaEmissionRate = lavaEmissionModule.rateOverTime.constantMin;
            }
            
            baseLavaStartSize = lavaMainModule.startSize.constant;
        }
        
        UpdateParticleSystems();
    }
    
    void Update()
    {
        if (animateIntensity)
        {
            // サイン波を使って強度を変化させる
            intensity = Mathf.Lerp(minIntensity, maxIntensity, 
                (Mathf.Sin(Time.time * intensitySpeed) + 1f) * 0.5f);
        }
        
        UpdateParticleSystems();
    }
    
    void UpdateParticleSystems()
    {
        if (mainParticleSystem != null)
        {
            // エミッション率を調整
            var emission = mainParticleSystem.emission;
            if (baseEmissionRate > 0)
            {
                emission.rateOverTime = baseEmissionRate * intensity;
            }
            
            // パーティクルサイズを調整（強度が高いほど大きい）
            var main = mainParticleSystem.main;
            main.startSize = baseStartSize * (0.5f + intensity * 0.5f);
        }
        
        if (lavaParticleSystem != null)
        {
            // 溶岩パーティクルのエミッション率を調整
            var emission = lavaParticleSystem.emission;
            if (baseLavaEmissionRate > 0)
            {
                emission.rateOverTime = baseLavaEmissionRate * intensity;
            }
            
            // パーティクルサイズを調整
            var main = lavaParticleSystem.main;
            main.startSize = baseLavaStartSize * (0.5f + intensity * 0.5f);
        }
    }
    
    /// <summary>
    /// エフェクトの強度を設定
    /// </summary>
    public void SetIntensity(float newIntensity)
    {
        intensity = Mathf.Clamp01(newIntensity);
        UpdateParticleSystems();
    }
    
    /// <summary>
    /// エフェクトを開始
    /// </summary>
    public void StartEffect()
    {
        if (mainParticleSystem != null && !mainParticleSystem.isPlaying)
        {
            mainParticleSystem.Play();
        }
        if (lavaParticleSystem != null && !lavaParticleSystem.isPlaying)
        {
            lavaParticleSystem.Play();
        }
    }
    
    /// <summary>
    /// エフェクトを停止
    /// </summary>
    public void StopEffect()
    {
        if (mainParticleSystem != null && mainParticleSystem.isPlaying)
        {
            mainParticleSystem.Stop();
        }
        if (lavaParticleSystem != null && lavaParticleSystem.isPlaying)
        {
            lavaParticleSystem.Stop();
        }
    }
}
