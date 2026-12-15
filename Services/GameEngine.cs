
using ElementsGame.Models;
using System;
using System.Collections.Generic;
using System.Windows.Input;

namespace ElementsGame.Services;

public class GameEngine
{
    private readonly GameMap _map;
    private readonly HashSet<Key> _previousKeys = new();

    public Player FirePlayer { get; }
    public Player WaterPlayer { get; }

    // Скорости теперь измеряются в пикселях в секунду
    private const float MoveSpeed = 190f;
    private const float Gravity = 1400f;
    private const float JumpForce = -430f;
    private const float MaxFallSpeed = 650f;

    public GameEngine(GameMap map)
    {
        _map = map;

        FirePlayer = new Player(64, 420, Key.A, Key.D, Key.W);
        WaterPlayer = new Player(704, 420,
            Key.Left, Key.Right, Key.Up);
    }

    public void Update(HashSet<Key> pressedKeys, float deltaTime)
    {
        bool fireJumpPressed =
            pressedKeys.Contains(FirePlayer.JumpKey) &&
            !_previousKeys.Contains(FirePlayer.JumpKey);

        bool waterJumpPressed =
            pressedKeys.Contains(WaterPlayer.JumpKey) &&
            !_previousKeys.Contains(WaterPlayer.JumpKey);

        UpdatePlayer(FirePlayer, pressedKeys, fireJumpPressed, deltaTime);
        UpdatePlayer(WaterPlayer, pressedKeys, waterJumpPressed, deltaTime);

        _previousKeys.Clear();

        foreach (Key key in pressedKeys)
            _previousKeys.Add(key);
    }

    private void UpdatePlayer(
        Player player,
        HashSet<Key> pressedKeys,
        bool jumpPressed,
        float deltaTime)
    {
        // Горизонтальное движение
        float direction = 0;

        if (pressedKeys.Contains(player.LeftKey))
            direction -= 1;

        if (pressedKeys.Contains(player.RightKey))
            direction += 1;

        player.VelocityX = direction * MoveSpeed;

        float previousX = player.X;
        player.X += player.VelocityX * deltaTime;

        player.X = Math.Clamp(
            player.X,
            0,
            _map.Width * GameMap.TileSize - player.Width);

        if (IsColliding(player))
            player.X = previousX;

        // Прыжок
        if (jumpPressed && player.IsOnGround)
        {
            player.VelocityY = JumpForce;
            player.IsOnGround = false;
        }

        // Гравитация
        float previousY = player.Y;

        player.VelocityY = Math.Min(
            player.VelocityY + Gravity * deltaTime,
            MaxFallSpeed);

        player.Y += player.VelocityY * deltaTime;

        if (player.Y < 0)
        {
            player.Y = 0;
            player.VelocityY = 0;
        }

        player.IsOnGround = false;

        // Столкновение с платформами
        if (IsColliding(player))
        {
            if (player.VelocityY > 0)
                player.IsOnGround = true;

            player.Y = previousY;
            player.VelocityY = 0;
        }
    }

    private bool IsColliding(Player player)
    {
        int startX = Math.Max(
            0, (int)Math.Floor(player.X / GameMap.TileSize));

        int endX = Math.Min(
            _map.Width - 1,
            (int)Math.Floor(
                (player.X + player.Width - 0.01f) / GameMap.TileSize));

        int startY = Math.Max(
            0, (int)Math.Floor(player.Y / GameMap.TileSize));

        int endY = Math.Min(
            _map.Height - 1,
            (int)Math.Floor(
                (player.Y + player.Height - 0.01f) / GameMap.TileSize));

        for (int y = startY; y <= endY; y++)
        {
            for (int x = startX; x <= endX; x++)
            {
                TileType tile = _map.Tiles[y, x];

                bool isSolid =
                    tile == TileType.Ground ||
                    tile == TileType.Stone;

                if (isSolid)
                    return true;
            }
        }

        return false;
    }
}
