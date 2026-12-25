
using System;

namespace ElementsGame.Models;

public class MovingPlatform
{
    public float X { get; set; }
    public float Y { get; }

    public float Width { get; }
    public float Height { get; } = GameMap.TileSize;

    public float StartX { get; }
    public float EndX { get; }

    public float Speed { get; }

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
        Y = y;
        Width = width;
        Speed = speed;
        X = StartX;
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
