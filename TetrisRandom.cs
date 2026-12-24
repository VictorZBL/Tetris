using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tetris
{
    public class TetrisRandom : IPieceGenerator
    {
        private readonly Random _random = new();
        private readonly int[] _drought = new int[7];
        private TetrominoType[] _history = new TetrominoType[4];
        private int _difficulty = 3;
        private int _bagIndex = 0;
        private int _bagSize = 7;
        private TetrominoType[] _bag = Array.Empty<TetrominoType>();

        public int Difficulty
        {
            get { return _difficulty; }
            set { _difficulty = value; }
        }
        public void Reset()
        {
            _bag = Array.Empty<TetrominoType>();
            _bagIndex = 0;
            Array.Clear(_drought, 0, _drought.Length);
            Array.Clear(_history, 0, _history.Length);
        }        
        public Tetromino NextPiece()
        {
            Tetromino piece;
            switch (_difficulty)
            {
                case 0:
                    piece = RandomPiece();
                    break;
                case 1:
                    piece = NESRandomPiece(RandomPiece());
                    break;
                case 2:
                    piece = TGMRandomPiece(RandomPiece());
                    break;
                case 3:
                    piece = NextBagPiece(7);
                    break;
                case 4:
                    piece = NextBagPiece(14);
                    break;
                case 5:
                    piece = TGM3RandomPiece();
                    break;
                default:
                    Trace.WriteLine("Сложность не определена");
                    piece = RandomPiece();
                    break;
            }
            RewriteHistory(piece.Type);
            return piece;
        }
        private Tetromino RandomPiece()
        {
            int rnd = _random.Next(7);
            switch (rnd)
            {
                case 0:
                    return TetrominoFactory.CreateI();
                case 1:
                    return TetrominoFactory.CreateJ();
                case 2:
                    return TetrominoFactory.CreateL();
                case 3:
                    return TetrominoFactory.CreateO();
                case 4:
                    return TetrominoFactory.CreateS();
                case 5:
                    return TetrominoFactory.CreateT();
                default:
                    return TetrominoFactory.CreateZ();
            }
        }
        private Tetromino NESRandomPiece(Tetromino rndPiece)
        {
            if (_history[0] == rndPiece.Type)
            {
                return NESRandomPiece(RandomPiece());
            }
            return rndPiece;
        }
        private Tetromino TGMRandomPiece(Tetromino rndPiece)
        {
            foreach (TetrominoType pieceType in _history)
            {
                if (pieceType == rndPiece.Type)
                {
                    return TGMRandomPiece(RandomPiece());
                }
            }
            return rndPiece;
        }
        private void FillBag()
        {
            _bag = new TetrominoType[_bagSize];
            int copies = _bagSize / 7;
            for (int i = 0; i < copies; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    _bag[i * 7 + j] = (TetrominoType)j;
                }
            }
            Random.Shared.Shuffle(_bag);
            for (int z = 0; z < _bagSize; z++)
            {
                Trace.Write(_bag[z]);
            }
            Trace.WriteLine("");
            _bagIndex = 0;
        }
        private Tetromino NextBagPiece(int size)
        {
            if (_bag.Length != size || _bagIndex >= _bag.Length)
            {
                _bagSize = size;
                FillBag();
            }
            return TetrominoFactory.CreateByType(_bag[_bagIndex++]);
        }        
        private Tetromino TGM3RandomPiece()
        {
            int index = 0;
            TetrominoType picked = TetrominoType.I;
            if (_bag.Length != 35)
            {
                _bagSize = 35;
                FillBag();
                Array.Clear(_drought, 0, _drought.Length);
            }
            for (int roll = 0; roll < 6; roll++)
            {
                index = _random.Next(_bagSize);
                picked = _bag[index];
                if (!_history.Contains(picked) || roll == 5) break;
                _bag[index] = GetDriestType();
            }
            for (int t = 0; t < 7; t++)
            {
                _drought[t]++;
            }
            _drought[(int)picked] = 0;
            _bag[index] = GetDriestType();
            return TetrominoFactory.CreateByType(picked);
        }
        private TetrominoType GetDriestType()
        {
            int max = -1;
            TetrominoType driest = TetrominoType.Z;
            for (int t = 0; t < 7; t++)
            {
                if (_drought[t] > max)
                {
                    max = _drought[t];
                    driest = (TetrominoType)t;
                }
            }
            return driest;
        }
        private void RewriteHistory(TetrominoType type)
        {
            for (int i = _history.Length - 1; i > 0; i--)
            {
                _history[i] = _history[i - 1];
            }
            _history[0] = type;
        }
    }
}
