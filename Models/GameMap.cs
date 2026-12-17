
using System.Collections.Generic;

namespace ElementsGame.Models;

public class GameMap
{
    public const int TileSize = 32;

    public int Width { get; }
    public int Height { get; }
    public int Level { get; }

    public TileType[,] Tiles { get; }

    public List<Crystal> Crystals { get; } = new();
    public List<Door> Doors { get; } = new();
    public List<MovingPlatform> MovingPlatforms { get; } = new();

    public float FireSpawnX { get; private set; }
    public float FireSpawnY { get; private set; }
    public float WaterSpawnX { get; private set; }
    public float WaterSpawnY { get; private set; }

    public GameMap(int level = 1)
    {
        Level = level < 1 ? 1 : level > 3 ? 3 : level;

        Width = 40;
        Height = 15;

        Tiles = new TileType[Height, Width];

        GenerateLevel();
        GenerateCrystals();
        GenerateDoors();
        GenerateMovingPlatforms();
        GenerateSpawnPoints();
    }

    private void GenerateLevel()
    {
        for (int x = 0; x < Width; x++)
            Tiles[13, x] = TileType.Ground;

        switch (Level)
        {
            case 1:
                GenerateTemple();
                break;

            case 2:
                GenerateVolcano();
                break;

            case 3:
                GenerateSanctuary();
                break;
        }
    }

    // =========================
    // УРОВЕНЬ 1
    // =========================

    private void GenerateTemple()
    {
        AddPit(13, 3, TileType.Lava);
        AddPit(25, 3, TileType.Water);

        AddPlatform(5, 11, 4);
        AddPlatform(18, 11, 4);
        AddPlatform(31, 11, 4);

        AddPlatform(8, 9, 3);
        AddPlatform(29, 9, 3);
    }

    // =========================
    // УРОВЕНЬ 2 — ВУЛКАН
    // =========================

    private void GenerateVolcano()
    {
        AddPit(9, 3, TileType.Lava);
        AddPit(19, 3, TileType.Water);
        AddPit(29, 3, TileType.Lava);

        // Нижние платформы для дверей.
        AddPlatform(0, 12, 8);
        AddPlatform(32, 12, 8);

        // Средний ярус.
        AddPlatform(5, 10, 4);
        AddPlatform(14, 10, 4);
        AddPlatform(23, 10, 4);
        AddPlatform(33, 10, 4);

        // Верхний ярус.
        AddPlatform(10, 9, 4);
        AddPlatform(26, 9, 4);
    }

    // =========================
    // УРОВЕНЬ 3 — СВЯТИЛИЩЕ
    // =========================

    private void GenerateSanctuary()
    {
        AddPit(4, 4, TileType.Water);
        AddPit(11, 5, TileType.Lava);
        AddPit(19, 4, TileType.Water);
        AddPit(26, 5, TileType.Lava);
        AddPit(34, 4, TileType.Water);

        AddPlatform(0, 12, 3);
        AddPlatform(37, 12, 2);

        AddPlatform(8, 10, 3);
        AddPlatform(17, 10, 3);
        AddPlatform(27, 10, 3);

        AddPlatform(3, 7, 3);
        AddPlatform(13, 6, 3);
        AddPlatform(22, 5, 4);
        AddPlatform(32, 6, 3);
    }

    // =========================
    // ОБЩИЕ МЕТОДЫ КАРТЫ
    // =========================

    private void AddPit(int startX, int length, TileType liquid)
    {
        int left = startX - 1;
        int right = startX + length;

        if (left >= 0 && left < Width)
            Tiles[13, left] = TileType.Stone;

        if (right >= 0 && right < Width)
            Tiles[13, right] = TileType.Stone;

        for (int x = startX; x < startX + length; x++)
        {
            if (x < 0 || x >= Width)
                continue;

            Tiles[13, x] = liquid;
            Tiles[14, x] = TileType.PitFloor;
        }
    }

    private void AddPlatform(int startX, int row, int length)
    {
        for (int x = startX; x < startX + length; x++)
        {
            if (x < 0 || x >= Width || row < 0 || row >= Height)
                continue;

            Tiles[row, x] = TileType.Stone;

            if (row + 1 < Height &&
                Tiles[row + 1, x] == TileType.Ground)
            {
                Tiles[row + 1, x] = TileType.Empty;
            }
        }
    }

    // =========================
    // КРИСТАЛЛЫ
    // =========================

    private void GenerateCrystals()
    {
        switch (Level)
        {
            case 1:
                AddCrystal(19, 11, CrystalType.Fire);
                AddCrystal(32, 11, CrystalType.Fire);
                AddCrystal(30, 9, CrystalType.Fire);

                AddCrystal(6, 11, CrystalType.Water);
                AddCrystal(9, 9, CrystalType.Water);
                AddCrystal(33, 9, CrystalType.Water);
                break;

            case 2:
                AddCrystal(3, 12, CrystalType.Water);
                AddCrystal(6, 10, CrystalType.Water);
                AddCrystal(11, 9, CrystalType.Water);

                AddCrystal(36, 12, CrystalType.Fire);
                AddCrystal(35, 10, CrystalType.Fire);
                AddCrystal(28, 9, CrystalType.Fire);
                break;

            case 3:
                AddCrystal(1, 12, CrystalType.Fire);
                AddCrystal(10, 6, CrystalType.Fire);
                AddCrystal(22, 5, CrystalType.Fire);
                AddCrystal(19, 4, CrystalType.Fire);

                AddCrystal(28, 7, CrystalType.Water);
                AddCrystal(34, 6, CrystalType.Water);
                AddCrystal(37, 12, CrystalType.Water);
                AddCrystal(15, 8, CrystalType.Water);
                break;
        }
    }

    private void AddCrystal(int tileX, int tileY, CrystalType type)
    {
        float x = tileX * TileSize + 8;
        float y = tileY * TileSize - 20;

        Crystals.Add(new Crystal(x, y, type));
    }

    // =========================
    // ДВЕРИ
    // =========================

    private void GenerateDoors()
    {
        float doorY;

        if (Level == 2)
            doorY = 12 * TileSize - Door.Height;
        else
            doorY = 13 * TileSize - Door.Height;

        Doors.Add(new Door(8, doorY, CrystalType.Water));

        Doors.Add(new Door(
            Width * TileSize - Door.Width - 8,
            doorY,
            CrystalType.Fire));
    }

    // =========================
    // ДВИЖУЩИЕСЯ ПЛАТФОРМЫ
    // =========================

    private void GenerateMovingPlatforms()
    {
        switch (Level)
        {
            case 1:
                // На первом уровне движущихся платформ нет.
                break;

            case 2:
                // Оставлены две платформы.
                // Самая левая платформа удалена.

                MovingPlatforms.Add(new MovingPlatform(
                    18 * TileSize,
                    21 * TileSize,
                    11 * TileSize,
                    2 * TileSize,
                    45f));

                MovingPlatforms.Add(new MovingPlatform(
                    28 * TileSize,
                    31 * TileSize,
                    11 * TileSize,
                    2 * TileSize,
                    50f));
                break;

            case 3:
                // Нижний ярус движущихся платформ.
                MovingPlatforms.Add(new MovingPlatform(
                    3 * TileSize, 8 * TileSize,
                    12 * TileSize, 2 * TileSize, 70f));

                MovingPlatforms.Add(new MovingPlatform(
                    11 * TileSize, 17 * TileSize,
                    12 * TileSize, 2 * TileSize, 75f));

                MovingPlatforms.Add(new MovingPlatform(
                    20 * TileSize, 26 * TileSize,
                    12 * TileSize, 2 * TileSize, 70f));

                MovingPlatforms.Add(new MovingPlatform(
                    28 * TileSize, 34 * TileSize,
                    12 * TileSize, 2 * TileSize, 75f));

                // Средняя платформа.
                MovingPlatforms.Add(new MovingPlatform(
                    15 * TileSize, 22 * TileSize,
                    7 * TileSize, 2 * TileSize, 55f));

                // Дополнительные верхние платформы.
                MovingPlatforms.Add(new MovingPlatform(
                    6 * TileSize, 9 * TileSize,
                    8 * TileSize, 2 * TileSize, 45f));

                MovingPlatforms.Add(new MovingPlatform(
                    16 * TileSize, 19 * TileSize,
                    8 * TileSize, 2 * TileSize, 50f));

                MovingPlatforms.Add(new MovingPlatform(
                    26 * TileSize, 29 * TileSize,
                    8 * TileSize, 2 * TileSize, 45f));
                break;
        }
    }

    // =========================
    // ТОЧКИ ПОЯВЛЕНИЯ
    // =========================

    private void GenerateSpawnPoints()
    {
        float spawnY = 12 * TileSize - 28;

        FireSpawnX = 40;
        FireSpawnY = spawnY;

        WaterSpawnX = Width * TileSize - 72;
        WaterSpawnY = spawnY;
    }
}
