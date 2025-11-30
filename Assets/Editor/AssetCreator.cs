using UnityEngine;
using UnityEditor;
using Game;

public class AssetCreator
{
    [MenuItem("Tools/Create Default Assets")]
    public static void CreateAssets()
    {
        // Create EnemyData
        EnemyData data = ScriptableObject.CreateInstance<EnemyData>();
        data.MaxHealth = 3;
        data.MoveSpeed = 3.0f;
        data.Damage = 10;
        data.ScoreValue = 100;
        data.SelfDestructDistance = 1.0f;

        AssetDatabase.CreateAsset(data, "Assets/Resources/DefaultEnemyData.asset");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log("Default Assets Created");
    }
}
