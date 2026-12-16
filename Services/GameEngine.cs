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

    public const int StartingLives = 3;

    public int FireLives { get; private set; } = StartingLives;
    public int WaterLives { get; private set; } = StartingLives;

    public bool GameOver { get; private set; }
    public bool GameCompleted { get; private set; }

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

    private const float MoveSpeed = 190f;
    private const float Gravity = 1400f;
    private const float JumpForce = -430f;
    private const float MaxFallSpeed = 650f;

    public GameEngine(GameMap map)
    {
        _map = map;

        FirePlayer = new Player(
            map.FireSpawnX,
            map.FireSpawnY,
            Key.A,
            Key.D,
            Key.W);

        WaterPlayer = new Player(
            map.WaterSpawnX,
            map.WaterSpawnY,
            Key.Left,
            Key.Right,
            Key.Up);
    }

    public void Update(HashSet<Key> pressedKeys, float deltaTime)
    {
        if (GameCompleted || GameOver)
            return;

        // Сначала двигаем платформы и переносим игроков, стоящих на них.
        UpdateMovingPlatforms(deltaTime);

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

    private void UpdateMovingPlatforms(float deltaTime)
    {
        foreach (MovingPlatform platform in _map.MovingPlatforms)
        {
            float oldX = platform.X;
            platform.Update(deltaTime);
            float deltaX = platform.X - oldX;

            // Если игрок стоит на платформе — сдвигаем его вместе с ней.
            TryRidePlatform(FirePlayer, platform, deltaX);
            TryRidePlatform(WaterPlayer, platform, deltaX);
        }
    }

    private void TryRidePlatform(Player player, MovingPlatform platform, float deltaX)
    {
        if (!player.IsOnGround || deltaX == 0)
            return;

        // Проверяем, что ноги игрока примерно на верхней грани платформы.
        float playerBottom = player.Y + player.Height;
        float platformTop = platform.Y;

        bool verticallyOn =
            playerBottom >= platformTop - 4f &&
            playerBottom <= platformTop + 8f;

        bool horizontallyOn =
            player.X + player.Width > platform.X + 2f &&
            player.X < platform.X + platform.Width - 2f;

        if (verticallyOn && horizontallyOn)
        {
            player.X += deltaX;
            player.X = Math.Clamp(
                player.X,
                0,
                _map.Width * GameMap.TileSize - player.Width);
        }
    }

    private void UpdatePlayer(
        Player player,
        HashSet<Key> pressedKeys,
        bool jumpPressed,
        float deltaTime)
    {
        // Горизонтальное движение.
        float direction = 0;

        if (pressedKeys.Contains(player.LeftKey))
            direction--;

        if (pressedKeys.Contains(player.RightKey))
            direction++;

        player.VelocityX = direction * MoveSpeed;

        float previousX = player.X;
        player.X += player.VelocityX * deltaTime;

        player.X = Math.Clamp(
            player.X,
            0,
            _map.Width * GameMap.TileSize - player.Width);

        if (IsColliding(player))
        {
            player.X = previousX;
            player.VelocityX = 0;
        }

        // Прыжок.
        if (jumpPressed && player.IsOnGround)
        {
            player.VelocityY = JumpForce;
            player.IsOnGround = false;
        }

        // Вертикальное движение.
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

        if (IsColliding(player))
        {
            if (player.VelocityY > 0)
            {
                player.Y = previousY;
                player.IsOnGround = true;
            }
            else
            {
                player.Y = previousY;
            }

            player.VelocityY = 0;
        }

        // Проверяем опасную жидкость.
        if (IsTouchingHazard(player))
        {
            KillPlayer(player);
            return;
        }

        // Падение за пределы мира.
        float worldBottom = _map.Height * GameMap.TileSize;

        if (player.Y > worldBottom + player.Height)
        {
            KillPlayer(player);
        }
    }

    private bool IsColliding(Player player)
    {
        int startX = Math.Max(
            0,
            (int)Math.Floor(player.X / GameMap.TileSize));

        int endX = Math.Min(
            _map.Width - 1,
            (int)Math.Floor(
                (player.X + player.Width - 0.01f) /
                GameMap.TileSize));

        int startY = Math.Max(
            0,
            (int)Math.Floor(player.Y / GameMap.TileSize));

        int endY = Math.Min(
            _map.Height - 1,
            (int)Math.Floor(
                (player.Y + player.Height - 0.01f) /
                GameMap.TileSize));

        bool isFirePlayer = ReferenceEquals(player, FirePlayer);

        for (int y = startY; y <= endY; y++)
        {
            for (int x = startX; x <= endX; x++)
            {
                TileType tile = _map.Tiles[y, x];

                // Обычные твёрдые блоки
                if (tile == TileType.Ground || tile == TileType.Stone)
                    return true;

                // Своя жидкость — можно стоять (огонь на лаве, вода на воде)
                if (isFirePlayer && tile == TileType.Lava)
                    return true;

                if (!isFirePlayer && tile == TileType.Water)
                    return true;
            }
        }

        // Коллизия с движущимися платформами
        foreach (MovingPlatform platform in _map.MovingPlatforms)
        {
            if (player.X < platform.X + platform.Width &&
                player.X + player.Width > platform.X &&
                player.Y < platform.Y + platform.Height &&
                player.Y + player.Height > platform.Y)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsTouchingHazard(Player player)
    {
        int startX = Math.Max(
            0,
            (int)Math.Floor(player.X / GameMap.TileSize));

        int endX = Math.Min(
            _map.Width - 1,
            (int)Math.Floor(
                (player.X + player.Width - 0.01f) /
                GameMap.TileSize));

        int startY = Math.Max(
            0,
            (int)Math.Floor(player.Y / GameMap.TileSize));

        int endY = Math.Min(
            _map.Height - 1,
            (int)Math.Floor(
                (player.Y + player.Height - 0.01f) /
                GameMap.TileSize));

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

    private void KillPlayer(Player player)
    {
        if (ReferenceEquals(player, FirePlayer))
            FireLives--;
        else
            WaterLives--;

        if (FireLives <= 0 || WaterLives <= 0)
        {
            FireLives = Math.Max(0, FireLives);
            WaterLives = Math.Max(0, WaterLives);

            GameOver = true;
            return;
        }

        RespawnPlayer(player);
    }

    private void RespawnPlayer(Player player)
    {
        if (ReferenceEquals(player, FirePlayer))
        {
            player.X = _map.FireSpawnX;
            player.Y = _map.FireSpawnY;
        }
        else
        {
            player.X = _map.WaterSpawnX;
            player.Y = _map.WaterSpawnY;
        }

        player.VelocityX = 0;
        player.VelocityY = 0;
        player.IsOnGround = true;
    }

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