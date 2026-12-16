using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using ElementsGame.Models;

namespace ElementsGame.Services;

public class MapRenderer
{
    private readonly Canvas _canvas;

    public MapRenderer(Canvas canvas)
    {
        _canvas = canvas;
    }

    public void Draw(GameMap map)
    {
        _canvas.Children.Clear();

        DrawAtmosphere(map);
        DrawWallDecorations(map);

        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                TileType tile = map.Tiles[y, x];

                if (tile == TileType.Empty)
                    continue;

                if (tile == TileType.Ground || tile == TileType.Stone)
                    DrawPlatformTile(map, x, y);
                else
                    DrawColoredTile(tile, x, y, map.Level);
            }
        }
    }

    private void DrawAtmosphere(GameMap map)
    {
        Color topColor;
        Color bottomColor;

        switch (map.Level)
        {
            case 1:
                // Тёплый храмовый тон
                topColor = Color.FromArgb(80, 55, 75, 45);
                bottomColor = Color.FromArgb(90, 35, 50, 30);
                break;

            case 2:
                // Вулканический красно-оранжевый
                topColor = Color.FromArgb(85, 130, 55, 25);
                bottomColor = Color.FromArgb(80, 70, 25, 15);
                break;

            default:
                // Глубокий подводный сине-зелёный
                topColor = Color.FromArgb(80, 20, 70, 95);
                bottomColor = Color.FromArgb(85, 10, 35, 60);
                break;
        }

        Rectangle atmosphere = new Rectangle
        {
            Width = map.Width * GameMap.TileSize,
            Height = map.Height * GameMap.TileSize,
            Fill = new LinearGradientBrush(
                topColor,
                bottomColor,
                90)
        };

        _canvas.Children.Add(atmosphere);
    }

    private void DrawWallDecorations(GameMap map)
    {
        // Минимальные декорации — без визуального мусора.
        // Только лёгкие вертикальные акценты по краям.
        Color accent = map.Level switch
        {
            1 => Color.FromArgb(40, 90, 120, 70),
            2 => Color.FromArgb(45, 140, 70, 30),
            _ => Color.FromArgb(45, 40, 90, 120)
        };

        // Две тонкие колонны по краям экрана
        foreach (int x in new[] { 40, 740 })
        {
            Rectangle column = new Rectangle
            {
                Width = 10,
                Height = 280,
                Fill = new SolidColorBrush(accent)
            };
            Canvas.SetLeft(column, x);
            Canvas.SetTop(column, 60);
            _canvas.Children.Add(column);
        }
    }

    private void DrawPlatformTile(GameMap map, int x, int y)
    {
        bool hasLeft = IsSolidTile(map, x - 1, y);
        bool hasRight = IsSolidTile(map, x + 1, y);

        string prefix = map.Level switch
        {
            1 => "platforms/ruins_plat_",
            2 => "platforms/lava_plat_",
            _ => "platforms/cave_plat_"
        };

        string spritePath = !hasLeft
            ? prefix + "left.png"
            : !hasRight
                ? prefix + "right.png"
                : prefix + "mid.png";

        Image image = new Image
        {
            Width = GameMap.TileSize,
            Height = GameMap.TileSize,
            Source = SpriteLoader.Load(spritePath),
            Stretch = Stretch.Fill,
            SnapsToDevicePixels = true
        };

        RenderOptions.SetBitmapScalingMode(
            image,
            BitmapScalingMode.NearestNeighbor);

        Canvas.SetLeft(image, x * GameMap.TileSize);
        Canvas.SetTop(image, y * GameMap.TileSize);

        _canvas.Children.Add(image);
    }

    private bool IsSolidTile(GameMap map, int x, int y)
    {
        if (x < 0 || x >= map.Width || y < 0 || y >= map.Height)
            return false;

        TileType tile = map.Tiles[y, x];

        return tile == TileType.Ground || tile == TileType.Stone;
    }

    private void DrawColoredTile(TileType tile, int x, int y, int level)
    {
        if (tile == TileType.Lava)
        {
            string spritePath = x % 2 == 0
                ? "liquid/lava_top_a.png"
                : "liquid/lava_top_b.png";

            Image image = new Image
            {
                Width = GameMap.TileSize,
                Height = GameMap.TileSize,
                Source = SpriteLoader.Load(spritePath),
                Stretch = Stretch.Fill,
                SnapsToDevicePixels = true
            };

            RenderOptions.SetBitmapScalingMode(
                image,
                BitmapScalingMode.NearestNeighbor);

            Canvas.SetLeft(image, x * GameMap.TileSize);
            Canvas.SetTop(image, y * GameMap.TileSize);

            _canvas.Children.Add(image);
            return;
        }

        if (tile == TileType.Water)
        {
            Color lightColor = level == 3
                ? Color.FromRgb(90, 210, 235)
                : Color.FromRgb(90, 190, 245);

            Color darkColor = level == 3
                ? Color.FromRgb(15, 65, 125)
                : Color.FromRgb(20, 75, 170);

            Rectangle water = new Rectangle
            {
                Width = GameMap.TileSize,
                Height = GameMap.TileSize,
                Fill = new LinearGradientBrush(
                    lightColor,
                    darkColor,
                    90)
            };

            Canvas.SetLeft(water, x * GameMap.TileSize);
            Canvas.SetTop(water, y * GameMap.TileSize);

            _canvas.Children.Add(water);

            Rectangle shine = new Rectangle
            {
                Width = GameMap.TileSize - 4,
                Height = 2,
                Fill = new SolidColorBrush(
                    Color.FromArgb(150, 190, 240, 255))
            };

            Canvas.SetLeft(shine, x * GameMap.TileSize + 2);
            Canvas.SetTop(shine, y * GameMap.TileSize + 3);

            _canvas.Children.Add(shine);
        }
    }
}