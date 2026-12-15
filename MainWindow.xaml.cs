
using System.Windows;
using ElementsGame.Models;
using ElementsGame.Services;
using ElementsGame.ViewModels;

namespace ElementsGame.Views;

public partial class GameView : Window
{
    private readonly GameMap _gameMap;
    private readonly MapRenderer _mapRenderer;

    public GameView()
    {
        InitializeComponent();

        DataContext = new GameViewModel();

        _gameMap = new GameMap();
        _mapRenderer = new MapRenderer(GameCanvas);

        _mapRenderer.Draw(_gameMap);
    }
}
