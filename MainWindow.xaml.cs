
using System.Windows;
using ElementsGame.ViewModels;

namespace ElementsGame.Views;

public partial class GameView : Window
{
    public GameView()
    {
        InitializeComponent();
        DataContext = new GameViewModel();
    }
}
