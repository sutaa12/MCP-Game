using UnityEngine;

/// <summary>
/// 敵のパラメータを管理するScriptableObject
/// 新しい敵タイプを作成する際は、このアセットを複製して調整する
/// </summary>
[CreateAssetMenu(fileName = "New Enemy Data", menuName = "Game/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("基本パラメータ")]
    [Tooltip("敵の最大HP")]
    public int maxHP = 3;

    [Tooltip("敵の移動速度")]
    public float moveSpeed = 3f;

    [Tooltip("プレイヤーに近づいたときの自爆ダメージ")]
    public int damage = 10;

    [Header("スコア設定")]
    [Tooltip("この敵を倒したときに獲得できるスコア")]
    public int scoreValue = 10;

    [Header("見た目設定（拡張用）")]
    [Tooltip("敵の色（拡張用）")]
    public Color enemyColor = Color.red;

    [Tooltip("敵のサイズ（拡張用）")]
    public Vector3 enemyScale = Vector3.one;
}

/*
使い方：
1. Unityエディタで右クリック → Create → Game → Enemy Data
2. 作成されたアセットを選択し、Inspectorでパラメータを調整
3. EnemyコンポーネントのEnemyDataフィールドに、このアセットを設定

新しい敵タイプの作成：
1. 既存のEnemyDataアセットを複製（Duplicate）
2. 名前を変更（例：「FastEnemyData」「BossEnemyData」）
3. パラメータを調整
4. 敵のプレハブに異なるEnemyDataを設定することで、異なる敵タイプを作成可能

メリット：
- コードを変更せずに敵のパラメータを調整可能
- デザイナーがInspector上で簡単に調整できる
- 新しい敵タイプをデータの複製だけで作成可能
- バランス調整が容易
*/

