using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml.Linq;

namespace Tetris
{
    public partial class MainWindow : Window
    {
        private const double CanvasCellSize = 20.0;
        private const double BlockSize = 18.0;
        private readonly GameLogic _game = new();
        private readonly TetrisRandom _tetrisRandom = new();
        private ShapesMaker _shapesMaker = new();

        private DispatcherTimer _dasTimer;
        private DispatcherTimer _gravityTimer;
        private DispatcherTimer _statsTimer;
        private Key _heldKey = Key.None;

        private Rectangle[,] _boardRects;

        public MainWindow()
        {
            InitializeComponent();
            GameDifficultCb.ItemsSource = _game.DifficultyNames;
        }
        private void RestartGame()
        {
            _gravityTimer?.Stop();
            _dasTimer?.Stop();
            _statsTimer?.Stop();

            _gravityTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            _gravityTimer.Tick += GravityTimer_Tick;

            _dasTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };

            _dasTimer.Tick += DasTimer_Tick;

            _statsTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            _statsTimer.Tick += (s, e) => UpdateTimer();
            _statsTimer.Start();

            _tetrisRandom.Difficulty = (((KeyValuePair<int, string>)GameDifficultCb.SelectedItem).Key);
            GameDifficultCb.IsEnabled = false;
            _game.StartGame();
            BuildBoardUI();

            RenderAll();
            _gravityTimer.Start();
        }
        private void PauseGame()
        {
            if (_game.IsGameRunning)
            {
                _gravityTimer?.Stop();
                _dasTimer?.Stop();
                _statsTimer?.Stop();
                _game.ChangeRunningStatus(false);
            }
            else
            {
                _gravityTimer?.Start();
                _dasTimer?.Start();
                _statsTimer?.Start();
                _game.ChangeRunningStatus(true);
            }            
        }
        private void BuildBoardUI()
        {
            BoardCanvas.Children.Clear();
            _boardRects = new Rectangle[GameBoard.Width, GameBoard.Height];
            for (int y = 0; y < GameBoard.Height; y++)
            {
                for (int x = 0; x < GameBoard.Width; x++)
                {
                    Rectangle rectangle = _shapesMaker.MakeRectangle(BlockSize, BlockSize, Brushes.Transparent, Brushes.Transparent);
                    Canvas.SetLeft(rectangle, x * CanvasCellSize);
                    Canvas.SetTop(rectangle, y * CanvasCellSize);
                    BoardCanvas.Children.Add(rectangle);
                    _boardRects[x, y] = rectangle;
                }
            }
        }
        private void RenderBoard()
        {
            GameBoard board = _game.Board;
            for (int y = 0; y < GameBoard.Height; y++)
            {
                for (int x = 0; x < GameBoard.Width; x++)
                {
                    if (board[x, y] != 0)
                    {
                        _boardRects[x, y].Fill = Brushes.Gray;
                    }
                    else
                    {
                        _boardRects[x, y].Fill = Brushes.Transparent;
                    }
                }
            }
        }
        private void RenderPiece()
        {
            PieceCanvas.Children.Clear();
            Tetromino piece = _game.CurrentPiece;
            if (piece == null) return;
            foreach (var (dx, dy) in piece.Cells())
            {
                DrawCell(piece.X + dx, piece.Y + dy, PieceCanvas, piece.FillColor);
            }
        }
        private void DrawCell(double x, double y, Canvas targetCanvas, Brush fillColor, Brush strokeColor = null)
        {
            Rectangle rectangle = _shapesMaker.MakeRectangle(BlockSize, BlockSize, fillColor, strokeColor);
            Canvas.SetLeft(rectangle, x * CanvasCellSize);
            Canvas.SetTop(rectangle, y * CanvasCellSize);
            targetCanvas.Children.Add(rectangle);
        }
        private void RenderPreview(Tetromino piece, Canvas targetCanvas, double cellSize)
        {
            targetCanvas.Children.Clear();
            if (piece == null) return;
            int minX = 10, maxX = -10, minY = 10, maxY = -10;
            double targetCanvasHeigth = targetCanvas.ActualHeight;
            double targetCanvasWidth = targetCanvas.ActualWidth;
            foreach (var (dx, dy) in piece.Cells())
            {
                if (dx < minX) minX = dx;
                if (dx > maxX) maxX = dx;
                if (dy < minY) minY = dy;
                if (dy > maxY) maxY = dy;
            }
            int width = maxX - minX + 1;
            int height = maxY - minY + 1;
            double offsetX = (targetCanvasWidth - (width * cellSize)) / 2;
            double offsetY = (targetCanvasHeigth - (height * cellSize)) / 2;
            foreach (var (dx, dy) in piece.Cells())
            {
                var rect = _shapesMaker.MakeRectangle(cellSize - 1, cellSize - 1, piece.FillColor);
                Canvas.SetLeft(rect, offsetX + (dx - minX) * cellSize);
                Canvas.SetTop(rect, offsetY + (dy - minY) * cellSize);
                targetCanvas.Children.Add(rect);
            }
        }
        private void RenderAll()
        {
            RenderBoard();
            RenderPiece();
            RenderPreview(_game.NextPiece, NextPieceCanvas, CanvasCellSize / 2);
            RenderPreview(_game.HoldPiece, HoldPieceCanvas, CanvasCellSize / 2);
            UpdateStats();
            UpdateGravityInterval();
        }
        private void UpdateGravityInterval()
        {
            int desiredInterval = _game.GravityIntervalMs;
            if (_gravityTimer.Interval.TotalMilliseconds != desiredInterval)
            {
                _gravityTimer.Interval = TimeSpan.FromMilliseconds(desiredInterval);
            }
        }
        private void UpdateStats()
        {
            ScoreTB.Text = $"Score: {_game.Score}";
            LinesTB.Text = $"Lines: {_game.Lines}";
            LevelTB.Text = $"Level: {_game.Level}";
        }
        private void UpdateTimer()
        {

            TimeTB.Text = $"Time: {(DateTime.Now - _game.GameStartTime).ToString(@"mm\:ss")}";
        }
        private void GravityTimer_Tick(object sender, EventArgs e)
        {
            if (_game.CurrentPiece == null) return;
            if (_game.TryMove(0, 1))
            {
                RenderPiece();
            }
            else
            {
                _game.StepDown();
                RenderAll();
                if (!_game.IsGameRunning)
                {
                    _gravityTimer.Stop();
                    _dasTimer.Stop();
                    MessageBox.Show($"Игра окончена {_game.Score}");
                }
            }
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.IsRepeat) return;
            switch (e.Key)
            {
                case Key.Left:
                case Key.Right:
                    if (_game.TryMove(e.Key == Key.Left ? -1 : 1, 0))
                    {
                        RenderPiece();
                    }
                    StartDas(e.Key);
                    e.Handled = true;
                    break;
                case Key.Up:
                    if (_game.TryRotate())
                    {
                        RenderPiece();
                    }
                    e.Handled = true;
                    break;
                case Key.Down:
                    if (_game.TryMove(0, 1))
                    {
                        RenderPiece();
                    }
                    StartDas(Key.Down);
                    e.Handled = true;
                    break;
                case Key.Space:
                    _game.HardDrop();
                    RenderAll();
                    e.Handled = true;
                    break;
                case Key.C:
                case Key.LeftShift:
                case Key.RightShift:
                    _game.HoldCurrentPiece();
                    RenderAll();
                    e.Handled = true;
                    break;
                case Key.R:
                    RestartGame();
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
                RenderPiece();
            }
            _dasTimer.Interval = TimeSpan.FromMilliseconds(30);
        }

        private void StartGameBtn_Click(object sender, RoutedEventArgs e)
        {
            StartGameBtn.Visibility = Visibility.Collapsed;
            PauseGameBtn.Visibility = Visibility.Visible;
            RestartGameBtn.Visibility = Visibility.Visible;
            RestartGame();
        }

        private void PauseGameBtn_Click(object sender, RoutedEventArgs e)
        {
            PauseGame();
            if (!_game.IsGameRunning)
            {
                PauseGameBtn.Content = "Continue";
            }
            else
            {
                PauseGameBtn.Content = "Pause";
            }
        }
        private void RestartGameBtn_Click(object sender, RoutedEventArgs e)
        {
            RestartGame();
        }
    }
}
