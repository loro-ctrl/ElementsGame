
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows;
using ElementsGame.Models;

namespace ElementsGame.Services;

public class PlayerRenderer
{
    private readonly Rectangle _fireShape;
    private readonly Rectangle _waterShape;

    private readonly List<Polygon> _crystalShapes = new();

    private readonly TextBlock _fireCounter;
    private readonly TextBlock _waterCounter;

    public PlayerRenderer(Canvas canvas, GameMap map)
    {
        // Персонаж Огня
        _fireShape = CreateShape(
            Color.FromRgb(255, 95, 55));

        // Персонаж Воды
        _waterShape = CreateShape(
            Color.FromRgb(65, 165, 255));

        // Создаём изображения кристаллов
        foreach (Crystal crystal in map.Crystals)
        {
            Polygon shape = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(8, 0),
                    new Point(16, 8),
                    new Point(8, 16),
                    new Point(0, 8)
                },
                Fill = new SolidColorBrush(
                    crystal.Type == CrystalType.Fire
                        ? Color.FromRgb(255, 65, 65)
                        : Color.FromRgb(65, 190, 255)),
                Stroke = Brushes.White,
                StrokeThickness = 1
            };

            _crystalShapes.Add(shape);
            canvas.Children.Add(shape);
        }

        // Счётчик Огня
        _fireCounter = new TextBlock
        {
            Text = "Огонь: 0",
            Foreground = Brushes.OrangeRed,
            FontSize = 16,
            FontWeight = FontWeights.Bold
        };

        // Счётчик Воды
        _waterCounter = new TextBlock
        {
            Text = "Вода: 0",
            Foreground = Brushes.DeepSkyBlue,
            FontSize = 16,
            FontWeight = FontWeights.Bold
        };

        canvas.Children.Add(_fireCounter);
        canvas.Children.Add(_waterCounter);

        Canvas.SetLeft(_fireCounter, 12);
        Canvas.SetTop(_fireCounter, 10);

        Canvas.SetLeft(_waterCounter, 130);
        Canvas.SetTop(_waterCounter, 10);

        // Персонажей добавляем поверх кристаллов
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

    public void Update(
        Player firePlayer,
        Player waterPlayer,
        IReadOnlyList<Crystal> crystals,
        int fireCount,
        int waterCount)
    {
        // Обновляем позиции персонажей
        Canvas.SetLeft(_fireShape, firePlayer.X);
        Canvas.SetTop(_fireShape, firePlayer.Y);

        Canvas.SetLeft(_waterShape, waterPlayer.X);
        Canvas.SetTop(_waterShape, waterPlayer.Y);

        // Обновляем видимость кристаллов
        for (int i = 0; i < crystals.Count; i++)
        {
            Crystal crystal = crystals[i];
            Polygon shape = _crystalShapes[i];

            shape.Visibility = crystal.IsCollected
                ? Visibility.Hidden
                : Visibility.Visible;

            Canvas.SetLeft(shape, crystal.X);
            Canvas.SetTop(shape, crystal.Y);
        }

        // Обновляем счётчики
        _fireCounter.Text = $"Огонь: {fireCount}";
        _waterCounter.Text = $"Вода: {waterCount}";
    }
}
