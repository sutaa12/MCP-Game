using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace TetrisGame
{
    /// <summary>
    /// 7-Bag ランダマイザの実装クラス
    /// 7種類のテトリミノを1セットとしてシャッフルし、キューに供給する
    /// </summary>
    public class TetrisRandomizer
    {
        private Queue<TetrominoType> _sequence = new Queue<TetrominoType>();
        private List<TetrominoType> _bag = new List<TetrominoType>();

        public TetrisRandomizer()
        {
            FillBag();
        }

        /// <summary>
        /// 次のテトリミノを取得し、キューから削除する
        /// </summary>
        public TetrominoType GetNext()
        {
            if (_sequence.Count == 0)
            {
                FillBag();
            }
            
            // 予備のバッグを補充
            if (_sequence.Count <= 7)
            {
                FillBag();
            }

            return _sequence.Dequeue();
        }

        /// <summary>
        /// 次のテトリミノを覗き見る（削除しない）
        /// UI表示用
        /// </summary>
        public TetrominoType[] PeekNext(int count)
        {
            // 足りなければ補充
            while (_sequence.Count < count)
            {
                FillBag();
            }
            return _sequence.Take(count).ToArray();
        }

        private void FillBag()
        {
            _bag.Clear();
            _bag.Add(TetrominoType.I);
            _bag.Add(TetrominoType.O);
            _bag.Add(TetrominoType.T);
            _bag.Add(TetrominoType.S);
            _bag.Add(TetrominoType.Z);
            _bag.Add(TetrominoType.J);
            _bag.Add(TetrominoType.L);

            // Shuffle
            int n = _bag.Count;
            while (n > 1)
            {
                n--;
                int k = Random.Range(0, n + 1);
                TetrominoType value = _bag[k];
                _bag[k] = _bag[n];
                _bag[n] = value;
            }

            foreach (var type in _bag)
            {
                _sequence.Enqueue(type);
            }
        }
    }
}
