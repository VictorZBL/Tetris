using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tetris
{
    public class GameBoard
    {
        public const int Width = 10;
        public const int Height = 20;
        private readonly int[,] _cells = new int[Width, Height];
        public int this[int x, int y]
        {
            get
            {
                if (x < 0 || x >= Width || y < 0 || y >= Height)
                {
                    return -1;
                }
                else
                {
                    return _cells[x, y];
                }
            }
            private set { _cells[x, y] = value; }
        }
        public bool Collides(Tetromino pieсe)
        {
            foreach (var (dx, dy) in pieсe.Cells())
            {
                int x = pieсe.X + dx;
                int y = pieсe.Y + dy;
                if (x < 0 || x>= Width || y >= Height)
                {
                    return true;
                }
                if (y >= 0 && _cells[x, y] != 0)
                {
                    return true;
                }
            }
            return false;
        }
        public void Lock(Tetromino piece, int value)
        {
            foreach (var (dx, dy) in piece.Cells())
            {
                int x = piece.X + dx;
                int y = piece.Y + dy;
                if (x >= 0 && x < Width && y < Height)
                {
                    _cells[x, y] = value;
                }
            }
        }
        public bool IsRowFull(int y)
        {
            for (int x = 0; x < Width; x++)
            {
                if (_cells[x, y] == 0)
                {
                    return false;
                }
            }
            return true;
        }
        public void ClearRow(int y)
        {
            for (int x = 0; x <Width; x++)
            {
                _cells[x, y] = 0;
            }
        }
        public void ShiftDown(int fromY)
        {
            for (int y = fromY; y > 0; y--)
            {
                for (int x = 0; x < Width; x++)
                {
                    _cells[x, y] = _cells[x, y - 1];
                }
            }
            for (int x = 0; x < Width; x++)
            {
                _cells[x, 0] = 0;
            }
        }
        public void ClearBoard()
        {
            Array.Clear(_cells, 0 , _cells.Length);
        }
    }
}
