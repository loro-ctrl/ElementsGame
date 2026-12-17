
using System;

namespace ElementsGame.Models;

public class MovingPlatform
{
    public float X { get; set; }
    public float Y { get; set; }

    public float Width { get; }
    public float Height { get; } = GameMap.TileSize;

    public float StartX { get; }
    public float EndX { get; }

    public float StartY { get; }
    public float EndY { get; }

    public float Speed { get; }

    public float Direction { get; set; } = 1f;

    public bool IsVertical => StartY != EndY;

    public MovingPlatform(
        float startX,
        float endX,
        float y,
        float width = 96f,
        float speed = 60f)
        : this(startX, endX, y, y, width, speed, 1f)
    {
    }

    public MovingPlatform(
        float startX,
        float endX,
        float startY,
        float endY,
        float width,
        float speed,
        float initialDirection = 1f)
    {
        StartX = Math.Min(startX, endX);
        EndX = Math.Max(startX, endX);

        StartY = Math.Min(startY, endY);
        EndY = Math.Max(startY, endY);

        Width = width;
        Speed = speed;

        Direction = initialDirection >= 0 ? 1f : -1f;

        // Разные начальные позиции в зависимости от направления.
        X = Direction > 0 ? StartX : EndX;
        Y = Direction > 0 ? StartY : EndY;
    }

    public void Update(float deltaTime)
    {
        if (IsVertical)
        {
            Y += Direction * Speed * deltaTime;

            if (Y >= EndY)
            {
                Y = EndY;
                Direction = -1f;
            }
            else if (Y <= StartY)
            {
                Y = StartY;
                Direction = 1f;
            }
        }
        else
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
}
