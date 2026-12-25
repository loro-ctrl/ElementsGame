
using System;
using System.IO;
using System.Text.Json;
using System.Reactive;
using ReactiveUI;

namespace ElementsGame.ViewModels;

public class MainWindowViewModel : ReactiveObject
{
    private int _unlockedLevel = 1;

    private readonly string _progressDirectory =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "ElementsTwoSouls");

    private string ProgressFile =>
        Path.Combine(_progressDirectory, "progress.json");

    public int UnlockedLevel
    {
        get => _unlockedLevel;
        private set
        {
            this.RaiseAndSetIfChanged(
                ref _unlockedLevel,
                value);

            this.RaisePropertyChanged(nameof(ProgressText));
            this.RaisePropertyChanged(nameof(Level2Opacity));
            this.RaisePropertyChanged(nameof(Level3Opacity));
        }
    }

    public string ProgressText =>
        $"Открыт уровень: {UnlockedLevel} из 3"; //

    public double Level2Opacity =>
        UnlockedLevel >= 2 ? 1.0 : 0.4;

    public double Level3Opacity =>
        UnlockedLevel >= 3 ? 1.0 : 0.4;

    public ReactiveCommand<Unit, int> PlayCommand { get; }

    public ReactiveCommand<Unit, int> Level1Command { get; }

    public ReactiveCommand<Unit, int> Level2Command { get; }

    public ReactiveCommand<Unit, int> Level3Command { get; }

    public ReactiveCommand<Unit, bool> ControlsCommand { get; }

    public ReactiveCommand<Unit, bool> ExitCommand { get; }

    public event EventHandler<string>? ProgressSaveFailed;

    public MainWindowViewModel()
    {
        LoadProgress();

        PlayCommand = ReactiveCommand.Create(
            () => UnlockedLevel);

        Level1Command = ReactiveCommand.Create(
            () => 1);

        var canOpenLevel2 = this.WhenAnyValue(
            x => x.UnlockedLevel,
            level => level >= 2);

        var canOpenLevel3 = this.WhenAnyValue(
            x => x.UnlockedLevel,
            level => level >= 3);

        Level2Command = ReactiveCommand.Create(
            () => 2,
            canOpenLevel2);

        Level3Command = ReactiveCommand.Create(
            () => 3,
            canOpenLevel3);

        ControlsCommand = ReactiveCommand.Create(
            () => true);

        ExitCommand = ReactiveCommand.Create(
            () => true);
    }

    private void LoadProgress()
    {
        try
        {
            if (!File.Exists(ProgressFile))
            {
                UnlockedLevel = 1;
                return;
            }

            string json = File.ReadAllText(ProgressFile);

            ProgressData? data =
                JsonSerializer.Deserialize<ProgressData>(json);

            UnlockedLevel = Math.Clamp(
                data?.UnlockedLevel ?? 1,
                1,
                3);
        }
        catch
        {
            UnlockedLevel = 1;
        }
    }

    private void SaveProgress()
    {
        try
        {
            Directory.CreateDirectory(_progressDirectory);

            ProgressData data = new()
            {
                UnlockedLevel = UnlockedLevel
            };

            string json = JsonSerializer.Serialize(data);

            File.WriteAllText(ProgressFile, json);
        }
        catch (Exception ex)
        {
            ProgressSaveFailed?.Invoke(this, ex.Message);
        }
    }

    public void UnlockNextLevel(int completedLevel)
    {
        int newUnlockedLevel = Math.Min(
            3,
            completedLevel + 1);

        if (newUnlockedLevel > UnlockedLevel)
        {
            UnlockedLevel = newUnlockedLevel;

            SaveProgress();
        }
    }

    private class ProgressData
    {
        public int UnlockedLevel { get; set; } = 1;
    }
}
