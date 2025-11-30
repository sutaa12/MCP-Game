using UnityEngine;
using UnityEditor;

/// <summary>
/// DayNightCycleControllerのカスタムエディタ
/// デバッグ機能を強化したエディタウィンドウを提供
/// </summary>
[CustomEditor(typeof(DayNightCycleController))]
public class DayNightCycleControllerEditor : Editor
{
    private DayNightCycleController controller;
    
    void OnEnable()
    {
        controller = (DayNightCycleController)target;
    }
    
    public override void OnInspectorGUI()
    {
        // デフォルトのインスペクターを描画
        DrawDefaultInspector();
        
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("デバッグコントロール", EditorStyles.boldLabel);
        
        // 現在の状態を表示
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("現在の状態:", GUILayout.Width(100));
        string currentState = controller.IsDayTime() ? "昼" : "夜";
        string transitionState = controller.IsTransitioning() ? " (切り替え中)" : "";
        EditorGUILayout.LabelField(currentState + transitionState, EditorStyles.boldLabel);
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.Space(5);
        
        // ボタンで切り替え
        EditorGUILayout.BeginHorizontal();
        
        GUI.enabled = !controller.IsTransitioning();
        
        if (GUILayout.Button("昼に切り替え", GUILayout.Height(30)))
        {
            controller.SwitchToTimeOfDay(true);
        }
        
        if (GUILayout.Button("夜に切り替え", GUILayout.Height(30)))
        {
            controller.SwitchToTimeOfDay(false);
        }
        
        if (GUILayout.Button("切り替え", GUILayout.Height(30)))
        {
            controller.ToggleDayNight();
        }
        
        GUI.enabled = true;
        
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.Space(5);
        
        // 設定のプレビュー
        EditorGUILayout.LabelField("設定プレビュー", EditorStyles.boldLabel);
        
        DayNightCycleController.SkySettings previewSettings = 
            controller.IsDayTime() ? controller.daySettings : controller.nightSettings;
        
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("ライトカラー:", previewSettings.lightColor.ToString());
        EditorGUILayout.LabelField("ライト強度:", previewSettings.lightIntensity.ToString("F2"));
        EditorGUILayout.LabelField("アンビエント強度:", previewSettings.ambientIntensity.ToString("F2"));
        EditorGUILayout.EndVertical();
        
        // シーンを更新
        if (GUI.changed)
        {
            EditorUtility.SetDirty(controller);
        }
    }
}
