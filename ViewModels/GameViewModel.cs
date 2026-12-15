
using ReactiveUI;

namespace ElementsGame.ViewModels;

public class GameViewModel : ReactiveObject
{
    private string _levelName = "Уровень 1";

    public string LevelName
    {
        get => _levelName;
        set => this.RaiseAndSetIfChanged(ref _levelName, value);
    }
}
