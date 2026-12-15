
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

    private readonly int _level;

    private bool _renderingStarted;
    private bool _victoryShown;
    private bool _gameOverShown;

    public GameView() : this(1)
    {
    }

    public GameView(int level)
    {
        InitializeComponent();

        _level = Math.Clamp(level, 1, 3);

        DataContext = new GameViewModel();

        Title = $"Elements: Two Souls — Level {_level}";

        _gameMap = new GameMap(_level);

        _mapRenderer = new MapRenderer(GameCanvas);
        _mapRenderer.Draw(_gameMap);

        _gameEngine = new GameEngine(_gameMap);

        _playerRenderer = new PlayerRenderer(
            GameCanvas,
            _gameMap);

        UpdateVisuals();

        PreviewKeyDown += OnKeyDown;
        PreviewKeyUp += OnKeyUp;

        Loaded += OnWindowLoaded;
        Closed += OnWindowClosed;
    }

    private void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        Focus();

        _stopwatch.Restart();

        CompositionTarget.Rendering += OnRendering;
        _renderingStarted = true;
    }

    private void OnRendering(object? sender, EventArgs e)
    {
        double elapsed = _stopwatch.Elapsed.TotalSeconds;
        _stopwatch.Restart();

        float deltaTime = (float)Math.Clamp(elapsed, 0, 0.05);

        _gameEngine.Update(_pressedKeys, deltaTime);

        UpdateVisuals();

        if (_gameEngine.GameCompleted && !_victoryShown)
        {
            ShowVictoryScreen();
        }

        if (_gameEngine.GameOver && !_gameOverShown)
        {
            ShowGameOverScreen();
        }
    }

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
            _gameEngine.WaterLives);
    }

    private void ShowVictoryScreen()
    {
        _victoryShown = true;

        _pressedKeys.Clear();

        VictoryOverlay.Visibility = Visibility.Visible;
        GameOverOverlay.Visibility = Visibility.Collapsed;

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

    private void RestartButton_Click(object sender, RoutedEventArgs e)
    {
        OpenLevel(_level);
    }

    private void GameOverRestartButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        OpenLevel(_level);
    }

    private void NextLevelButton_Click(object sender, RoutedEventArgs e)
    {
        if (_level < 3)
        {
            OpenLevel(_level + 1);
        }
    }

    private void ExitButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OpenLevel(int level)
    {
        GameView newWindow = new GameView(level);

        newWindow.Show();

        Close();
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (_victoryShown || _gameOverShown)
            return;

        _pressedKeys.Add(e.Key);
    }

    private void OnKeyUp(object sender, KeyEventArgs e)
    {
        _pressedKeys.Remove(e.Key);
    }

    private void OnWindowClosed(object? sender, EventArgs e)
    {
        if (_renderingStarted)
        {
            CompositionTarget.Rendering -= OnRendering;
            _renderingStarted = false;
        }

        _stopwatch.Stop();
    }
}
