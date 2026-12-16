using System;

namespace ElementsGame.Models;

public class MovingPlatform
{
    public float X { get; set; }
    public float Y { get; set; }

    public float Width { get; }
    public float Height { get; } = GameMap.TileSize;

    /// <summary>Начальная X (для осцилляции).</summary>
    public float StartX { get; }

    /// <summary>Конечная X (для осцилляции).</summary>
    public float EndX { get; }

    public float Speed { get; }

    /// <summary>1 = вправо, -1 = влево.</summary>
    public float Direction { get; set; } = 1f;

    public MovingPlatform(
        float startX,
        float endX,
        float y,
        float width = 96f,
        float speed = 60f)
    {
        StartX = Math.Min(startX, endX);
        EndX = Math.Max(startX, endX);
        X = StartX;
        Y = y;
        Width = width;
        Speed = speed;
    }

    public void Update(float deltaTime)
    {
        X += Direction * Speed * deltaTime;

        if (X >= EndX)
        {
            X = EndX;
            Direction = -1f;
        }
        else if (X <= StartX)
        {
            X = StartX;
            Direction = 1f;
        }
    }
}