using UnityEngine;

namespace Game
{
    /// <summary>
    /// 敵のパラメータを管理するScriptableObject。
    /// 新しい敵タイプを作成する際は、このアセットを複製して設定を変更してください。
    /// </summary>
    [CreateAssetMenu(fileName = "NewEnemyData", menuName = "Game/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("基本ステータス")]
        [Tooltip("敵の最大HP")]
        public int MaxHealth = 3;

        [Tooltip("敵の移動速度")]
        public float MoveSpeed = 3.0f;

        [Tooltip("プレイヤーに与えるダメージ量")]
        public int Damage = 10;

        [Tooltip("倒した時に加算されるスコア")]
        public int ScoreValue = 100;

        [Header("挙動設定")]
        [Tooltip("プレイヤーへの自爆攻撃を行う距離")]
        public float SelfDestructDistance = 1.0f;
    }
}
