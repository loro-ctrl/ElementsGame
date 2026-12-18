
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using ElementsGame.Models;
using ElementsGame.Services;
using ElementsGame.ViewModels;

namespace ElementsGame.Views;

public partial class GameView : Window
{
    private readonly GameMap _gameMap;
    private readonly MapRenderer _mapRenderer;
    private readonly GameEngine _gameEngine;
    private readonly PlayerRenderer _playerRenderer;

    private readonly HashSet<Key> _pressedKeys = new();
    private readonly Stopwatch _stopwatch = new();

    private readonly ScaleTransform _cameraScale = new(1, 1);
    private readonly TranslateTransform _cameraTransform = new();

    private readonly int _level;
    private readonly MainWindow? _menuWindow;

    private const double ViewportWidth = 800;
    private const double ViewportHeight = 480;

    private bool _renderingStarted;
    private bool _victoryShown;
    private bool _gameOverShown;
    private bool _paused;

    // Флаг перехода между игровыми окнами.
    private bool _isChangingWindow;

    // Защита от повторного закрытия.
    private bool _isClosing;

    public GameView() : this(1, null)
    {
    }

    public GameView(int level) : this(level, null)
    {
    }

    public GameView(int level, MainWindow? menuWindow)
    {
        InitializeComponent();

        _level = Math.Clamp(level, 1, 3);
        _menuWindow = menuWindow;

        ConfigureAtmosphere();

        DataContext = new GameViewModel();

        Title = $"Elements: Two Souls — Level {_level}";

        _gameMap = new GameMap(_level);

        WorldCanvas.Width = _gameMap.Width * GameMap.TileSize;
        WorldCanvas.Height = _gameMap.Height * GameMap.TileSize;

        TransformGroup cameraGroup = new();

        cameraGroup.Children.Add(_cameraScale);
        cameraGroup.Children.Add(_cameraTransform);

        WorldCanvas.RenderTransform = cameraGroup;

        _mapRenderer = new MapRenderer(WorldCanvas);
        _mapRenderer.Draw(_gameMap);

        _gameEngine = new GameEngine(_gameMap);

        _playerRenderer = new PlayerRenderer(
            WorldCanvas,
            HudCanvas,
            _gameMap);

        UpdateVisuals();
        UpdateCamera(1);

        PreviewKeyDown += OnKeyDown;
        PreviewKeyUp += OnKeyUp;

        Loaded += OnWindowLoaded;
        Closed += OnWindowClosed;
    }

    // НАСТРОЙКА ТОНИРОВКИ

    private void ConfigureAtmosphere()
    {
        Color topColor;
        Color bottomColor;

        switch (_level)
        {
            case 1:
                topColor = Color.FromArgb(80, 55, 75, 45);
                bottomColor = Color.FromArgb(90, 35, 50, 30);
                break;

            case 2:
                topColor = Color.FromArgb(85, 130, 55, 25);
                bottomColor = Color.FromArgb(80, 70, 25, 15);
                break;

            default:
                topColor = Color.FromArgb(80, 20, 70, 95);
                bottomColor = Color.FromArgb(85, 10, 35, 60);
                break;
        }

        LinearGradientBrush atmosphereBrush = new()
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(0, 1)
        };

        atmosphereBrush.GradientStops.Add(
            new GradientStop(topColor, 0));

        atmosphereBrush.GradientStops.Add(
            new GradientStop(bottomColor, 1));

        AtmosphereOverlay.Fill = atmosphereBrush;
    }

    // ЗАПУСК ИГРОВОГО ЦИКЛА

    private void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        if (_isClosing || _renderingStarted)
            return;

        Focus();

        _stopwatch.Restart();

        CompositionTarget.Rendering += OnRendering;
        _renderingStarted = true;
    }

    private void OnRendering(object? sender, EventArgs e)
    {
        if (_isClosing)
            return;

        double elapsed = _stopwatch.Elapsed.TotalSeconds;
        _stopwatch.Restart();

        if (_paused || _victoryShown || _gameOverShown)
            return;

        float deltaTime = (float)Math.Clamp(elapsed, 0, 0.05);

        _gameEngine.Update(_pressedKeys, deltaTime);

        UpdateCamera(deltaTime);
        UpdateVisuals();

        if (_gameEngine.GameCompleted && !_victoryShown)
            ShowVictoryScreen();

        if (_gameEngine.GameOver && !_gameOverShown)
            ShowGameOverScreen();
    }

    // КАМЕРА

    private void UpdateCamera(float deltaTime)
    {
        double worldWidth = _gameMap.Width * GameMap.TileSize;
        double worldHeight = _gameMap.Height * GameMap.TileSize;

        double fireCenter = _gameEngine.FirePlayer.X + 12;
        double waterCenter = _gameEngine.WaterPlayer.X + 12;

        double playersCenter = (fireCenter + waterCenter) / 2.0;
        double playersDistance = Math.Abs(waterCenter - fireCenter);

        double requiredWidth = playersDistance + 180;

        double desiredScale = Math.Min(
            1.0,
            ViewportWidth / requiredWidth);

        desiredScale = Math.Max(0.5, desiredScale);

        double smoothing = Math.Min(1, deltaTime * 5);

        _cameraScale.ScaleX +=
            (desiredScale - _cameraScale.ScaleX) * smoothing;

        _cameraScale.ScaleY +=
            (desiredScale - _cameraScale.ScaleY) * smoothing;

        double scaledWorldWidth =
            worldWidth * _cameraScale.ScaleX;

        double scaledWorldHeight =
            worldHeight * _cameraScale.ScaleY;

        double desiredX =
            ViewportWidth / 2.0 -
            playersCenter * _cameraScale.ScaleX;

        if (scaledWorldWidth <= ViewportWidth)
        {
            desiredX =
                (ViewportWidth - scaledWorldWidth) / 2.0;
        }
        else
        {
            desiredX = Math.Clamp(
                desiredX,
                ViewportWidth - scaledWorldWidth,
                0);
        }

        double desiredY =
            (ViewportHeight - scaledWorldHeight) / 2.0;

        _cameraTransform.X +=
            (desiredX - _cameraTransform.X) * smoothing;

        _cameraTransform.Y +=
            (desiredY - _cameraTransform.Y) * smoothing;
    }

    // ОБНОВЛЕНИЕ ГРАФИКИ

    private void UpdateVisuals()
    {
        _playerRenderer.Update(
            _gameEngine.FirePlayer,
            _gameEngine.WaterPlayer,
            _gameMap.Crystals,
            _gameEngine.FireCrystalsCollected,
            _gameEngine.WaterCrystalsCollected,
            _gameMap.Doors,
            _gameEngine.AllCrystalsCollected,
            _gameEngine.GameCompleted,
            _gameEngine.FireLives,
            _gameEngine.WaterLives,
            _gameMap.MovingPlatforms);
    }

    // ПАУЗА

    private void TogglePause()
    {
        if (_victoryShown || _gameOverShown || _isClosing)
            return;

        _paused = !_paused;

        _pressedKeys.Clear();

        PauseOverlay.Visibility = _paused
            ? Visibility.Visible
            : Visibility.Collapsed;

        if (!_paused)
        {
            _stopwatch.Restart();
            Focus();
        }
    }

    private void PauseButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        TogglePause();
    }

    private void ResumeButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (_paused)
            TogglePause();
    }

    // ПОБЕДА И ПОРАЖЕНИЕ

    private void ShowVictoryScreen()
    {
        _victoryShown = true;

        _pressedKeys.Clear();

        _menuWindow?.UnlockNextLevel(_level);

        VictoryOverlay.Visibility = Visibility.Visible;
        GameOverOverlay.Visibility = Visibility.Collapsed;
        PauseOverlay.Visibility = Visibility.Collapsed;

        if (_level < 3)
        {
            VictoryTitle.Text = $"LEVEL {_level} COMPLETED!";

            VictoryDescription.Text =
                "Оба героя добрались до своих дверей!\nОтличная работа!";

            NextLevelButton.Visibility = Visibility.Visible;
        }
        else
        {
            VictoryTitle.Text = "GAME COMPLETED!";

            VictoryDescription.Text =
                "Вы прошли все три уровня!\nElements: Two Souls завершена!";

            NextLevelButton.Visibility = Visibility.Collapsed;
        }
    }

    private void ShowGameOverScreen()
    {
        _gameOverShown = true;

        _pressedKeys.Clear();

        GameOverOverlay.Visibility = Visibility.Visible;
        VictoryOverlay.Visibility = Visibility.Collapsed;
        PauseOverlay.Visibility = Visibility.Collapsed;

        GameOverTitle.Text = "GAME OVER!";

        if (_gameEngine.FireLives <= 0)
        {
            GameOverDescription.Text =
                "Огонь потерял все свои жизни!\nПопробуйте ещё раз.";
        }
        else
        {
            GameOverDescription.Text =
                "Вода потеряла все свои жизни!\nПопробуйте ещё раз.";
        }
    }

    // ПЕРЕЗАПУСК И ПЕРЕХОДЫ

    private void RestartButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        OpenLevel(_level);
    }

    private void GameOverRestartButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        OpenLevel(_level);
    }

    private void NextLevelButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (_level < 3)
            OpenLevel(_level + 1);
    }

    private void ReturnToMenuButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        ReturnToMenu();
    }

    private void ReturnToMenu()
    {
        if (_isClosing)
            return;

        _isChangingWindow = true;
        _pressedKeys.Clear();

        if (_menuWindow != null)
        {
            _menuWindow.Show();
            _menuWindow.Activate();
        }

        Close();
    }

    private void ExitButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void OpenLevel(int level)
    {
        if (_isClosing)
            return;

        _isChangingWindow = true;

        _pressedKeys.Clear();

        GameView newWindow = new GameView(level, _menuWindow);

        newWindow.Show();

        Close();
    }

    // КЛАВИАТУРА

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (_isClosing)
            return;

        if (e.Key == Key.Escape)
        {
            if (!_victoryShown && !_gameOverShown)
                TogglePause();

            e.Handled = true;
            return;
        }

        if (_victoryShown || _gameOverShown || _paused)
            return;

        _pressedKeys.Add(e.Key);
    }

    private void OnKeyUp(object sender, KeyEventArgs e)
    {
        _pressedKeys.Remove(e.Key);
    }

    // ЗАКРЫТИЕ ОКНА И ОСВОБОЖДЕНИЕ РЕСУРСОВ

    private void OnWindowClosed(object? sender, EventArgs e)
    {
        if (_isClosing)
            return;

        _isClosing = true;

        // Останавливаем игровой цикл.
        if (_renderingStarted)
        {
            CompositionTarget.Rendering -= OnRendering;
            _renderingStarted = false;
        }

        // Останавливаем секундомер.
        _stopwatch.Stop();

        // Освобождаем удерживаемые клавиши.
        _pressedKeys.Clear();

        // Если окно закрыли крестиком, завершаем приложение полностью
        if (!_isChangingWindow)
        {
            Application.Current.Shutdown();
        }
    }
}
