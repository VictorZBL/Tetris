using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Tetris
{
    public static class TetrominoFactory
    {
        public static Tetromino CreateT()
        {
            Brush fillColor = Brushes.Red;
            Brush strokeColor = Brushes.DarkRed;
            int[,] shape = new int[,]
            {
                { 0, 0, 0, },
                { 1, 1, 1, },
                { 0, 1, 0, },
            };
            return new Tetromino(shape, fillColor, strokeColor);
        }
        public static Tetromino CreateZ()
        {
            Brush fillColor = Brushes.Orange;
            Brush strokeColor = Brushes.DarkOrange;
            int[,] shape = new int[,]
            {
                { 0, 0, 0, },
                { 1, 1, 0, },
                { 0, 1, 1, },
            };
            return new Tetromino(shape, fillColor, strokeColor);
        }
        public static Tetromino CreateL()
        {
            Brush fillColor = Brushes.Yellow;
            Brush strokeColor = Brushes.Orange;
            int[,] shape = new int[,]
            {
                { 0, 1, 0, },
                { 0, 1, 0, },
                { 0, 1, 1, },
            };
            return new Tetromino(shape, fillColor, strokeColor);
        }
        public static Tetromino CreateI()
        {
            Brush fillColor = Brushes.Green;
            Brush strokeColor = Brushes.DarkGreen;
            int[,] shape = new int[,]
            {
                { 0, 1, 0, 0},
                { 0, 1, 0, 0},
                { 0, 1, 0, 0},
                { 0, 1, 0, 0},
            };
            return new Tetromino (shape, fillColor, strokeColor);
        }
        public static Tetromino CreateO() 
        {
            Brush fillColor = Brushes.SkyBlue;
            Brush strokeColor = Brushes.Blue;
            int[,] shape = new int[,]
            {
                { 1, 1, },
                { 1, 1, },
            };
            return new Tetromino(shape, fillColor, strokeColor);
        }
        public static Tetromino CreateJ()
        {
            Brush fillColor = Brushes.Blue;
            Brush strokeColor = Brushes.DarkBlue;
            int[,] shape = new int[,]
            {
                { 0, 1, 0, },
                { 0, 1, 0, },
                { 1, 1, 0, },
            };
            return new Tetromino(shape, fillColor, strokeColor);
        }
        public static Tetromino CreateS()
        {
            Brush fillColor = Brushes.Magenta;
            Brush strokeColor = Brushes.Purple;
            int[,] shape = new int[,]
            {
                { 0, 0, 0, },
                { 0, 1, 1, },
                { 1, 1, 0, },
            };
            return new Tetromino(shape, fillColor, strokeColor);
        }
    }
}
