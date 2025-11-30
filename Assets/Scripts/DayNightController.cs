using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using System.IO;
#endif

public class DayNightController : MonoBehaviour
{
    [Header("Skybox Materials")]
    [SerializeField] private Material daySkybox;
    [SerializeField] private Material nightSkybox;

    [Header("Lighting")]
    [SerializeField] private Light sunLight;
    [SerializeField] private Color dayLightColor = new Color(1f, 0.95f, 0.8f);
    [SerializeField] private Color nightLightColor = new Color(0.1f, 0.1f, 0.3f);
    [SerializeField] private float dayIntensity = 1.0f;
    [SerializeField] private float nightIntensity = 0.2f;

    [Header("Debug")]
    [SerializeField] private bool showDebugUI = true;

    private void Start()
    {
        InitializeSun();
        InitializeMaterials();
    }

    private void InitializeSun()
    {
        if (sunLight == null)
        {
            sunLight = RenderSettings.sun;
            if (sunLight == null)
            {
                Light[] lights = FindObjectsOfType<Light>();
                foreach (Light l in lights)
                {
                    if (l.type == LightType.Directional)
                    {
                        sunLight = l;
                        break;
                    }
                }
            }
        }
    }

    private void InitializeMaterials()
    {
        // マテリアルが未設定ならメモリ上で生成して割り当てる
        if (daySkybox == null)
        {
            daySkybox = CreateDayMaterial();
        }
        if (nightSkybox == null)
        {
            nightSkybox = CreateNightMaterial();
        }
    }

    private Material CreateDayMaterial()
    {
        Material mat = new Material(Shader.Find("Skybox/Procedural"));
        mat.name = "DaySkybox_Generated";
        mat.SetFloat("_SunSize", 0.04f);
        mat.SetFloat("_AtmosphereThickness", 1.0f);
        mat.SetColor("_SkyTint", new Color(0.5f, 0.5f, 0.5f));
        mat.SetColor("_GroundColor", new Color(0.369f, 0.349f, 0.341f));
        mat.SetFloat("_Exposure", 1.3f);
        return mat;
    }

    private Material CreateNightMaterial()
    {
        Material mat = new Material(Shader.Find("Skybox/Procedural"));
        mat.name = "NightSkybox_Generated";
        mat.SetFloat("_SunSize", 0.01f);
        mat.SetFloat("_AtmosphereThickness", 0.2f); // 大気を薄くして宇宙っぽく
        mat.SetColor("_SkyTint", new Color(0.04f, 0.02f, 0.1f));
        mat.SetColor("_GroundColor", Color.black);
        mat.SetFloat("_Exposure", 0.5f);
        return mat;
    }

    private void OnGUI()
    {
        if (!showDebugUI) return;

        GUILayout.BeginArea(new Rect(10, 10, 150, 100));
        if (GUILayout.Button("Switch to Day"))
        {
            SetDay();
        }
        if (GUILayout.Button("Switch to Night"))
        {
            SetNight();
        }
        GUILayout.EndArea();
    }

    [ContextMenu("Switch to Day")]
    public void SetDay()
    {
        if (daySkybox != null)
        {
            RenderSettings.skybox = daySkybox;
        }
        
        if (sunLight != null)
        {
            sunLight.color = dayLightColor;
            sunLight.intensity = dayIntensity;
            sunLight.transform.rotation = Quaternion.Euler(50, -30, 0); // 昼間の角度
        }

        RenderSettings.ambientIntensity = 1.0f;
        DynamicGI.UpdateEnvironment();
    }

    [ContextMenu("Switch to Night")]
    public void SetNight()
    {
        if (nightSkybox != null)
        {
            RenderSettings.skybox = nightSkybox;
        }

        if (sunLight != null)
        {
            sunLight.color = nightLightColor;
            sunLight.intensity = nightIntensity;
            // 夜はライトを暗くするか、月として角度を変える
            sunLight.transform.rotation = Quaternion.Euler(-50, -30, 0); 
        }

        RenderSettings.ambientIntensity = 0.2f;
        DynamicGI.UpdateEnvironment();
    }

#if UNITY_EDITOR
    [ContextMenu("Generate & Save Assets")]
    public void GenerateAndSaveAssets()
    {
        string folderPath = "Assets/Materials/DayNight";
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        // Day Material
        if (daySkybox == null || !AssetDatabase.Contains(daySkybox))
        {
            Material newMat = CreateDayMaterial();
            string path = Path.Combine(folderPath, "DaySkybox.mat");
            path = AssetDatabase.GenerateUniqueAssetPath(path);
            AssetDatabase.CreateAsset(newMat, path);
            daySkybox = newMat;
            Debug.Log($"Created Day Skybox at {path}");
        }

        // Night Material
        if (nightSkybox == null || !AssetDatabase.Contains(nightSkybox))
        {
            Material newMat = CreateNightMaterial();
            string path = Path.Combine(folderPath, "NightSkybox.mat");
            path = AssetDatabase.GenerateUniqueAssetPath(path);
            AssetDatabase.CreateAsset(newMat, path);
            nightSkybox = newMat;
            Debug.Log($"Created Night Skybox at {path}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        // コンポーネントのフィールドを更新したことをUnityに通知
        EditorUtility.SetDirty(this);
    }
#endif
}
