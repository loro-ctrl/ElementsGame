using ElementsGame.Models;
using System;
using System.Collections.Generic;
using System.Windows.Input;

namespace ElementsGame.Services;

public class GameEngine
{
    private readonly GameMap _map;
    private readonly HashSet<Key> _previousKeys = new();

    private MovingPlatform? _firePlatform;
    private MovingPlatform? _waterPlatform;

    private readonly Dictionary<MovingPlatform, (float X, float Y)>
        _previousPlatformPositions = new();

    public Player FirePlayer { get; }
    public Player WaterPlayer { get; }

    public int FireCrystalsCollected { get; private set; } = 0;
    public int WaterCrystalsCollected { get; private set; } = 0;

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
    private const float JumpForce = -550f;
    private const float MaxFallSpeed = 650f;

    private const float FixedDeltaTime = 1f / 120f;
    private const float Epsilon = 0.01f;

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

        deltaTime = Math.Clamp(deltaTime, 0f, 0.1f);

        bool fireJumpPressed =
            pressedKeys.Contains(FirePlayer.JumpKey) &&
            !_previousKeys.Contains(FirePlayer.JumpKey);

        bool waterJumpPressed =
            pressedKeys.Contains(WaterPlayer.JumpKey) &&
            !_previousKeys.Contains(WaterPlayer.JumpKey);

        int steps = Math.Max(
            1,
            (int)Math.Ceiling(deltaTime / FixedDeltaTime));

        float stepTime = deltaTime / steps;

        for (int i = 0; i < steps; i++)
        {
            if (GameCompleted || GameOver)
                break;

            UpdateStep(
                pressedKeys,
                i == 0 && fireJumpPressed,
                i == 0 && waterJumpPressed,
                stepTime);
        }

        _previousKeys.Clear();

        foreach (Key key in pressedKeys)
            _previousKeys.Add(key);
    }

    private void UpdateStep(
        HashSet<Key> pressedKeys,
        bool fireJumpPressed,
        bool waterJumpPressed,
        float deltaTime)
    {
        UpdateMovingPlatforms(deltaTime);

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
    }

    // ДВИЖУЩИЕСЯ ПЛАТФОРМЫ

    private void UpdateMovingPlatforms(float deltaTime)
    {
        _previousPlatformPositions.Clear();

        foreach (MovingPlatform platform in _map.MovingPlatforms)
        {
            float oldX = platform.X;
            float oldY = platform.Y;

            _previousPlatformPositions[platform] = (oldX, oldY);

            platform.Update(deltaTime);

            float deltaX = platform.X - oldX;
            float deltaY = platform.Y - oldY;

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

    // ГЕОМЕТРИЯ СТОЛКНОВЕНИЙ

    private bool OverlapsHorizontally(
        float left,
        float right,
        float otherLeft,
        float otherRight)
    {
        return right > otherLeft + Epsilon &&
               left < otherRight - Epsilon;
    }

    private bool IsSolidTile(int x, int y)
    {
        if (x < 0 || x >= _map.Width ||
            y < 0 || y >= _map.Height)
        {
            return false;
        }

        TileType tile = _map.Tiles[y, x];

        return tile == TileType.Ground ||
               tile == TileType.Stone ||
               tile == TileType.PitFloor;
    }

    private bool IsSolidAt(
        float left,
        float right,
        float top,
        float bottom)
    {
        int startX = Math.Max(
            0,
            (int)Math.Floor((left + Epsilon) / GameMap.TileSize));

        int endX = Math.Min(
            _map.Width - 1,
            (int)Math.Floor((right - Epsilon) / GameMap.TileSize));

        int startY = Math.Max(
            0,
            (int)Math.Floor((top + Epsilon) / GameMap.TileSize));

        int endY = Math.Min(
            _map.Height - 1,
            (int)Math.Floor((bottom - Epsilon) / GameMap.TileSize));

        for (int y = startY; y <= endY; y++)
        {
            for (int x = startX; x <= endX; x++)
            {
                if (IsSolidTile(x, y))
                    return true;
            }
        }

        return false;
    }

    // ПРОВЕРКА ОПОРЫ НА СТАТИЧНОЙ ПЛАТФОРМЕ

    private bool HasStaticSupport(Player player)
    {
        float bottom = player.Y + player.Height;

        int tileY = (int)Math.Floor(
            (bottom + 1f) / GameMap.TileSize);

        float leftFoot = player.X + player.Width * 0.2f;
        float rightFoot = player.X + player.Width * 0.8f;

        int leftTileX = (int)Math.Floor(
            leftFoot / GameMap.TileSize);

        int rightTileX = (int)Math.Floor(
            rightFoot / GameMap.TileSize);

        return IsSolidTile(leftTileX, tileY) &&
               IsSolidTile(rightTileX, tileY);
    }

    // ПРОВЕРКА ОПОРЫ НА ДВИЖУЩЕЙСЯ ПЛАТФОРМЕ

    private bool HasMovingPlatformSupport(
        Player player,
        MovingPlatform platform)
    {
        float bottom = player.Y + player.Height;

        if (Math.Abs(bottom - platform.Y) >= 2f)
            return false;

        float leftFoot = player.X + player.Width * 0.2f;
        float rightFoot = player.X + player.Width * 0.8f;

        float platformLeft = platform.X;
        float platformRight = platform.X + platform.Width;

        return leftFoot >= platformLeft - Epsilon &&
               leftFoot <= platformRight + Epsilon &&
               rightFoot >= platformLeft - Epsilon &&
               rightFoot <= platformRight + Epsilon;
    }

    private bool IsOverlappingPlatform(
        Player player,
        MovingPlatform platform)
    {
        return OverlapsHorizontally(
            player.X,
            player.X + player.Width,
            platform.X,
            platform.X + platform.Width);
    }

    // ФИЗИКА ПЕРСОНАЖА

    private void UpdatePlayer(
        Player player,
        HashSet<Key> pressedKeys,
        bool jumpPressed,
        float deltaTime)
    {
        MovingPlatform? currentPlatform =
            GetPlayerPlatform(player);

        // ПРЫЖОК

        if (jumpPressed && player.IsOnGround)
        {
            player.VelocityY = JumpForce;
            player.IsOnGround = false;

            SetPlayerPlatform(player, null);
            currentPlatform = null;
        }

        // ГОРИЗОНТАЛЬНОЕ ДВИЖЕНИЕ

        float direction = 0f;

        if (pressedKeys.Contains(player.LeftKey))
            direction--;

        if (pressedKeys.Contains(player.RightKey))
            direction++;

        player.VelocityX = direction * MoveSpeed;

        float nextX = player.X + player.VelocityX * deltaTime;

        nextX = Math.Clamp(
            nextX,
            0,
            _map.Width * GameMap.TileSize - player.Width);

        if (!IsSolidAt(
                nextX,
                nextX + player.Width,
                player.Y + Epsilon,
                player.Y + player.Height - Epsilon))
        {
            player.X = nextX;
        }
        else
        {
            player.VelocityX = 0;
        }

        if (IsTouchingHazard(player))
        {
            KillPlayer(player);
            return;
        }

        // УДЕРЖАНИЕ НА ДВИЖУЩЕЙСЯ ПЛАТФОРМЕ

        if (currentPlatform != null)
        {
            bool stillOnPlatform =
                HasMovingPlatformSupport(player, currentPlatform);

            if (stillOnPlatform)
            {
                player.Y = currentPlatform.Y - player.Height;
                player.VelocityY = 0;
                player.IsOnGround = true;

                return;
            }

            SetPlayerPlatform(player, null);
            player.IsOnGround = false;
        }

        // ПРОВЕРКА ОПОРЫ

        if (player.IsOnGround && !HasStaticSupport(player))
            player.IsOnGround = false;

        // ВЕРТИКАЛЬНОЕ ДВИЖЕНИЕ

        float previousTop = player.Y;
        float previousBottom = player.Y + player.Height;

        player.VelocityY = Math.Min(
            player.VelocityY + Gravity * deltaTime,
            MaxFallSpeed);

        float nextY = player.Y + player.VelocityY * deltaTime;

        if (nextY < 0)
        {
            nextY = 0;

            if (player.VelocityY < 0)
                player.VelocityY = 0;
        }

        player.IsOnGround = false;

        if (player.VelocityY < 0)
        {
            ResolveHeadCollision(
                player,
                previousTop,
                nextY);
        }
        else
        {
            bool landed = ResolveStaticLanding(
                player,
                previousBottom,
                nextY + player.Height);

            if (!landed)
            {
                CheckMovingPlatformLanding(
                    player,
                    previousBottom,
                    nextY + player.Height);
            }

            if (!player.IsOnGround)
                player.Y = nextY;
        }

        if (IsTouchingHazard(player))
        {
            KillPlayer(player);
            return;
        }

        float worldBottom = _map.Height * GameMap.TileSize;

        if (player.Y + player.Height >= worldBottom)
        {
            KillPlayer(player);
            return;
        }
    }

    // ПРИЗЕМЛЕНИЕ НА СТАТИЧНУЮ ПОВЕРХНОСТЬ

    private bool ResolveStaticLanding(
        Player player,
        float previousBottom,
        float currentBottom)
    {
        int startY = Math.Max(
            0,
            (int)Math.Floor(
                (previousBottom - Epsilon) / GameMap.TileSize));

        int endY = Math.Min(
            _map.Height - 1,
            (int)Math.Floor(
                currentBottom / GameMap.TileSize));

        float left = player.X;
        float right = player.X + player.Width;

        for (int y = startY; y <= endY; y++)
        {
            float tileTop = y * GameMap.TileSize;

            if (previousBottom > tileTop + Epsilon ||
                currentBottom < tileTop)
            {
                continue;
            }

            int startX = Math.Max(
                0,
                (int)Math.Floor(left / GameMap.TileSize));

            int endX = Math.Min(
                _map.Width - 1,
                (int)Math.Floor(
                    (right - Epsilon) / GameMap.TileSize));

            for (int x = startX; x <= endX; x++)
            {
                if (!IsSolidTile(x, y))
                    continue;

                float tileLeft = x * GameMap.TileSize;
                float tileRight = tileLeft + GameMap.TileSize;

                if (!OverlapsHorizontally(
                        left,
                        right,
                        tileLeft,
                        tileRight))
                {
                    continue;
                }

                player.Y = tileTop - player.Height;
                player.VelocityY = 0;
                player.IsOnGround = true;

                SetPlayerPlatform(player, null);

                return true;
            }
        }

        return false;
    }

    // СТОЛКНОВЕНИЕ С ПОТОЛКОМ

    private void ResolveHeadCollision(
        Player player,
        float previousTop,
        float currentTop)
    {
        int startY = Math.Max(
            0,
            (int)Math.Floor(currentTop / GameMap.TileSize));

        int endY = Math.Min(
            _map.Height - 1,
            (int)Math.Floor(
                (previousTop - Epsilon) / GameMap.TileSize));

        float left = player.X;
        float right = player.X + player.Width;

        for (int y = startY; y <= endY; y++)
        {
            float tileBottom = (y + 1) * GameMap.TileSize;

            if (previousTop < tileBottom - Epsilon ||
                currentTop > tileBottom)
            {
                continue;
            }

            int startX = Math.Max(
                0,
                (int)Math.Floor(left / GameMap.TileSize));

            int endX = Math.Min(
                _map.Width - 1,
                (int)Math.Floor(
                    (right - Epsilon) / GameMap.TileSize));

            for (int x = startX; x <= endX; x++)
            {
                if (!IsSolidTile(x, y))
                    continue;

                float tileLeft = x * GameMap.TileSize;
                float tileRight = tileLeft + GameMap.TileSize;

                if (!OverlapsHorizontally(
                        left,
                        right,
                        tileLeft,
                        tileRight))
                {
                    continue;
                }

                player.Y = tileBottom;
                player.VelocityY = 0;

                return;
            }
        }

        player.Y = currentTop;
    }

    // ПРИЗЕМЛЕНИЕ НА ДВИЖУЩИЕСЯ ПЛАТФОРМЫ

    private void CheckMovingPlatformLanding(
        Player player,
        float previousBottom,
        float currentBottom)
    {
        foreach (MovingPlatform platform in _map.MovingPlatforms)
        {
            (float oldX, float oldY) =
                _previousPlatformPositions.TryGetValue(
                    platform,
                    out var oldPosition)
                    ? oldPosition
                    : (platform.X, platform.Y);

            bool crossedTop =
                previousBottom <= oldY + Epsilon &&
                currentBottom >= platform.Y - Epsilon;

            if (!crossedTop)
                continue;

            float oldLeft = oldX;
            float oldRight = oldX + platform.Width;

            bool overlaps =
                OverlapsHorizontally(
                    player.X,
                    player.X + player.Width,
                    oldLeft,
                    oldRight) ||
                IsOverlappingPlatform(player, platform);

            if (!overlaps)
                continue;

            player.Y = platform.Y - player.Height;
            player.VelocityY = 0;
            player.IsOnGround = true;

            SetPlayerPlatform(player, platform);

            return;
        }
    }

    // ОПАСНЫЕ ЖИДКОСТИ

    private bool IsTouchingHazard(Player player)
    {
        bool isFirePlayer =
            ReferenceEquals(player, FirePlayer);

        // Дополнительная область проверки под ногами.
        const float hazardPaddingBottom = 2f;

        // Уменьшение хитбокса только для Воды.
        // Для Огня отступы равны нулю,
        // поэтому его столкновения не изменятся.
        float horizontalInset = isFirePlayer ? 0f : 6f;
        float topInset = isFirePlayer ? 0f : 3f;

        float hazardLeft =
            player.X + horizontalInset;

        float hazardRight =
            player.X + player.Width - horizontalInset;

        float hazardTop =
            player.Y + topInset;

        float hazardBottom =
            player.Y + player.Height + hazardPaddingBottom;

        int startX = Math.Max(
            0,
            (int)Math.Floor(
                hazardLeft / GameMap.TileSize));

        int endX = Math.Min(
            _map.Width - 1,
            (int)Math.Floor(
                (hazardRight - Epsilon) / GameMap.TileSize));

        int startY = Math.Max(
            0,
            (int)Math.Floor(
                hazardTop / GameMap.TileSize));

        int endY = Math.Min(
            _map.Height - 1,
            (int)Math.Floor(
                (hazardBottom - Epsilon) / GameMap.TileSize));

        for (int y = startY; y <= endY; y++)
        {
            for (int x = startX; x <= endX; x++)
            {
                TileType tile = _map.Tiles[y, x];

                // Огонь погибает от воды.
                if (isFirePlayer && tile == TileType.Water)
                    return true;

                // Вода погибает от лавы.
                if (!isFirePlayer && tile == TileType.Lava)
                    return true;
            }
        }

        return false;
    }

    // СМЕРТЬ И ВОЗРОЖДЕНИЕ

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

    // СБОР КРИСТАЛЛОВ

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

    // ДОСТИЖЕНИЕ ДВЕРЕЙ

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