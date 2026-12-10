using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Tetris
{
    public class ShapesMaker
    {
        public Rectangle MakeRectangle(double width, double height, Brush fillColor, Brush strokeColor, double strokeThickness = 1, string tag = "piece")
        {
            Rectangle block = new Rectangle
            {
                Width = width,
                Height = height,
                Fill = fillColor,
                Stroke = strokeColor,
                StrokeThickness = strokeThickness,
                Tag = tag
            };
            return block;
        }
    }
}
