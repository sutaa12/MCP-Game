using System;

namespace Tetris.Core
{
    /// <summary>
    /// ゲームの状態を表す列挙型
    /// </summary>
    public enum GameState
    {
        Title,      // タイトル画面
        Playing,    // プレイ中
        Paused,     // ポーズ中
        GameOver    // ゲームオーバー
    }
}
