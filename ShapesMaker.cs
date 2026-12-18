using System.Windows.Media;
using System.Windows.Shapes;

namespace Tetris
{
    public class ShapesMaker
    {
        public Rectangle MakeRectangle(double width, double height, Brush fillColor, Brush strokeColor = null, double strokeThickness = 1, string tag = "piece")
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
