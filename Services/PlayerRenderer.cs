
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ElementsGame.Models;

namespace ElementsGame.Services;

public class PlayerRenderer
{
    private readonly Image _fireShape;
    private readonly Image _waterShape;

    private readonly ImageSource[] _fireIdle;
    private readonly ImageSource[] _fireRun;
    private readonly ImageSource[] _fireJumpUp;
    private readonly ImageSource[] _fireJumpDown;

    private readonly ImageSource[] _waterIdle;
    private readonly ImageSource[] _waterWalk;
    private readonly ImageSource[] _waterJumpUp;
    private readonly ImageSource[] _waterJumpDown;

    private readonly ImageSource _fireCrystalImage;
    private readonly ImageSource _waterCrystalImage;

    private readonly ImageSource _lockedDoorImage;
    private readonly ImageSource _closedDoorImage;
    private readonly ImageSource _openDoorImage;

    private bool _fireFacingLeft;
    private bool _waterFacingLeft;

    private readonly List<Image> _crystalShapes = new();
    private readonly List<Image> _doorShapes = new();

    private readonly TextBlock _fireCounter;
    private readonly TextBlock _waterCounter;
    private readonly TextBlock _statusText;
    private readonly TextBlock _completionText;

    private const double SpriteWidth = 300;
    private const double SpriteHeight = 300;

    private const double CrystalWidth = 32;
    private const double CrystalHeight = 32;

    private const double DoorVisualWidth = 48;
    private const double DoorVisualHeight = 64;

    public PlayerRenderer(Canvas canvas, GameMap map)
    {
        // Загружаем анимации Огня
        _fireIdle = LoadFrames(
            "characters/fire/01_idle", "idle", 8);

        _fireRun = LoadFrames(
            "characters/fire/02_run", "run", 8);

        _fireJumpUp = LoadFrames(
            "characters/fire/03_jump_up", "jump_up", 3);

        _fireJumpDown = LoadFrames(
            "characters/fire/03_jump_down", "jump_down", 3);

        // Загружаем анимации Воды
        _waterIdle = LoadFrames(
            "characters/water/01_idle", "idle", 8);

        _waterWalk = LoadFrames(
            "characters/water/02_walk", "walk", 10);

        _waterJumpUp = LoadFrames(
            "characters/water/04_j_up", "j_up", 3);

        _waterJumpDown = LoadFrames(
            "characters/water/05_j_down", "j_down", 3);

        // Загружаем текстуры кристаллов
        _fireCrystalImage = SpriteLoader.Load(
            "collectibles/gem_red.png");

        _waterCrystalImage = SpriteLoader.Load(
            "collectibles/gem_green.png");

        // Загружаем текстуры дверей
        _lockedDoorImage = SpriteLoader.Load(
            "doors/door_locked.png");

        _closedDoorImage = SpriteLoader.Load(
            "doors/door_closed.png");

        _openDoorImage = SpriteLoader.Load(
            "doors/door_open.png");

        // Создаём изображения персонажей
        _fireShape = CreateSprite(SpriteWidth, SpriteHeight);
        _waterShape = CreateSprite(SpriteWidth, SpriteHeight);

        canvas.Children.Add(_fireShape);
        canvas.Children.Add(_waterShape);

        // Создаём двери
        foreach (Door door in map.Doors)
        {
            Image doorShape = CreateSprite(
                DoorVisualWidth,
                DoorVisualHeight);

            doorShape.Source = _lockedDoorImage;

            _doorShapes.Add(doorShape);
            canvas.Children.Add(doorShape);

            Canvas.SetLeft(
                doorShape,
                door.X - (DoorVisualWidth - Door.Width) / 2);

            Canvas.SetTop(
                doorShape,
                door.Y - (DoorVisualHeight - Door.Height));
        }

        // Создаём кристаллы
        foreach (Crystal crystal in map.Crystals)
        {
            Image crystalShape = CreateSprite(
                CrystalWidth,
                CrystalHeight);

            crystalShape.Source =
                crystal.Type == CrystalType.Fire
                    ? _fireCrystalImage
                    : _waterCrystalImage;

            _crystalShapes.Add(crystalShape);
            canvas.Children.Add(crystalShape);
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
    }

    private static ImageSource[] LoadFrames(
        string folder,
        string prefix,
        int count)
    {
        ImageSource[] frames = new ImageSource[count];

        for (int i = 0; i < count; i++)
        {
            string path = $"{folder}/{prefix}_{i + 1}.png";
            frames[i] = SpriteLoader.Load(path);
        }

        return frames;
    }

    private static Image CreateSprite(
        double width,
        double height)
    {
        Image image = new Image
        {
            Width = width,
            Height = height,
            Stretch = Stretch.Uniform,
            RenderTransformOrigin = new Point(0.5, 0.5),
            RenderTransform = new ScaleTransform(1, 1)
        };

        RenderOptions.SetBitmapScalingMode(
            image,
            BitmapScalingMode.NearestNeighbor);

        return image;
    }

    private static ImageSource GetFrame(
        ImageSource[] frames,
        int frameDuration)
    {
        long frameNumber =
            Environment.TickCount64 / frameDuration;

        int index = (int)(frameNumber % frames.Length);

        return frames[index];
    }

    private void UpdateSprite(
        Image image,
        Player player,
        ImageSource[] idle,
        ImageSource[] movement,
        ImageSource[] jumpUp,
        ImageSource[] jumpDown,
        ref bool facingLeft)
    {
        // Запоминаем направление движения
        if (player.VelocityX < -1)
            facingLeft = true;
        else if (player.VelocityX > 1)
            facingLeft = false;

        // Выбираем нужную анимацию
        ImageSource currentFrame;

        if (!player.IsOnGround)
        {
            if (player.VelocityY < 0)
                currentFrame = GetFrame(jumpUp, 150);
            else
                currentFrame = GetFrame(jumpDown, 150);
        }
        else if (Math.Abs(player.VelocityX) > 1)
        {
            currentFrame = GetFrame(movement, 100);
        }
        else
        {
            currentFrame = GetFrame(idle, 200);
        }

        image.Source = currentFrame;

        // Отражаем персонажа при движении влево
        image.RenderTransform = new ScaleTransform(
            facingLeft ? -1 : 1,
            1);

        // Сохраняем индивидуальную калибровку персонажей
        Canvas.SetLeft(
            image,
            player.X - (SpriteWidth - 24) / 2);

        Canvas.SetTop(
            image,
            player.Y - (SpriteHeight - 28) + 80);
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
        // Анимация персонажа Огня
        UpdateSprite(
            _fireShape,
            firePlayer,
            _fireIdle,
            _fireRun,
            _fireJumpUp,
            _fireJumpDown,
            ref _fireFacingLeft);

        // Анимация персонажа Воды
        UpdateSprite(
            _waterShape,
            waterPlayer,
            _waterIdle,
            _waterWalk,
            _waterJumpUp,
            _waterJumpDown,
            ref _waterFacingLeft);

        // Кристаллы
        for (int i = 0; i < crystals.Count; i++)
        {
            Crystal crystal = crystals[i];
            Image shape = _crystalShapes[i];

            shape.Visibility = crystal.IsCollected
                ? Visibility.Hidden
                : Visibility.Visible;

            Canvas.SetLeft(
                shape,
                crystal.X - (CrystalWidth - Crystal.Size) / 2);

            Canvas.SetTop(
                shape,
                crystal.Y - (CrystalHeight - Crystal.Size) / 2);
        }

        // Двери
        for (int i = 0; i < doors.Count; i++)
        {
            Door door = doors[i];
            Image shape = _doorShapes[i];

            if (door.IsReached)
            {
                shape.Source = _openDoorImage;
            }
            else if (allCrystalsCollected)
            {
                shape.Source = _closedDoorImage;
            }
            else
            {
                shape.Source = _lockedDoorImage;
            }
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
