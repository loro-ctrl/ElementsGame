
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
    private readonly ImageSource[] _waterRun;
    private readonly ImageSource[] _waterJumpUp;
    private readonly ImageSource[] _waterJumpDown;

    private readonly ImageSource _fireCrystalImage;
    private readonly ImageSource _waterCrystalImage;

    private readonly ImageSource _lockedDoorImage;
    private readonly ImageSource _closedDoorImage;
    private readonly ImageSource _openDoorImage;

    private readonly ImageSource _heartImage;

    private readonly List<Image> _fireHearts = new();
    private readonly List<Image> _waterHearts = new();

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

    private const int MaxLives = 3;
    private const double HeartSize = 20;
    private const double HeartSpacing = 23;

    private double _animationTime;

    public PlayerRenderer(Canvas canvas, GameMap map)
    {
        _fireIdle = LoadFrames("characters/fire/01_idle", "idle_", 8);
        _fireRun = LoadFrames("characters/fire/02_run", "run_", 8);
        _fireJumpUp = LoadFrames("characters/fire/03_jump_up", "jump_up_", 3);
        _fireJumpDown = LoadFrames("characters/fire/03_jump_down", "jump_down_", 3);

        _waterIdle = LoadFrames("characters/water/01_idle", "idle_", 8);
        _waterRun = LoadFrames("characters/water/02_walk", "walk_", 10);
        _waterJumpUp = LoadFrames("characters/water/04_j_up", "j_up_", 3);
        _waterJumpDown = LoadFrames("characters/water/05_j_down", "j_down_", 3);

        _fireCrystalImage = SpriteLoader.Load("collectibles/gem_red.png");
        _waterCrystalImage = SpriteLoader.Load("collectibles/gem_green.png");

        _lockedDoorImage = SpriteLoader.Load("doors/door_locked.png");
        _closedDoorImage = SpriteLoader.Load("doors/door_closed.png");
        _openDoorImage = SpriteLoader.Load("doors/door_open.png");

        _heartImage = SpriteLoader.Load("collectibles/heart.png");

        _fireShape = CreateSprite(SpriteWidth, SpriteHeight);
        _waterShape = CreateSprite(SpriteWidth, SpriteHeight);

        _fireCounter = new TextBlock
        {
            FontSize = 16,
            FontWeight = FontWeights.Bold,
            Foreground = Brushes.OrangeRed
        };

        _waterCounter = new TextBlock
        {
            FontSize = 16,
            FontWeight = FontWeights.Bold,
            Foreground = Brushes.DeepSkyBlue
        };

        _statusText = new TextBlock
        {
            FontSize = 16,
            FontWeight = FontWeights.Bold,
            Foreground = Brushes.White
        };

        _completionText = new TextBlock
        {
            Text = "LEVEL COMPLETED!",
            FontSize = 32,
            FontWeight = FontWeights.Bold,
            Foreground = Brushes.Gold,
            Visibility = Visibility.Collapsed
        };

        canvas.Children.Add(_fireCounter);
        canvas.Children.Add(_waterCounter);
        canvas.Children.Add(_statusText);
        canvas.Children.Add(_completionText);

        Canvas.SetLeft(_fireCounter, 15);
        Canvas.SetTop(_fireCounter, 10);

        Canvas.SetLeft(_waterCounter, 15);
        Canvas.SetTop(_waterCounter, 35);

        Canvas.SetLeft(_statusText, 15);
        Canvas.SetTop(_statusText, 65);

        Canvas.SetLeft(_completionText, 250);
        Canvas.SetTop(_completionText, 200);

        // Создаём по три сердечка для каждого персонажа
        for (int i = 0; i < MaxLives; i++)
        {
            Image fireHeart = CreateSprite(HeartSize, HeartSize);
            Image waterHeart = CreateSprite(HeartSize, HeartSize);

            fireHeart.Source = _heartImage;
            waterHeart.Source = _heartImage;

            // Различаем героев оттенком сердечек
            fireHeart.Opacity = 1.0;
            waterHeart.Opacity = 0.75;

            _fireHearts.Add(fireHeart);
            _waterHearts.Add(waterHeart);

            canvas.Children.Add(fireHeart);
            canvas.Children.Add(waterHeart);

            Canvas.SetLeft(
                fireHeart,
                150 + i * HeartSpacing);

            Canvas.SetTop(fireHeart, 8);

            Canvas.SetLeft(
                waterHeart,
                150 + i * HeartSpacing);

            Canvas.SetTop(waterHeart, 33);
        }

        foreach (Door door in map.Doors)
        {
            Image doorShape = CreateSprite(
                DoorVisualWidth,
                DoorVisualHeight);

            _doorShapes.Add(doorShape);
            canvas.Children.Add(doorShape);
        }

        foreach (Crystal crystal in map.Crystals)
        {
            Image crystalShape = CreateSprite(
                CrystalWidth,
                CrystalHeight);

            _crystalShapes.Add(crystalShape);
            canvas.Children.Add(crystalShape);
        }

        canvas.Children.Add(_fireShape);
        canvas.Children.Add(_waterShape);

        Panel.SetZIndex(_fireShape, 10);
        Panel.SetZIndex(_waterShape, 10);

        Panel.SetZIndex(_fireCounter, 20);
        Panel.SetZIndex(_waterCounter, 20);
        Panel.SetZIndex(_statusText, 20);
        Panel.SetZIndex(_completionText, 20);
    }

    private static ImageSource[] LoadFrames(
        string folder,
        string prefix,
        int count)
    {
        ImageSource[] frames = new ImageSource[count];

        for (int i = 0; i < count; i++)
        {
            frames[i] = SpriteLoader.Load(
                $"{folder}/{prefix}{i + 1}.png");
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
            SnapsToDevicePixels = true
        };

        RenderOptions.SetBitmapScalingMode(
            image,
            BitmapScalingMode.NearestNeighbor);

        return image;
    }

    public void Update(
        Player firePlayer,
        Player waterPlayer,
        IReadOnlyList<Crystal> crystals,
        int fireCount,
        int waterCount,
        IReadOnlyList<Door> doors,
        bool allCrystalsCollected,
        bool gameCompleted,
        int fireLives,
        int waterLives)
    {
        _animationTime += 0.016;

        UpdatePlayer(
            _fireShape,
            firePlayer,
            _fireIdle,
            _fireRun,
            _fireJumpUp,
            _fireJumpDown);

        UpdatePlayer(
            _waterShape,
            waterPlayer,
            _waterIdle,
            _waterRun,
            _waterJumpUp,
            _waterJumpDown);

        UpdateCrystals(crystals);
        UpdateDoors(doors, allCrystalsCollected);

        UpdateHearts(_fireHearts, fireLives);
        UpdateHearts(_waterHearts, waterLives);

        _fireCounter.Text = $"Fire crystals: {fireCount}";
        _waterCounter.Text = $"Water crystals: {waterCount}";

        _statusText.Text = allCrystalsCollected
            ? "Both players: reach your doors!"
            : "Collect all crystals!";

        _completionText.Visibility = gameCompleted
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private static void UpdateHearts(
        List<Image> hearts,
        int lives)
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            hearts[i].Visibility = i < lives
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
    }

    private void UpdatePlayer(
        Image image,
        Player player,
        ImageSource[] idle,
        ImageSource[] run,
        ImageSource[] jumpUp,
        ImageSource[] jumpDown)
    {
        ImageSource[] frames;

        if (!player.IsOnGround)
        {
            frames = player.VelocityY < 0
                ? jumpUp
                : jumpDown;
        }
        else if (Math.Abs(player.VelocityX) > 1)
        {
            frames = run;
        }
        else
        {
            frames = idle;
        }

        int frameIndex =
            (int)(_animationTime * 10) % frames.Length;

        image.Source = frames[frameIndex];

        image.RenderTransformOrigin = new Point(0.5, 0.5);

        image.RenderTransform = new ScaleTransform(
            player.VelocityX < -1 ? -1 : 1,
            1);

        Canvas.SetLeft(
            image,
            player.X - (SpriteWidth - 24) / 2);

        Canvas.SetTop(
            image,
            player.Y - (SpriteHeight - 28) + 80);
    }

    private void UpdateCrystals(
        IReadOnlyList<Crystal> crystals)
    {
        for (int i = 0; i < crystals.Count; i++)
        {
            Crystal crystal = crystals[i];
            Image shape = _crystalShapes[i];

            shape.Source = crystal.Type == CrystalType.Fire
                ? _fireCrystalImage
                : _waterCrystalImage;

            shape.Visibility = crystal.IsCollected
                ? Visibility.Collapsed
                : Visibility.Visible;

            Canvas.SetLeft(
                shape,
                crystal.X - (CrystalWidth - Crystal.Size) / 2);

            Canvas.SetTop(
                shape,
                crystal.Y - (CrystalHeight - Crystal.Size) / 2);
        }
    }

    private void UpdateDoors(
        IReadOnlyList<Door> doors,
        bool allCrystalsCollected)
    {
        for (int i = 0; i < doors.Count; i++)
        {
            Door door = doors[i];
            Image shape = _doorShapes[i];

            if (door.IsReached)
                shape.Source = _openDoorImage;
            else if (allCrystalsCollected)
                shape.Source = _closedDoorImage;
            else
                shape.Source = _lockedDoorImage;

            Canvas.SetLeft(
                shape,
                door.X - (DoorVisualWidth - Door.Width) / 2);

            Canvas.SetTop(
                shape,
                door.Y - (DoorVisualHeight - Door.Height) + 2);
        }
    }
}
