using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Tetris
{
    public class GameLogic
    {
        private readonly GameBoard _board = new GameBoard();
        private readonly Random _random = new Random();
        private Tetromino _currentPiece;

        public GameBoard Board { get { return _board; } }
        public Tetromino CurrentPiece { get { return _currentPiece; } }

        public void StartGame()
        {
            _board.ClearBoard();
            SpawnPiece();
        }
        public void SpawnPiece()
        {
            _currentPiece = RandomPiece();
            if (_board.Collides(_currentPiece))
            {
                _currentPiece = null;
            } 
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
        public bool TryMove(int dx, int dy)
        {
            if (_currentPiece == null)
            {
                return false;
            }
            Tetromino testPiece = _currentPiece.Clone();
            testPiece.X += dx;
            testPiece.Y += dy;
            if (_board.Collides(testPiece))
            {
                return false;
            }
            _currentPiece.X = testPiece.X;
            _currentPiece.Y = testPiece.Y;
            return true;
        }
        public bool TryRotate()
        {
            if (_currentPiece == null)
            {
                return false;
            }
            Tetromino testPiece = _currentPiece.RotateCW();
            foreach (var (kx, ky) in new[] { (0,0), (-1,0), (1,0), (-2,0), (2,0), (0, -1) })
            {
                testPiece.X = _currentPiece.X + kx;
                testPiece.Y = _currentPiece.Y + ky;
                if (!_board.Collides(testPiece))
                {
                    _currentPiece = testPiece;
                    return true;
                }
            }
            return false;
        }
        public void StepDown()
        {
            if (_currentPiece == null)
            {
                return;
            }
            if (!TryMove(0, 1))
            {
                LockAndNext();
            }
        }
        public void HardDrop()
        {
            if (_currentPiece == null)
            {
                return;
            }
            while (TryMove(0, 1)) { }
            LockAndNext();
        }
        private void LockAndNext()
        {
            if (_currentPiece != null)
            {
                _board.Lock(_currentPiece, 1);
            }
            ClearFullRows();
            SpawnPiece();
        }
        private void ClearFullRows()
        {
            for (int y = GameBoard.Height - 1; y >= 0; y--)
            {
                if (_board.IsRowFull(y))
                {
                    _board.ClearRow(y);
                    _board.ShiftDown(y);
                    y++;
                }
            }
        }
    }
}
