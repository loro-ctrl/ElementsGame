
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using ElementsGame.Models;

namespace ElementsGame.Services;

public class PlayerRenderer
{
    private readonly Image _fireShape;
    private readonly Image _waterShape;

    private readonly Rectangle _fireHitbox;
    private readonly Rectangle _waterHitbox;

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
    private readonly List<Image> _platformShapes = new();
    private readonly List<TextBlock> _doorIcons = new();

    private readonly TextBlock _fireCounter;
    private readonly TextBlock _waterCounter;
    private readonly TextBlock _statusText;
    private readonly TextBlock _completionText;

    private readonly ImageSource _platformLeft;
    private readonly ImageSource _platformMid;
    private readonly ImageSource _platformRight;

    private const double SourceWidth = 288;
    private const double SourceHeight = 128;

    private const double VisibleLeft = 100;
    private const double VisibleTop = 83;
    private const double VisibleWidth = 60;
    private const double VisibleHeight = 44;

    private const double CharacterHeight = 32;
    private const double SpriteScale = CharacterHeight / VisibleHeight;

    private const double SpriteWidth = SourceWidth * SpriteScale;
    private const double SpriteHeight = SourceHeight * SpriteScale;

    private const double CrystalWidth = 32;
    private const double CrystalHeight = 32;

    private const double DoorVisualWidth = 48;
    private const double DoorVisualHeight = 64;

    private const int MaxLives = 3;
    private const double HeartSize = 20;
    private const double HeartSpacing = 23;

    private const double HudOffsetX = 240;

    private double _animationTime;

    public PlayerRenderer(Canvas worldCanvas, Canvas hudCanvas, GameMap map)
    {
        _fireIdle = LoadFrames(
            "characters/fire/01_idle", "idle_", 8);

        _fireRun = LoadFrames(
            "characters/fire/02_run", "run_", 8);

        _fireJumpUp = LoadFrames(
            "characters/fire/03_jump_up", "jump_up_", 3);

        _fireJumpDown = LoadFrames(
            "characters/fire/03_jump_down", "jump_down_", 3);

        _waterIdle = LoadFrames(
            "characters/water/01_idle", "idle_", 8);

        _waterRun = LoadFrames(
            "characters/water/02_walk", "walk_", 10);

        _waterJumpUp = LoadFrames(
            "characters/water/04_j_up", "j_up_", 3);

        _waterJumpDown = LoadFrames(
            "characters/water/05_j_down", "j_down_", 3);

        _fireCrystalImage =
            SpriteLoader.Load("collectibles/gem_red.png");

        _waterCrystalImage =
            SpriteLoader.Load("collectibles/gem_green.png");

        _lockedDoorImage =
            SpriteLoader.Load("doors/door_locked.png");

        _closedDoorImage =
            SpriteLoader.Load("doors/door_closed.png");

        _openDoorImage =
            SpriteLoader.Load("doors/door_open.png");

        _heartImage =
            SpriteLoader.Load("collectibles/heart.png");

        _platformLeft =
            SpriteLoader.Load("moving_platform/metal_left.png");

        _platformMid =
            SpriteLoader.Load("moving_platform/metal_mid.png");

        _platformRight =
            SpriteLoader.Load("moving_platform/metal_right.png");

        _fireShape = CreateSprite(SpriteWidth, SpriteHeight);
        _waterShape = CreateSprite(SpriteWidth, SpriteHeight);

        // ФИЗИЧЕСКИЕ ХИТБОКСЫ

        _fireHitbox = CreateHitbox(
            Brushes.Transparent,
            Brushes.Red);

        _waterHitbox = CreateHitbox(
            Brushes.Transparent,
            Brushes.DeepSkyBlue);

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

        hudCanvas.Children.Add(_fireCounter);
        hudCanvas.Children.Add(_waterCounter);
        hudCanvas.Children.Add(_statusText);
        hudCanvas.Children.Add(_completionText);

        Canvas.SetLeft(_fireCounter, 15 - HudOffsetX);
        Canvas.SetTop(_fireCounter, 10);

        Canvas.SetLeft(_waterCounter, 15 - HudOffsetX);
        Canvas.SetTop(_waterCounter, 35);

        Canvas.SetLeft(_statusText, 15 - HudOffsetX);
        Canvas.SetTop(_statusText, 65);

        Canvas.SetLeft(_completionText, 250);
        Canvas.SetTop(_completionText, 200);

        // СЕРДЦА ЖИЗНЕЙ

        for (int i = 0; i < MaxLives; i++)
        {
            Image fireHeart = CreateSprite(HeartSize, HeartSize);
            Image waterHeart = CreateSprite(HeartSize, HeartSize);

            fireHeart.Source = _heartImage;
            waterHeart.Source = _heartImage;

            fireHeart.Opacity = 1.0;
            waterHeart.Opacity = 0.75;

            _fireHearts.Add(fireHeart);
            _waterHearts.Add(waterHeart);

            hudCanvas.Children.Add(fireHeart);
            hudCanvas.Children.Add(waterHeart);

            Canvas.SetLeft(
                fireHeart,
                150 + i * HeartSpacing - HudOffsetX);

            Canvas.SetTop(fireHeart, 8);

            Canvas.SetLeft(
                waterHeart,
                150 + i * HeartSpacing - HudOffsetX);

            Canvas.SetTop(waterHeart, 33);
        }

        // ДВЕРИ

        foreach (Door door in map.Doors)
        {
            Image doorShape =
                CreateSprite(DoorVisualWidth, DoorVisualHeight);

            _doorShapes.Add(doorShape);
            worldCanvas.Children.Add(doorShape);

            TextBlock icon = new TextBlock
            {
                FontSize = 22,
                FontWeight = FontWeights.Bold,

                Text = door.Type == CrystalType.Fire
                    ? "♂"
                    : "♀",

                Foreground = door.Type == CrystalType.Fire
                    ? new SolidColorBrush(Color.FromRgb(255, 90, 60))
                    : new SolidColorBrush(Color.FromRgb(80, 180, 255)),

                Effect = new DropShadowEffect
                {
                    Color = Colors.Black,
                    BlurRadius = 3,
                    ShadowDepth = 1,
                    Opacity = 0.7
                }
            };

            _doorIcons.Add(icon);
            worldCanvas.Children.Add(icon);

            Panel.SetZIndex(icon, 15);
        }

        // КРИСТАЛЛЫ

        foreach (Crystal crystal in map.Crystals)
        {
            Image crystalShape =
                CreateSprite(CrystalWidth, CrystalHeight);

            _crystalShapes.Add(crystalShape);
            worldCanvas.Children.Add(crystalShape);
        }

        // ДВИЖУЩИЕСЯ ПЛАТФОРМЫ

        foreach (MovingPlatform platform in map.MovingPlatforms)
        {
            int tileCount = Math.Max(
                1,
                (int)Math.Ceiling(
                    platform.Width / GameMap.TileSize));

            for (int t = 0; t < tileCount; t++)
            {
                double tileWidth = Math.Min(
                    GameMap.TileSize,
                    platform.Width - t * GameMap.TileSize);

                Image tile = CreateSprite(
                    tileWidth,
                    GameMap.TileSize);

                tile.Stretch = Stretch.Fill;

                if (t == 0)
                    tile.Source = _platformLeft;
                else if (t == tileCount - 1)
                    tile.Source = _platformRight;
                else
                    tile.Source = _platformMid;

                _platformShapes.Add(tile);
                worldCanvas.Children.Add(tile);

                Panel.SetZIndex(tile, 5);
            }
        }

        // ПЕРСОНАЖИ

        worldCanvas.Children.Add(_fireShape);
        worldCanvas.Children.Add(_waterShape);

        Panel.SetZIndex(_fireShape, 10);
        Panel.SetZIndex(_waterShape, 10);

        // ХИТБОКСЫ ПОВЕРХ ПЕРСОНАЖЕЙ

        worldCanvas.Children.Add(_fireHitbox);
        worldCanvas.Children.Add(_waterHitbox);

        Panel.SetZIndex(_fireHitbox, 30);
        Panel.SetZIndex(_waterHitbox, 30);

        // HUD ПОВЕРХ ИГРОВОГО МИРА

        Panel.SetZIndex(_fireCounter, 20);
        Panel.SetZIndex(_waterCounter, 20);
        Panel.SetZIndex(_statusText, 20);
        Panel.SetZIndex(_completionText, 20);
    }

    private static Rectangle CreateHitbox(
        Brush fill,
        Brush stroke)
    {
        return new Rectangle
        {
            Fill = fill,
            Stroke = stroke,
            StrokeThickness = 1.5,
            IsHitTestVisible = false,
            SnapsToDevicePixels = true
        };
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
        int waterLives,
        IReadOnlyList<MovingPlatform> movingPlatforms)
    {
        _animationTime += 0.016;

        UpdatePlayer(
            _fireShape,
            _fireHitbox,
            firePlayer,
            _fireIdle,
            _fireRun,
            _fireJumpUp,
            _fireJumpDown);

        UpdatePlayer(
            _waterShape,
            _waterHitbox,
            waterPlayer,
            _waterIdle,
            _waterRun,
            _waterJumpUp,
            _waterJumpDown);

        UpdateCrystals(crystals);
        UpdateDoors(doors, allCrystalsCollected);
        UpdateMovingPlatforms(movingPlatforms);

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
        Rectangle hitbox,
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

        double visibleCenterX =
            (VisibleLeft + VisibleWidth / 2) * SpriteScale;

        double visibleBottomY =
            (VisibleTop + VisibleHeight) * SpriteScale;

        Canvas.SetLeft(
            image,
            player.X + player.Width / 2 - visibleCenterX);

        Canvas.SetTop(
            image,
            player.Y + player.Height - visibleBottomY);

        // ОТОБРАЖЕНИЕ НАСТОЯЩЕГО ФИЗИЧЕСКОГО ХИТБОКСА

/*      hitbox.Width = player.Width;
        hitbox.Height = player.Height;

        Canvas.SetLeft(hitbox, player.X);
        Canvas.SetTop(hitbox, player.Y);
*/    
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

            double doorLeft =
                door.X - (DoorVisualWidth - Door.Width) / 2;

            double doorTop =
                door.Y - (DoorVisualHeight - Door.Height) + 2;

            Canvas.SetLeft(shape, doorLeft);
            Canvas.SetTop(shape, doorTop);

            if (i < _doorIcons.Count)
            {
                TextBlock icon = _doorIcons[i];

                Canvas.SetLeft(
                    icon,
                    doorLeft + DoorVisualWidth / 2 - 8);

                Canvas.SetTop(
                    icon,
                    doorTop - 26);
            }
        }
    }

    private void UpdateMovingPlatforms(
        IReadOnlyList<MovingPlatform> platforms)
    {
        int shapeIndex = 0;

        foreach (MovingPlatform platform in platforms)
        {
            int tileCount = Math.Max(
                1,
                (int)Math.Ceiling(
                    platform.Width / GameMap.TileSize));

            for (int t = 0; t < tileCount; t++)
            {
                if (shapeIndex >= _platformShapes.Count)
                    break;

                Image tile = _platformShapes[shapeIndex];

                double tileWidth = Math.Min(
                    GameMap.TileSize,
                    platform.Width - t * GameMap.TileSize);

                tile.Width = tileWidth;

                Canvas.SetLeft(
                    tile,
                    platform.X + t * GameMap.TileSize);

                Canvas.SetTop(tile, platform.Y);

                shapeIndex++;
            }
        }
    }
}
