
using ElementsGame.Models;
using System;
using System.Collections.Generic;
using System.Windows.Input;

namespace ElementsGame.Services;

public class GameEngine
{
    private readonly GameMap _map;
    private readonly HashSet<Key> _previousKeys = new();

    // Платформы, на которых стоят персонажи.
    private MovingPlatform? _firePlatform;
    private MovingPlatform? _waterPlatform;

    // Положение платформ до их последнего перемещения.
    private readonly Dictionary<MovingPlatform, float> _previousPlatformY = new();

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

        // Защита от слишком большого скачка времени
        // при временной остановке окна.
        deltaTime = Math.Clamp(deltaTime, 0f, 0.033f);

        UpdateMovingPlatforms(deltaTime);

        bool fireJumpPressed =
            pressedKeys.Contains(FirePlayer.JumpKey) &&
            !_previousKeys.Contains(FirePlayer.JumpKey);

        bool waterJumpPressed =
            pressedKeys.Contains(WaterPlayer.JumpKey) &&
            !_previousKeys.Contains(WaterPlayer.JumpKey);

        UpdatePlayer(FirePlayer, pressedKeys, fireJumpPressed, deltaTime);

        if (GameOver)
            return;

        UpdatePlayer(WaterPlayer, pressedKeys, waterJumpPressed, deltaTime);

        if (GameOver)
            return;

        CollectCrystals(FirePlayer, CrystalType.Fire);
        CollectCrystals(WaterPlayer, CrystalType.Water);

        CheckDoors();

        _previousKeys.Clear();

        foreach (Key key in pressedKeys)
            _previousKeys.Add(key);
    }

    // =========================
    // ДВИЖЕНИЕ ПЛАТФОРМ
    // =========================

    private void UpdateMovingPlatforms(float deltaTime)
    {
        _previousPlatformY.Clear();

        foreach (MovingPlatform platform in _map.MovingPlatforms)
        {
            float oldX = platform.X;
            float oldY = platform.Y;

            // Запоминаем положение до движения.
            _previousPlatformY[platform] = oldY;

            platform.Update(deltaTime);

            float deltaX = platform.X - oldX;
            float deltaY = platform.Y - oldY;

            // Если персонаж стоял на платформе,
            // перемещаем его вместе с ней.
            if (ReferenceEquals(_firePlatform, platform))
                CarryPlayer(FirePlayer, deltaX, deltaY);

            if (ReferenceEquals(_waterPlatform, platform))
                CarryPlayer(WaterPlayer, deltaX, deltaY);
        }
    }

    private void CarryPlayer(
        Player player,
        float deltaX,
        float deltaY)
    {
        player.X += deltaX;
        player.Y += deltaY;

        player.X = Math.Clamp(
            player.X,
            0,
            _map.Width * GameMap.TileSize - player.Width);
    }

    // =========================
    // СВЯЗЬ ПЕРСОНАЖЕЙ С ПЛАТФОРМАМИ
    // =========================

    private MovingPlatform? GetPlayerPlatform(Player player)
    {
        return ReferenceEquals(player, FirePlayer)
            ? _firePlatform
            : _waterPlatform;
    }

    private void SetPlayerPlatform(
        Player player,
        MovingPlatform? platform)
    {
        if (ReferenceEquals(player, FirePlayer))
            _firePlatform = platform;
        else
            _waterPlatform = platform;
    }

    private bool IsOverlappingPlatform(
        Player player,
        MovingPlatform platform)
    {
        return
            player.X + player.Width > platform.X + 2f &&
            player.X < platform.X + platform.Width - 2f;
    }

    // =========================
    // ОБНОВЛЕНИЕ ПЕРСОНАЖА
    // =========================

    private void UpdatePlayer(
        Player player,
        HashSet<Key> pressedKeys,
        bool jumpPressed,
        float deltaTime)
    {
        MovingPlatform? currentPlatform = GetPlayerPlatform(player);

        // Прыжок отсоединяет персонажа от платформы.
        if (jumpPressed && player.IsOnGround)
        {
            player.VelocityY = JumpForce;
            player.IsOnGround = false;

            SetPlayerPlatform(player, null);
            currentPlatform = null;
        }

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

        // Проверяем, не сошёл ли персонаж с движущейся платформы.
        if (currentPlatform != null)
        {
            bool stillOnPlatform =
                IsOverlappingPlatform(player, currentPlatform) &&
                Math.Abs(
                    player.Y + player.Height - currentPlatform.Y) < 6f;

            if (!stillOnPlatform)
            {
                SetPlayerPlatform(player, null);
                player.IsOnGround = false;
            }
        }

        // Запоминаем положение перед вертикальным движением.
        float previousY = player.Y;
        float previousBottom = previousY + player.Height;

        float oldVelocityY = player.VelocityY;

        // Гравитация.
        player.VelocityY = Math.Min(
            player.VelocityY + Gravity * deltaTime,
            MaxFallSpeed);

        player.Y += player.VelocityY * deltaTime;

        if (player.Y < 0)
        {
            player.Y = 0;

            if (player.VelocityY < 0)
                player.VelocityY = 0;
        }

        player.IsOnGround = false;

        // Сначала проверяем статичные платформы и блоки.
        if (IsColliding(player))
        {
            player.Y = previousY;
            player.VelocityY = 0;

            if (oldVelocityY >= 0)
                player.IsOnGround = true;

            SetPlayerPlatform(player, null);
        }
        else
        {
            // Затем проверяем движущиеся платформы.
            CheckMovingPlatformLanding(
                player,
                previousBottom,
                oldVelocityY);
        }

        // Опасные жидкости.
        if (IsTouchingHazard(player))
        {
            KillPlayer(player);
            return;
        }

        // Падение за пределы мира.
        float worldBottom = _map.Height * GameMap.TileSize;

        if (player.Y > worldBottom + player.Height)
            KillPlayer(player);
    }

    // =========================
    // ПРИЗЕМЛЕНИЕ НА ДВИЖУЩИЕСЯ ПЛАТФОРМЫ
    // =========================

    private void CheckMovingPlatformLanding(
        Player player,
        float previousBottom,
        float oldVelocityY)
    {
        // Не приземляемся на платформы во время прыжка вверх.
        if (oldVelocityY < 0)
            return;

        float currentBottom = player.Y + player.Height;

        foreach (MovingPlatform platform in _map.MovingPlatforms)
        {
            float previousPlatformY = _previousPlatformY.TryGetValue(
                platform,
                out float savedY)
                ? savedY
                : platform.Y;

            float platformDeltaY = platform.Y - previousPlatformY;

            // Насколько персонаж приблизился к платформе
            // относительно самой платформы.
            float relativeMovement =
                (currentBottom - previousBottom) - platformDeltaY;

            bool crossedPlatformTop =
                previousBottom <= previousPlatformY + 5f &&
                currentBottom >= platform.Y - 2f;

            bool overlapsHorizontally =
                IsOverlappingPlatform(player, platform);

            bool isMovingDownRelativeToPlatform =
                relativeMovement >= -0.5f;

            if (!crossedPlatformTop ||
                !overlapsHorizontally ||
                !isMovingDownRelativeToPlatform)
            {
                continue;
            }

            // Ставим персонажа точно на верх платформы.
            player.Y = platform.Y - player.Height;
            player.VelocityY = 0;
            player.IsOnGround = true;

            SetPlayerPlatform(player, platform);

            return;
        }
    }

    // =========================
    // СТОЛКНОВЕНИЯ СО СТАТИЧНЫМИ БЛОКАМИ
    // =========================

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

        for (int y = startY; y <= endY; y++)
        {
            for (int x = startX; x <= endX; x++)
            {
                TileType tile = _map.Tiles[y, x];

                if (tile == TileType.Ground ||
                    tile == TileType.Stone ||
                    tile == TileType.PitFloor)
                {
                    return true;
                }
            }
        }

        return false;
    }

    // =========================
    // ОПАСНЫЕ ЖИДКОСТИ
    // =========================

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

    // =========================
    // СМЕРТЬ И ВОЗРОЖДЕНИЕ
    // =========================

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
        SetPlayerPlatform(player, null);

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

    // =========================
    // СБОР КРИСТАЛЛОВ
    // =========================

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

    // =========================
    // ДОСТИЖЕНИЕ ДВЕРЕЙ
    // =========================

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
