using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Diagnostics;
using System;
using System.Windows.Threading;
using System.Linq;

namespace Tetris
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const double GridSize = 20.0;
        private readonly GameLogic _game = new GameLogic();
        private ShapesMaker _shapesMaker = new ShapesMaker();
        private DispatcherTimer _dasTimer;
        private Key _heldKey = Key.None;
        private DispatcherTimer _gravityTimer;
        private Rectangle[,] _cellUI;

        public MainWindow()
        {
            InitializeComponent();

            _gravityTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            _gravityTimer.Tick += (sender, e) => { _game.StepDown(); Render(); };
            //_gravityTimer.Tick += GravityTimer_Tick;

            _dasTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
            _dasTimer.Tick += DasTimer_Tick;

            //BuildUI();
            _game.StartGame();
            Render();
            _gravityTimer.Start();
        }
        private void Render()
        {
            GameCanvas.Children.Clear();
            GameBoard board = _game.Board;
            Tetromino piece = _game.CurrentPiece;


            for (int y = 0; y < GameBoard.Height; y++)
            {
                for (int x = 0; x < GameBoard.Width; x++)
                {
                    if (board[x, y] != 0)
                    {
                        DrawCell(x, y, Brushes.Gray, Brushes.Black);
                    }
                }
            }
            if (piece != null)
            {
                foreach (var (dx, dy) in piece.Cells())
                {
                    DrawCell(piece.X + dx, piece.Y + dy, piece.FillColor, piece.StrokeColor);
                }
            }
        }
        private void DrawCell(int x, int y, Brush fill, Brush stroke)
        {
            Rectangle rectangle = _shapesMaker.MakeRectangle(GridSize, GridSize, fill, stroke);
            Canvas.SetLeft(rectangle, x * GridSize);
            Canvas.SetTop(rectangle, y * GridSize);
            GameCanvas.Children.Add(rectangle);
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.IsRepeat) return;
            switch (e.Key)
            {
                case Key.Left:
                case Key.Right:
                    if (_game.TryMove(e.Key == Key.Left ? -1 : 1, 0)) Render();
                    StartDas(e.Key);
                    e.Handled = true;
                    break;
                case Key.Up:
                    if (_game.TryRotate())
                    {
                        Render();
                    }
                    e.Handled = true;
                    break;
                case Key.Down:
                    if (_game.TryMove(0, 1))
                    {
                        Render();
                    }
                    StartDas(Key.Down);
                    e.Handled = true;
                    break;
                case Key.Space:
                    _game.HardDrop();
                    Render();
                    e.Handled = true;
                    break;
            }
        }
        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == _heldKey)
            {
                StopDas();
            }
            e.Handled = true;
        }
        private void StartDas(Key key)
        {
            _heldKey = key;
            _dasTimer.Stop();
            _dasTimer.Interval = TimeSpan.FromMilliseconds(150);
            _dasTimer.Start();
        }
        private void StopDas()
        {
            _heldKey = Key.None;
            _dasTimer.Stop();
        }
        private void DasTimer_Tick(object sender, EventArgs e)
        {
            if (_heldKey == Key.None) return;
            bool moved;
            switch (_heldKey)
            {
                case Key.Left:
                    moved = _game.TryMove(-1, 0);
                    break;
                case Key.Right:
                    moved = _game.TryMove(1, 0);
                    break;
                case Key.Down:
                    moved = _game.TryMove(0, 1);
                    break;
                default:
                    moved = false; 
                    break;
            }
            if (moved)
            {
                Render();
            }
            _dasTimer.Interval = TimeSpan.FromMilliseconds(30);
        }
    }
}
