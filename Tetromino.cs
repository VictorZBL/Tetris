using System.Collections.Generic;
using System.Windows.Media;

namespace Tetris
{
    public enum TetrominoType { I, J, L, O, S, T, Z }
    public class Tetromino
    {
        public int[,] Matrix { get; private set; }
        public int X { get; set; }
        public int Y { get; set; }
        public Brush FillColor { get; set; }
        public Brush StrokeColor { get; set; }
        public TetrominoType Type { get; }

        public Tetromino(int[,] matrix, TetrominoType type, Brush fillColor, Brush strokeColor)
        {
            Matrix = matrix;
            X = 3;
            Y = 0;
            FillColor = fillColor;
            StrokeColor = strokeColor;
            Type = type;
        }
        public IEnumerable<(int dx, int dy)> Cells()
        {
            for (int r = 0; r < Matrix.GetLength(0); r++)
            {
                for (int c = 0; c < Matrix.GetLength(1); c++)
                {
                    if (Matrix[r, c] == 1)
                    {
                        yield return (c, r);
                    }
                }                    
            }                
        }
        public Tetromino Clone() => new Tetromino((int[,])Matrix.Clone(), Type, FillColor, StrokeColor) { X = X, Y = Y };
        public Tetromino RotateCW()
        {
            int rows = Matrix.GetLength(0);
            int cols = Matrix.GetLength(1);
            int[,] rotated = new int[rows, cols];
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    rotated[c, rows - 1 - r] = Matrix[r, c];
                }
            }
            return new Tetromino(rotated, Type, FillColor, StrokeColor) { X = X, Y = Y };
        }
    }
}
