
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using ElementsGame.Models;

namespace ElementsGame.Services;

public class PlayerRenderer
{
    private readonly Rectangle _fireShape;
    private readonly Rectangle _waterShape;

    private readonly List<Polygon> _crystalShapes = new();
    private readonly List<Rectangle> _doorShapes = new();

    private readonly TextBlock _fireCounter;
    private readonly TextBlock _waterCounter;
    private readonly TextBlock _statusText;
    private readonly TextBlock _completionText;

    public PlayerRenderer(Canvas canvas, GameMap map)
    {
        // Создаём двери
        foreach (Door door in map.Doors)
        {
            Color doorColor = door.Type == CrystalType.Fire
                ? Color.FromRgb(255, 75, 55)
                : Color.FromRgb(65, 165, 255);

            Rectangle doorShape = new Rectangle
            {
                Width = Door.Width,
                Height = Door.Height,
                Fill = new SolidColorBrush(
                    Color.FromArgb(100, 40, 40, 40)),
                Stroke = new SolidColorBrush(doorColor),
                StrokeThickness = 3
            };

            _doorShapes.Add(doorShape);

            canvas.Children.Add(doorShape);

            Canvas.SetLeft(doorShape, door.X);
            Canvas.SetTop(doorShape, door.Y);
        }

        // Создаём кристаллы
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

        // Статус сбора кристаллов
        _statusText = new TextBlock
        {
            Text = "Соберите все кристаллы!",
            Foreground = Brushes.White,
            FontSize = 14,
            FontWeight = FontWeights.Bold
        };

        // Сообщение о победе
        _completionText = new TextBlock
        {
            Text = "УРОВЕНЬ ПРОЙДЕН!",
            Foreground = Brushes.White,
            Background = new SolidColorBrush(
                Color.FromArgb(230, 20, 25, 35)),
            FontSize = 24,
            FontWeight = FontWeights.Bold,
            Padding = new Thickness(15),
            Visibility = Visibility.Hidden
        };

        canvas.Children.Add(_fireCounter);
        canvas.Children.Add(_waterCounter);
        canvas.Children.Add(_statusText);
        canvas.Children.Add(_completionText);

        Canvas.SetLeft(_fireCounter, 12);
        Canvas.SetTop(_fireCounter, 10);

        Canvas.SetLeft(_waterCounter, 130);
        Canvas.SetTop(_waterCounter, 10);

        Canvas.SetLeft(_statusText, 280);
        Canvas.SetTop(_statusText, 12);

        Canvas.SetLeft(_completionText, 250);
        Canvas.SetTop(_completionText, 200);

        // Персонажи поверх остальных объектов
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

    public void Update(
        Player firePlayer,
        Player waterPlayer,
        IReadOnlyList<Crystal> crystals,
        int fireCount,
        int waterCount,
        IReadOnlyList<Door> doors,
        bool allCrystalsCollected,
        bool gameCompleted)
    {
        // Персонажи
        Canvas.SetLeft(_fireShape, firePlayer.X);
        Canvas.SetTop(_fireShape, firePlayer.Y);

        Canvas.SetLeft(_waterShape, waterPlayer.X);
        Canvas.SetTop(_waterShape, waterPlayer.Y);

        // Кристаллы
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

        // Двери
        for (int i = 0; i < doors.Count; i++)
        {
            Door door = doors[i];
            Rectangle shape = _doorShapes[i];

            Color doorColor = door.Type == CrystalType.Fire
                ? Color.FromRgb(255, 75, 55)
                : Color.FromRgb(65, 165, 255);

            shape.Fill = new SolidColorBrush(
                allCrystalsCollected
                    ? Color.FromArgb(180, 40, 40, 40)
                    : Color.FromArgb(100, 20, 20, 20));

            shape.Stroke = new SolidColorBrush(
                door.IsReached
                    ? Colors.LimeGreen
                    : doorColor);
        }

        // Счётчики
        _fireCounter.Text = $"Огонь: {fireCount}";
        _waterCounter.Text = $"Вода: {waterCount}";

        _statusText.Text = allCrystalsCollected
            ? "Кристаллы собраны! Идите к дверям!"
            : $"Соберите все кристаллы: {fireCount + waterCount}/{crystals.Count}";

        // Победа
        _completionText.Visibility = gameCompleted
            ? Visibility.Visible
            : Visibility.Hidden;
    }
}
