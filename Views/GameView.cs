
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

    private bool _renderingStarted;

    public GameView()
    {
        InitializeComponent();

        DataContext = new GameViewModel();

        _gameMap = new GameMap();

        _mapRenderer = new MapRenderer(GameCanvas);
        _mapRenderer.Draw(_gameMap);

        _gameEngine = new GameEngine(_gameMap);

        _playerRenderer = new PlayerRenderer(
            GameCanvas, _gameMap);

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
            _gameEngine.GameCompleted);
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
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
