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
                // Тёплый храмовый тон, ближе к оригинальному Fireboy & Watergirl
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
        // Для уровня 1 рисуем более «храмовые» декорации с использованием спрайтов руин
        if (map.Level == 1)
        {
            DrawTempleDecorations(map);
            return;
        }

        Color columnColor;
        Color detailColor;

        switch (map.Level)
        {
            case 2:
                columnColor = Color.FromArgb(75, 115, 55, 35);
                detailColor = Color.FromArgb(125, 245, 125, 55);
                break;

            default:
                columnColor = Color.FromArgb(75, 25, 75, 105);
                detailColor = Color.FromArgb(125, 80, 190, 225);
                break;
        }

        int[] columnPositions = { 48, 240, 528, 736 };

        foreach (int x in columnPositions)
        {
            Rectangle column = new Rectangle
            {
                Width = 18,
                Height = 250,
                Fill = new SolidColorBrush(columnColor)
            };

            Canvas.SetLeft(column, x);
            Canvas.SetTop(column, 90);
            _canvas.Children.Add(column);

            Rectangle highlight = new Rectangle
            {
                Width = 3,
                Height = 230,
                Fill = new SolidColorBrush(detailColor)
            };

            Canvas.SetLeft(highlight, x + 3);
            Canvas.SetTop(highlight, 100);
            _canvas.Children.Add(highlight);

            Rectangle capital = new Rectangle
            {
                Width = 30,
                Height = 8,
                Fill = new SolidColorBrush(columnColor)
            };

            Canvas.SetLeft(capital, x - 6);
            Canvas.SetTop(capital, 88);
            _canvas.Children.Add(capital);
        }

        int[] runePositions = { 135, 350, 620 };

        foreach (int x in runePositions)
        {
            Ellipse outerRune = new Ellipse
            {
                Width = 24,
                Height = 24,
                Stroke = new SolidColorBrush(detailColor),
                StrokeThickness = 2,
                Fill = Brushes.Transparent
            };

            Canvas.SetLeft(outerRune, x);
            Canvas.SetTop(outerRune, 145);
            _canvas.Children.Add(outerRune);

            Rectangle runeLine = new Rectangle
            {
                Width = 3,
                Height = 14,
                Fill = new SolidColorBrush(detailColor)
            };

            Canvas.SetLeft(runeLine, x + 10);
            Canvas.SetTop(runeLine, 150);
            _canvas.Children.Add(runeLine);
        }

        for (int x = 80; x < 760; x += 160)
        {
            Line line = new Line
            {
                X1 = x,
                Y1 = 55,
                X2 = x + 65,
                Y2 = 55,
                Stroke = new SolidColorBrush(detailColor),
                StrokeThickness = 2,
                Opacity = 0.45
            };

            _canvas.Children.Add(line);
        }
    }

    /// <summary>
    /// Декорации уровня 1 — Затерянный храм.
    /// Используем спрайты колонн, мха и факелов, чтобы ближе к атмосфере оригинала.
    /// </summary>
    private void DrawTempleDecorations(GameMap map)
    {
        // Колонны (pillar_*) — ставим несколько высоких
        int[] pillarXs = { 64, 224, 416, 608, 800 };

        foreach (int px in pillarXs)
        {
            // Основание
            AddSprite("ruins/pillar_base.png", px, 380, 32, 32);
            // Середина (несколько сегментов)
            for (int i = 0; i < 6; i++)
                AddSprite("ruins/pillar_mid.png", px, 380 - 32 * (i + 1), 32, 32);
            // Верхушка
            AddSprite("ruins/pillar_top.png", px, 380 - 32 * 7, 32, 32);
        }

        // Висящий мох (как лианы в оригинале)
        int[] mossXs = { 120, 300, 480, 680, 900 };
        foreach (int mx in mossXs)
        {
            AddSprite("ruins/moss_hanging.png", mx, 70, 48, 48);
            AddSprite("ruins/moss_hanging.png", mx + 20, 110, 40, 40);
        }

        // Факелы на стенах
        int[] torchXs = { 160, 360, 560, 760 };
        foreach (int tx in torchXs)
        {
            AddSprite("ruins/wall_torch.png", tx, 160, 28, 28);
        }

        // Несколько табличек и урн для атмосферы
        AddSprite("ruins/ancient_tablet.png", 280, 200, 40, 40);
        AddSprite("ruins/urn.png", 500, 220, 32, 32);
        AddSprite("ruins/statue_head.png", 700, 180, 36, 36);
        AddSprite("ruins/rubble.png", 180, 300, 40, 24);
        AddSprite("ruins/rubble.png", 620, 310, 36, 20);
    }

    private void AddSprite(string path, double x, double y, double w, double h)
    {
        try
        {
            Image img = new Image
            {
                Width = w,
                Height = h,
                Source = SpriteLoader.Load(path),
                Stretch = Stretch.Fill,
                SnapsToDevicePixels = true,
                Opacity = 0.85
            };

            RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.NearestNeighbor);
            Canvas.SetLeft(img, x);
            Canvas.SetTop(img, y);
            _canvas.Children.Add(img);
        }
        catch
        {
            // Если спрайт не найден — просто пропускаем, чтобы игра не падала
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