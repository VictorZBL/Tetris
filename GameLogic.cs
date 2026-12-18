using System;
using System.Diagnostics;
using System.IO.Pipes;

namespace Tetris
{
    public class GameLogic
    {
        private int[] _points = { 0, 100, 300, 700, 1500 };
        private int _difficulty = 2;

        private readonly GameBoard _board = new GameBoard();
        private readonly Random _random = new Random();

        private Tetromino _currentPiece;
        private Tetromino _nextPiece;
        private Tetromino _holdPiece;
        private TetrominoType[] _piecesHistory = new TetrominoType[4];
        private bool _isHoldUsed = false;

        private int _score = 0;
        private int _lines = 0;
        private int _level = 1;
        private DateTime _gameStartTime;
        private bool _isGameRunning;

        public GameBoard Board { get { return _board; } }
        public Tetromino CurrentPiece { get { return _currentPiece; } }
        public Tetromino NextPiece { get { return _nextPiece; } }
        public Tetromino HoldPiece { get { return _holdPiece; } }
        public int Score { get { return _score; } }
        public int Lines { get { return _lines; } }
        public int Level { get { return _level; } }
        public DateTime GameStartTime { get { return _gameStartTime; } }
        public bool IsGameRunning { get { return _isGameRunning; } }
        public int GravityIntervalMs { get { return Math.Max(50, 500 - (_level - 1) * 40); } }

        public void StartGame()
        {
            _board.ClearBoard();
            _holdPiece = null;
            _isHoldUsed = false;
            _score = 0;
            _lines = 0;
            _level = 1;
            _gameStartTime = DateTime.Now;
            _isGameRunning = true;

            _nextPiece = RandomPiece();
            SetStartHistory(_nextPiece.Type);
            SpawnPiece();
        }
        public void SpawnPiece()
        {            
            _currentPiece = _nextPiece;
            RewritePieceHistory();
            _nextPiece = SmartRandomPiece();
            _currentPiece.X = 3;
            _currentPiece.Y = 0;
            _isHoldUsed = false;
            if (_board.Collides(_currentPiece))
            {
                _currentPiece = null;
                _isGameRunning = false;
            }
        }
        public void HoldCurrentPiece()
        {
            if (_currentPiece == null || _isHoldUsed) return;
            if (_holdPiece == null)
            {
                _holdPiece = _currentPiece;
                SpawnPiece();
            }
            else
            {
                Tetromino tmp = _holdPiece;
                _holdPiece = _currentPiece;
                _currentPiece = tmp;
                _currentPiece.X = 3;
                _currentPiece.Y = 0;
                if (_board.Collides(_currentPiece))
                {
                    _currentPiece = null;
                    _isGameRunning = false;
                }
            }
            _isHoldUsed = true;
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
        private Tetromino SmartRandomPiece()
        {
            Tetromino rndPiece = RandomPiece();
            switch (_difficulty)
            {
                case 0:
                    return rndPiece;
                case 1:
                    return NESRandomPiece(rndPiece);
                case 2:
                    return TGMRandomPiece(rndPiece);
                default:
                    Trace.WriteLine("Сложность не определена");
                    return rndPiece;
            }

        }
        private Tetromino NESRandomPiece(Tetromino rndPiece)
        {
            if (_currentPiece.Type == rndPiece.Type)
            {
                return NESRandomPiece(RandomPiece());
            }
            return rndPiece;
        }
        private Tetromino TGMRandomPiece(Tetromino rndPiece)
        {
            foreach (TetrominoType pieceType in _piecesHistory)
            {
                if (pieceType == rndPiece.Type)
                {
                    return TGMRandomPiece(RandomPiece());
                }
            }
            return rndPiece;
        }
        private void RewritePieceHistory()
        {
            if (_currentPiece == null) return;
            Trace.WriteLine("History");
            for (int i = _piecesHistory.Length - 1; i > 0; i--)
            {
                _piecesHistory[i] = _piecesHistory[i - 1];
                Trace.Write(_piecesHistory[i]);
            }
            _piecesHistory[0] = _currentPiece.Type;
            Trace.Write(_piecesHistory[0]);
            
        }
        private void SetStartHistory(TetrominoType type)
        {
            for (int i = 0;  i < _piecesHistory.Length; i++)
            {
                _piecesHistory[i] = type;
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
            foreach (var (kx, ky) in new[] { (0, 0), (-1, 0), (1, 0), (-2, 0), (2, 0), (0, -1) })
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
            if (_currentPiece == null) return;
            int dropped = 0;
            while (TryMove(0, 1)) 
            {
                dropped++;
            }
            _score += dropped * 2;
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
            int clearedLines = 0;
            int newLevel;
            for (int y = GameBoard.Height - 1; y >= 0; y--)
            {
                if (_board.IsRowFull(y))
                {
                    _board.ClearRow(y);
                    _board.ShiftDown(y);
                    y++;
                    clearedLines++;
                }
            }
            if (clearedLines > 0)
            {
                _score += _points[clearedLines] * _level;
                _lines += clearedLines;
                newLevel = _lines / 10 + 1;
                if (newLevel != _level)
                {
                    _level = newLevel;
                }
            }
        }
    }
}
