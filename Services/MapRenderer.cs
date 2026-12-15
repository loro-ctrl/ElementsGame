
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

        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                TileType tile = map.Tiles[y, x];

                if (tile == TileType.Empty)
                    continue;

                if (tile == TileType.Ground || tile == TileType.Stone)
                {
                    DrawPlatformTile(map, x, y);
                }
                else
                {
                    DrawColoredTile(tile, x, y);
                }
            }
        }
    }

    private void DrawPlatformTile(GameMap map, int x, int y)
    {
        bool hasLeft = IsSolidTile(map, x - 1, y);
        bool hasRight = IsSolidTile(map, x + 1, y);

        string spritePath;

        if (!hasLeft)
        {
            spritePath = "platforms/ruins_plat_left.png";
        }
        else if (!hasRight)
        {
            spritePath = "platforms/ruins_plat_right.png";
        }
        else
        {
            spritePath = "platforms/ruins_plat_mid.png";
        }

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

    private void DrawColoredTile(TileType tile, int x, int y)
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
            Rectangle water = new Rectangle
            {
                Width = GameMap.TileSize,
                Height = GameMap.TileSize,
                Fill = new LinearGradientBrush(
                    Color.FromRgb(90, 190, 245),
                    Color.FromRgb(20, 75, 170),
                    90)
            };

            Canvas.SetLeft(water, x * GameMap.TileSize);
            Canvas.SetTop(water, y * GameMap.TileSize);

            _canvas.Children.Add(water);
        }
    }
}
