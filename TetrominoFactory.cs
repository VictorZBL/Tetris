using System.Diagnostics;
using System.Windows.Media;

namespace Tetris
{
    public static class TetrominoFactory
    {
        public static Tetromino CreateByType(TetrominoType type)
        {
            switch (type)
            {
                case TetrominoType.I:
                    return TetrominoFactory.CreateI();
                case TetrominoType.J:
                    return TetrominoFactory.CreateJ();
                case TetrominoType.L:
                    return TetrominoFactory.CreateL();
                case TetrominoType.O:
                    return TetrominoFactory.CreateO();
                case TetrominoType.S:
                    return TetrominoFactory.CreateS();
                case TetrominoType.T:
                    return TetrominoFactory.CreateT();
                case TetrominoType.Z:
                    return TetrominoFactory.CreateZ();
                default:
                    Trace.WriteLine("Указан неверный тип фигуры");
                    return TetrominoFactory.CreateZ();
            }
        }
        public static Tetromino CreateT()
        {
            Brush fillColor = Brushes.Red;
            Brush strokeColor = Brushes.DarkRed;
            TetrominoType type = TetrominoType.T;
            int[,] shape = new int[,]
            {
                { 0, 0, 0, },
                { 1, 1, 1, },
                { 0, 1, 0, },
            };
            return new Tetromino(shape, type, fillColor, strokeColor);
        }
        public static Tetromino CreateZ()
        {
            Brush fillColor = Brushes.Orange;
            Brush strokeColor = Brushes.DarkOrange;
            TetrominoType type = TetrominoType.Z;
            int[,] shape = new int[,]
            {
                { 0, 0, 0, },
                { 1, 1, 0, },
                { 0, 1, 1, },
            };
            return new Tetromino(shape, type, fillColor, strokeColor);
        }
        public static Tetromino CreateL()
        {
            Brush fillColor = Brushes.Yellow;
            Brush strokeColor = Brushes.Orange;
            TetrominoType type = TetrominoType.L;
            int[,] shape = new int[,]
            {
                { 0, 1, 0, },
                { 0, 1, 0, },
                { 0, 1, 1, },
            };
            return new Tetromino(shape, type, fillColor, strokeColor);
        }
        public static Tetromino CreateI()
        {
            Brush fillColor = Brushes.Green;
            Brush strokeColor = Brushes.DarkGreen;
            TetrominoType type = TetrominoType.I;
            int[,] shape = new int[,]
            {
                { 0, 1, 0, 0},
                { 0, 1, 0, 0},
                { 0, 1, 0, 0},
                { 0, 1, 0, 0},
            };
            return new Tetromino (shape, type, fillColor, strokeColor);
        }
        public static Tetromino CreateO() 
        {
            Brush fillColor = Brushes.DeepSkyBlue;
            Brush strokeColor = Brushes.Blue;
            TetrominoType type = TetrominoType.O;
            int[,] shape = new int[,]
            {
                { 1, 1, },
                { 1, 1, },
            };
            return new Tetromino(shape, type, fillColor, strokeColor);
        }
        public static Tetromino CreateJ()
        {
            Brush fillColor = Brushes.Blue;
            Brush strokeColor = Brushes.DarkBlue;
            TetrominoType type = TetrominoType.J;
            int[,] shape = new int[,]
            {
                { 0, 1, 0, },
                { 0, 1, 0, },
                { 1, 1, 0, },
            };
            return new Tetromino(shape, type, fillColor, strokeColor);
        }
        public static Tetromino CreateS()
        {
            Brush fillColor = Brushes.Purple;
            Brush strokeColor = Brushes.Purple;
            TetrominoType type = TetrominoType.S;
            int[,] shape = new int[,]
            {
                { 0, 0, 0, },
                { 0, 1, 1, },
                { 1, 1, 0, },
            };
            return new Tetromino(shape, type, fillColor, strokeColor);
        }
    }
}
