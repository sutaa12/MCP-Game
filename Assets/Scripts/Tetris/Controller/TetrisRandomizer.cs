using System;
using System.Collections.Generic;
using UnityEngine;
using Tetris.Core;

namespace Tetris.Controller
{
    /// <summary>
    /// 7-Bagランダマイザ
    /// 7種類のテトリミノを一度ずつ含むバッグを生成し、シャッフルして順次提供する
    /// バッグが空になったら次のバッグを生成する
    /// </summary>
    public class TetrisRandomizer
    {
        /// <summary>
        /// 現在のバッグ（7種類すべてを含む）
        /// </summary>
        private List<TetrominoType> currentBag;

        /// <summary>
        /// 次のピースを保持するキュー（最低3つは保持）
        /// </summary>
        private Queue<TetrominoType> nextQueue;

        /// <summary>
        /// ランダムシード（再現性のため）
        /// </summary>
        private System.Random random;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="seed">ランダムシード（-1の場合は時間ベース）</param>
        public TetrisRandomizer(int seed = -1)
        {
            if (seed == -1)
            {
                random = new System.Random();
            }
            else
            {
                random = new System.Random(seed);
            }

            currentBag = new List<TetrominoType>();
            nextQueue = new Queue<TetrominoType>();

            // 最初のバッグを生成
            GenerateNewBag();

            // キューに3つ以上入るまで補充
            while (nextQueue.Count < 3)
            {
                EnsureBagNotEmpty();
                nextQueue.Enqueue(GetNextFromBag());
            }
        }

        /// <summary>
        /// 新しい7-Bagを生成する
        /// 7種類すべてを含むリストを作成し、シャッフルする
        /// </summary>
        private void GenerateNewBag()
        {
            currentBag.Clear();

            // 7種類すべてを追加
            currentBag.Add(TetrominoType.I);
            currentBag.Add(TetrominoType.O);
            currentBag.Add(TetrominoType.T);
            currentBag.Add(TetrominoType.S);
            currentBag.Add(TetrominoType.Z);
            currentBag.Add(TetrominoType.J);
            currentBag.Add(TetrominoType.L);

            // フィッシャー-イェーツのシャッフルアルゴリズム
            for (int i = currentBag.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                TetrominoType temp = currentBag[i];
                currentBag[i] = currentBag[j];
                currentBag[j] = temp;
            }
        }

        /// <summary>
        /// バッグが空でないことを保証する（空なら新しいバッグを生成）
        /// </summary>
        private void EnsureBagNotEmpty()
        {
            if (currentBag.Count == 0)
            {
                GenerateNewBag();
            }
        }

        /// <summary>
        /// バッグから次のピースを取得する
        /// </summary>
        /// <returns>次のテトリミノの種類</returns>
        private TetrominoType GetNextFromBag()
        {
            EnsureBagNotEmpty();
            TetrominoType result = currentBag[0];
            currentBag.RemoveAt(0);
            return result;
        }

        /// <summary>
        /// 次のピースを取得する（キューから取り出す）
        /// </summary>
        /// <returns>次のテトリミノの種類</returns>
        public TetrominoType GetNext()
        {
            // キューから取り出す
            TetrominoType result = nextQueue.Dequeue();

            // キューが3つ以上になるように補充
            while (nextQueue.Count < 3)
            {
                EnsureBagNotEmpty();
                nextQueue.Enqueue(GetNextFromBag());
            }

            return result;
        }

        /// <summary>
        /// 次のピースを取得せずに確認する（UI表示用）
        /// </summary>
        /// <param name="index">何個先のピースか（0=次のピース、1=その次、2=その次々）</param>
        /// <returns>指定された位置のテトリミノの種類</returns>
        public TetrominoType PeekNext(int index)
        {
            // キューが足りない場合は補充
            while (nextQueue.Count <= index)
            {
                EnsureBagNotEmpty();
                nextQueue.Enqueue(GetNextFromBag());
            }

            // キューから順番に取得（取り出さない）
            TetrominoType[] array = nextQueue.ToArray();
            return array[index];
        }

        /// <summary>
        /// 次のピースのリストを取得（UI表示用）
        /// </summary>
        /// <param name="count">取得する数</param>
        /// <returns>次のピースのリスト</returns>
        public List<TetrominoType> GetNextList(int count)
        {
            List<TetrominoType> result = new List<TetrominoType>();
            for (int i = 0; i < count; i++)
            {
                result.Add(PeekNext(i));
            }
            return result;
        }
    }
}
