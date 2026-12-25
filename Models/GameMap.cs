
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

    // УРОВЕНЬ 1

    private void GenerateTemple()
    {
        AddGround(0, 12);
        AddGround(17, 7);
        AddGround(29, 11);

        AddPit(13, 3, TileType.Lava);
        AddPit(25, 3, TileType.Water);

        AddPlatform(5, 11, 4);
        AddPlatform(18, 11, 4);
        AddPlatform(31, 11, 4);

        AddPlatform(8, 9, 3);
        AddPlatform(29, 9, 3);
    }

    // УРОВЕНЬ 2

    private void GenerateVolcano()
    {
        AddGround(0, 8);
        AddGround(13, 5);
        AddGround(23, 5);
        AddGround(33, 7);

        AddPit(9, 3, TileType.Lava);
        AddPit(19, 3, TileType.Water);
        AddPit(29, 3, TileType.Lava);

        AddPlatform(0, 12, 8);
        AddPlatform(32, 12, 8);

        AddPlatform(5, 10, 4);
        AddPlatform(14, 10, 4);
        AddPlatform(23, 10, 4);
        AddPlatform(33, 10, 4);

        AddPlatform(10, 9, 4);
        AddPlatform(26, 9, 4);
    }

    // УРОВЕНЬ 3

    private void GenerateSanctuary()
    {
        AddGround(0, 3);
        AddGround(9, 1);
        AddGround(17, 1);
        AddGround(24, 1);
        AddGround(32, 1);
        AddGround(39, 1);

        AddPit(4, 4, TileType.Water);
        AddPit(11, 5, TileType.Lava);
        AddPit(19, 4, TileType.Water);
        AddPit(26, 5, TileType.Lava);
        AddPit(34, 4, TileType.Water);

        // Площадка возле двери Воды
        AddPlatform(0, 12, 3);

        // Средний ярус
        AddPlatform(8, 10, 3);
        AddPlatform(17, 10, 3);
        AddPlatform(27, 10, 3);

        // Верхний ярус
        AddPlatform(3, 7, 3);
        AddPlatform(13, 6, 3);
        AddPlatform(22, 6, 4);
        AddPlatform(32, 6, 3);
    }

    // ОБЩИЕ МЕТОДЫ КАРТЫ

    private void AddGround(int startX, int length)
    {
        for (int x = startX; x < startX + length; x++)
        {
            if (x >= 0 && x < Width)
                Tiles[13, x] = TileType.Ground;
        }
    }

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
                AddCrystal(6, 12, CrystalType.Fire);
                AddCrystal(10, 6, CrystalType.Fire);
                AddCrystal(22, 5, CrystalType.Fire);
                AddCrystal(19, 4, CrystalType.Fire);

                AddCrystal(28, 7, CrystalType.Water);
                AddCrystal(35, 6, CrystalType.Water);
                AddCrystal(31, 12, CrystalType.Water);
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

    private void GenerateDoors()
    {
        float waterDoorY;
        float fireDoorY;

        if (Level == 1)
        {
            waterDoorY = 13 * TileSize - Door.Height;
            fireDoorY = 13 * TileSize - Door.Height;
        }
        else if (Level == 2)
        {
            waterDoorY = 12 * TileSize - Door.Height;
            fireDoorY = 12 * TileSize - Door.Height;
        }
        else
        {
            waterDoorY = 12 * TileSize - Door.Height;
            fireDoorY = 13 * TileSize - Door.Height;
        }

        Doors.Add(new Door(8, waterDoorY, CrystalType.Water));

        Doors.Add(new Door(
            Width * TileSize - Door.Width - 8,
            fireDoorY,
            CrystalType.Fire));
    }

    private void GenerateMovingPlatforms()
    {
        switch (Level)
        {
            case 1:
                // Без движущихся платформ.
                break;

            case 2:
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
                // НИЖНИЕ ПЛАТФОРМЫ

                MovingPlatforms.Add(new MovingPlatform(
                    3 * TileSize,
                    6 * TileSize,
                    12 * TileSize,
                    2 * TileSize,
                    45f));

                MovingPlatforms.Add(new MovingPlatform(
                    10 * TileSize,
                    14 * TileSize,
                    12 * TileSize,
                    2 * TileSize,
                    45f));

                MovingPlatforms.Add(new MovingPlatform(
                    18 * TileSize,
                    21 * TileSize,
                    12 * TileSize,
                    2 * TileSize,
                    45f));

                MovingPlatforms.Add(new MovingPlatform(
                    25 * TileSize,
                    29 * TileSize,
                    12 * TileSize,
                    2 * TileSize,
                    45f));

                MovingPlatforms.Add(new MovingPlatform(
                    33 * TileSize,
                    36 * TileSize,
                    12 * TileSize,
                    2 * TileSize,
                    45f));

                // ВЕРХНИЕ ПЛАТФОРМЫ

                MovingPlatforms.Add(new MovingPlatform(
                    6 * TileSize,
                    11 * TileSize,
                    8 * TileSize,
                    2 * TileSize,
                    40f));

                MovingPlatforms.Add(new MovingPlatform(
                    16 * TileSize,
                    20 * TileSize,
                    8 * TileSize,
                    2 * TileSize,
                    40f));

                MovingPlatforms.Add(new MovingPlatform(
                    26 * TileSize,
                    30 * TileSize,
                    8 * TileSize,
                    2 * TileSize,
                    40f));

                break;
        }
    }

    // ТОЧКИ СПАВНА

    private void GenerateSpawnPoints()
    {
        // Высота появления рассчитана под хитбокс персонажа 32 пикселя.
        // Нижняя граница персонажа совпадает с верхом платформы
        // на 2-м и 3-м уровнях.

        float spawnY = 12 * TileSize - 32;

        FireSpawnX = 40;
        FireSpawnY = spawnY;

        WaterSpawnX = Width * TileSize - 72;
        WaterSpawnY = spawnY;
    }
}
