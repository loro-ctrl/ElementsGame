
using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using ElementsGame.Views;

namespace ElementsGame;

public partial class MainWindow : Window
{
    private int _unlockedLevel = 1;

    private readonly string _progressDirectory =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ElementsTwoSouls");

    private string ProgressFile =>
        Path.Combine(_progressDirectory, "progress.json");

    public MainWindow()
    {
        InitializeComponent();

        LoadProgress();
        UpdateLevelButtons();
    }

    private void LoadProgress()
    {
        try
        {
            if (!File.Exists(ProgressFile))
            {
                _unlockedLevel = 1;
                return;
            }

            string json = File.ReadAllText(ProgressFile);

            ProgressData? data =
                JsonSerializer.Deserialize<ProgressData>(json);

            _unlockedLevel = Math.Clamp(
                data?.UnlockedLevel ?? 1,
                1,
                3);
        }
        catch
        {
            _unlockedLevel = 1;
        }
    }

    private void SaveProgress()
    {
        try
        {
            Directory.CreateDirectory(_progressDirectory);

            ProgressData data = new()
            {
                UnlockedLevel = _unlockedLevel
            };

            string json = JsonSerializer.Serialize(data);

            File.WriteAllText(ProgressFile, json);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось сохранить прогресс:\n{ex.Message}",
                "Ошибка сохранения",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void UpdateLevelButtons()
    {
        Level1Button.IsEnabled = true;
        Level2Button.IsEnabled = _unlockedLevel >= 2;
        Level3Button.IsEnabled = _unlockedLevel >= 3;

        Level1Button.Opacity = 1;
        Level2Button.Opacity = Level2Button.IsEnabled ? 1 : 0.4;
        Level3Button.Opacity = Level3Button.IsEnabled ? 1 : 0.4;

        ProgressText.Text =
            $"Открыт уровень: {_unlockedLevel} из 3";
    }

    public void UnlockNextLevel(int completedLevel)
    {
        int newUnlockedLevel = Math.Min(3, completedLevel + 1);

        if (newUnlockedLevel > _unlockedLevel)
        {
            _unlockedLevel = newUnlockedLevel;

            SaveProgress();
            UpdateLevelButtons();
        }
    }

    private void StartLevel(int level)
    {
        if (level < 1 || level > _unlockedLevel)
            return;

        Hide();

        GameView game = new GameView(level, this);

        game.Show();
    }

    private void PlayButton_Click(object sender, RoutedEventArgs e)
    {
        StartLevel(_unlockedLevel);
    }

    private void Level1Button_Click(object sender, RoutedEventArgs e)
    {
        StartLevel(1);
    }

    private void Level2Button_Click(object sender, RoutedEventArgs e)
    {
        StartLevel(2);
    }

    private void Level3Button_Click(object sender, RoutedEventArgs e)
    {
        StartLevel(3);
    }

    private void ControlsButton_Click(object sender, RoutedEventArgs e)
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

    private void ExitButton_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private class ProgressData
    {
        public int UnlockedLevel { get; set; } = 1;
    }
}
