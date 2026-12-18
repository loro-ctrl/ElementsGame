
using System;
using System.Windows;
using ElementsGame.Views;
using ElementsGame.ViewModels;
using System.Reactive.Disposables;

namespace ElementsGame;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel;

    private readonly CompositeDisposable _subscriptions = new();

    public MainWindow()
    {
        InitializeComponent();

        _viewModel = new MainWindowViewModel();

        DataContext = _viewModel;

        // Команда запуска последнего открытого уровня.
        _viewModel.PlayCommand
            .Subscribe(StartLevel)
            .DisposeWith(_subscriptions);

        // Команды запуска отдельных уровней.
        _viewModel.Level1Command
            .Subscribe(StartLevel)
            .DisposeWith(_subscriptions);

        _viewModel.Level2Command
            .Subscribe(StartLevel)
            .DisposeWith(_subscriptions);

        _viewModel.Level3Command
            .Subscribe(StartLevel)
            .DisposeWith(_subscriptions);

        // Команда отображения управления.
        _viewModel.ControlsCommand
            .Subscribe(_ => ShowControls())
            .DisposeWith(_subscriptions);

        // Команда выхода из игры.
        _viewModel.ExitCommand
            .Subscribe(_ => Application.Current.Shutdown())
            .DisposeWith(_subscriptions);

        // Обработка ошибок сохранения прогресса.
        _viewModel.ProgressSaveFailed += OnProgressSaveFailed;

        Closed += MainWindow_Closed;
    }

    private void StartLevel(int level)
    {
        if (level < 1 || level > _viewModel.UnlockedLevel)
            return;

        Hide();

        GameView game = new GameView(level, this);

        game.Show();
    }

    // Вызывается GameView после прохождения уровня.
    public void UnlockNextLevel(int completedLevel)
    {
        _viewModel.UnlockNextLevel(completedLevel);
    }

    private void ShowControls()
    {
        MessageBox.Show(
            "УПРАВЛЕНИЕ\n\n" +
            "ОГОНЬ:\n" +
            "A / D — движение\n" +
            "W — прыжок\n\n" +
            "ВОДА:\n" +
            "← / → — движение\n" +
            "↑ — прыжок\n\n" +
            "ESC — пауза",
            "Управление",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void OnProgressSaveFailed(
        object? sender,
        string message)
    {
        MessageBox.Show(
            $"Не удалось сохранить прогресс:\n{message}",
            "Ошибка сохранения",
            MessageBoxButton.OK,
            MessageBoxImage.Warning);
    }

    private void MainWindow_Closed(
        object? sender,
        EventArgs e)
    {
        _viewModel.ProgressSaveFailed -= OnProgressSaveFailed;

        _subscriptions.Dispose();
    }
}
