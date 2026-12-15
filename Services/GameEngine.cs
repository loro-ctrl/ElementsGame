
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

    public int FireCrystalsCollected { get; private set; }
    public int WaterCrystalsCollected { get; private set; }

    // Система жизней
    public const int StartingLives = 3;

    public int FireLives { get; private set; } = StartingLives;
    public int WaterLives { get; private set; } = StartingLives;

    // Поражение наступает, если хотя бы один герой потерял все жизни
    public bool GameOver { get; private set; }

    public bool AllCrystalsCollected
    {
        get
        {
            foreach (Crystal crystal in _map.Crystals)
            {
                if (!crystal.IsCollected)
                    return false;
            }

            return true;
        }
    }

    public bool GameCompleted { get; private set; }

    private const float FireStartX = 64f;
    private const float FireStartY = 420f;

    private const float WaterStartX = 704f;
    private const float WaterStartY = 420f;

    private const float MoveSpeed = 190f;
    private const float Gravity = 1400f;
    private const float JumpForce = -430f;
    private const float MaxFallSpeed = 650f;

    public GameEngine(GameMap map)
    {
        _map = map;

        FirePlayer = new Player(
            FireStartX, FireStartY,
            Key.A, Key.D, Key.W);

        WaterPlayer = new Player(
            WaterStartX, WaterStartY,
            Key.Left, Key.Right, Key.Up);
    }

    public void Update(HashSet<Key> pressedKeys, float deltaTime)
    {
        if (GameCompleted || GameOver)
            return;

        bool fireJumpPressed =
            pressedKeys.Contains(FirePlayer.JumpKey) &&
            !_previousKeys.Contains(FirePlayer.JumpKey);

        bool waterJumpPressed =
            pressedKeys.Contains(WaterPlayer.JumpKey) &&
            !_previousKeys.Contains(WaterPlayer.JumpKey);

        UpdatePlayer(
            FirePlayer,
            pressedKeys,
            fireJumpPressed,
            deltaTime);

        if (GameOver)
            return;

        UpdatePlayer(
            WaterPlayer,
            pressedKeys,
            waterJumpPressed,
            deltaTime);

        if (GameOver)
            return;

        CollectCrystals(FirePlayer, CrystalType.Fire);
        CollectCrystals(WaterPlayer, CrystalType.Water);

        CheckDoors();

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

        // Смерть при падении за пределы карты
        float worldBottom = _map.Height * GameMap.TileSize;

        if (player.Y > worldBottom + player.Height)
        {
            KillPlayer(player);
            return;
        }

        // Смерть при попадании в опасную жидкость
        if (IsTouchingHazard(player))
        {
            KillPlayer(player);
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

                if (tile == TileType.Ground ||
                    tile == TileType.Stone)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool IsTouchingHazard(Player player)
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

        bool isFirePlayer = ReferenceEquals(player, FirePlayer);

        for (int y = startY; y <= endY; y++)
        {
            for (int x = startX; x <= endX; x++)
            {
                TileType tile = _map.Tiles[y, x];

                if (isFirePlayer && tile == TileType.Water)
                    return true;

                if (!isFirePlayer && tile == TileType.Lava)
                    return true;
            }
        }

        return false;
    }

    // Обработка смерти
    private void KillPlayer(Player player)
    {
        if (ReferenceEquals(player, FirePlayer))
        {
            FireLives--;
        }
        else
        {
            WaterLives--;
        }

        // Если жизни закончились — поражение
        if (FireLives <= 0 || WaterLives <= 0)
        {
            FireLives = Math.Max(0, FireLives);
            WaterLives = Math.Max(0, WaterLives);

            GameOver = true;
            return;
        }

        // Если жизни остались — возрождаем героя
        RespawnPlayer(player);
    }

    // Возрождение персонажа
    private void RespawnPlayer(Player player)
    {
        if (ReferenceEquals(player, FirePlayer))
        {
            player.X = FireStartX;
            player.Y = FireStartY;
        }
        else
        {
            player.X = WaterStartX;
            player.Y = WaterStartY;
        }

        player.VelocityX = 0;
        player.VelocityY = 0;
        player.IsOnGround = true;
    }

    // Сбор кристаллов
    private void CollectCrystals(Player player, CrystalType type)
    {
        const float pickupWidth = 48f;
        const float pickupHeight = 100f;

        float pickupLeft =
            player.X + player.Width / 2f - pickupWidth / 2f;

        float pickupTop =
            player.Y + player.Height / 2f - pickupHeight / 2f;

        float pickupRight = pickupLeft + pickupWidth;
        float pickupBottom = pickupTop + pickupHeight;

        foreach (Crystal crystal in _map.Crystals)
        {
            if (crystal.IsCollected || crystal.Type != type)
                continue;

            bool intersects =
                pickupLeft < crystal.X + Crystal.Size &&
                pickupRight > crystal.X &&
                pickupTop < crystal.Y + Crystal.Size &&
                pickupBottom > crystal.Y;

            if (!intersects)
                continue;

            crystal.IsCollected = true;

            if (type == CrystalType.Fire)
                FireCrystalsCollected++;
            else
                WaterCrystalsCollected++;
        }
    }

    // Проверяем достижение дверей
    private void CheckDoors()
    {
        if (!AllCrystalsCollected)
            return;

        foreach (Door door in _map.Doors)
        {
            if (door.IsReached)
                continue;

            Player player = door.Type == CrystalType.Fire
                ? FirePlayer
                : WaterPlayer;

            bool intersects =
                player.X < door.X + Door.Width &&
                player.X + player.Width > door.X &&
                player.Y < door.Y + Door.Height &&
                player.Y + player.Height > door.Y;

            if (intersects)
                door.IsReached = true;
        }

        bool fireReached = false;
        bool waterReached = false;

        foreach (Door door in _map.Doors)
        {
            if (door.Type == CrystalType.Fire && door.IsReached)
                fireReached = true;

            if (door.Type == CrystalType.Water && door.IsReached)
                waterReached = true;
        }

        GameCompleted = fireReached && waterReached;
    }
}
