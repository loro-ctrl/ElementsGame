
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using ElementsGame.Models;

namespace ElementsGame.Services;

public class PlayerRenderer
{
    private readonly Rectangle _fireShape;
    private readonly Rectangle _waterShape;

    public PlayerRenderer(Canvas canvas)
    {
        _fireShape = CreateShape(
            Color.FromRgb(255, 95, 55));

        _waterShape = CreateShape(
            Color.FromRgb(65, 165, 255));

        canvas.Children.Add(_fireShape);
        canvas.Children.Add(_waterShape);
    }

    private Rectangle CreateShape(Color color)
    {
        return new Rectangle
        {
            Width = 24,
            Height = 28,
            Fill = new SolidColorBrush(color),
            Stroke = Brushes.White,
            StrokeThickness = 1
        };
    }

    public void Update(Player firePlayer, Player waterPlayer)
    {
        Canvas.SetLeft(_fireShape, firePlayer.X);
        Canvas.SetTop(_fireShape, firePlayer.Y);

        Canvas.SetLeft(_waterShape, waterPlayer.X);
        Canvas.SetTop(_waterShape, waterPlayer.Y);
    }
}
