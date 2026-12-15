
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

                Rectangle rectangle = new Rectangle
                {
                    Width = GameMap.TileSize,
                    Height = GameMap.TileSize,
                    Fill = GetBrush(tile),
                    Stroke = new SolidColorBrush(Color.FromRgb(25, 30, 40)),
                    StrokeThickness = 1
                };

                Canvas.SetLeft(rectangle, x * GameMap.TileSize);
                Canvas.SetTop(rectangle, y * GameMap.TileSize);

                _canvas.Children.Add(rectangle);
            }
        }
    }

    private Brush GetBrush(TileType tile)
    {
        return tile switch
        {
            TileType.Ground => new SolidColorBrush(Color.FromRgb(75, 65, 55)),
            TileType.Stone => new SolidColorBrush(Color.FromRgb(110, 115, 130)),
            TileType.Lava => new SolidColorBrush(Color.FromRgb(255, 85, 35)),
            TileType.Water => new SolidColorBrush(Color.FromRgb(45, 145, 220)),
            _ => Brushes.Transparent
        };
    }
}
