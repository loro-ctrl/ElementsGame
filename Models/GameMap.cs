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
        // Базовый пол на row 13. Ямы пробивают его и кладут жидкость НИЖЕ (row 14).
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

    // Уровень 1 — мало статики, путь через движущиеся платформы
    private void GenerateTemple()
    {
        AddPit(7, 5, TileType.Lava);
        AddPit(17, 6, TileType.Water);
        AddPit(28, 5, TileType.Lava);

        // Низ: только стартовые островки (между ними — ямы)
        AddPlatform(0, 12, 5);   // старт огня
        AddPlatform(34, 12, 5);  // старт воды

        // Середина: редкие островки
        AddPlatform(12, 10, 4);
        AddPlatform(22, 10, 4);

        // Верх: кристаллы
        AddPlatform(3, 7, 4);
        AddPlatform(16, 6, 5);
        AddPlatform(30, 7, 4);
    }

    // Уровень 2
    private void GenerateVolcano()
    {
        AddPit(5, 5, TileType.Lava);
        AddPit(13, 5, TileType.Water);
        AddPit(22, 5, TileType.Lava);
        AddPit(31, 5, TileType.Water);

        // Низ
        AddPlatform(0, 12, 4);
        AddPlatform(36, 12, 3);

        // Середина — островки
        AddPlatform(10, 10, 3);
        AddPlatform(20, 10, 3);
        AddPlatform(30, 10, 3);

        // Верх
        AddPlatform(4, 7, 3);
        AddPlatform(15, 6, 4);
        AddPlatform(26, 7, 3);
        AddPlatform(34, 6, 3);
    }

    // Уровень 3
    private void GenerateSanctuary()
    {
        AddPit(4, 4, TileType.Water);
        AddPit(11, 5, TileType.Lava);
        AddPit(19, 4, TileType.Water);
        AddPit(26, 5, TileType.Lava);
        AddPit(34, 4, TileType.Water);

        // Низ
        AddPlatform(0, 12, 3);
        AddPlatform(37, 12, 2);

        // Середина
        AddPlatform(8, 10, 3);
        AddPlatform(17, 10, 3);
        AddPlatform(27, 10, 3);

        // Верх
        AddPlatform(3, 7, 3);
        AddPlatform(13, 6, 3);
        AddPlatform(22, 5, 4);
        AddPlatform(32, 6, 3);
    }

    // Яма: жидкость ПОД уровнем пола (row 14), пол над ней убирается,
    // по краям — каменные стенки.
    private void AddPit(int startX, int length, TileType liquid)
    {
        int left = startX - 1;
        int right = startX + length;

        // Боковые стенки (на уровне пола)
        if (left >= 0 && left < Width)
            Tiles[13, left] = TileType.Stone;
        if (right >= 0 && right < Width)
            Tiles[13, right] = TileType.Stone;

        for (int x = startX; x < startX + length; x++)
        {
            if (x < 0 || x >= Width)
                continue;

            // Убираем пол — образуется провал
            Tiles[13, x] = TileType.Empty;

            // Жидкость строго под землёй
            Tiles[14, x] = liquid;
        }
    }

    private void AddPlatform(int startX, int row, int length)
    {
        for (int x = startX; x < startX + length; x++)
        {
            if (x < 0 || x >= Width || row < 0 || row >= Height)
                continue;

            Tiles[row, x] = TileType.Stone;

            // Не даём блокам складываться в 2+ этажа:
            // убираем землю сразу под платформой (жидкость не трогаем).
            if (row + 1 < Height && Tiles[row + 1, x] == TileType.Ground)
                Tiles[row + 1, x] = TileType.Empty;
        }
    }

    private void GenerateCrystals()
    {
        switch (Level)
        {
            case 1:
                AddCrystal(4, 6, CrystalType.Fire);
                AddCrystal(17, 5, CrystalType.Fire);
                AddCrystal(19, 5, CrystalType.Fire);
                AddCrystal(31, 6, CrystalType.Water);
                AddCrystal(33, 6, CrystalType.Water);
                AddCrystal(18, 9, CrystalType.Water);
                break;

            case 2:
                AddCrystal(2, 12, CrystalType.Fire);
                AddCrystal(8, 9, CrystalType.Fire);
                AddCrystal(17, 8, CrystalType.Fire);
                AddCrystal(26, 9, CrystalType.Water);
                AddCrystal(35, 8, CrystalType.Water);
                AddCrystal(32, 10, CrystalType.Water);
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

    private void GenerateDoors()
    {
        float doorY = 12 * TileSize - Door.Height + 4;

        Doors.Add(new Door(8, doorY, CrystalType.Fire));
        Doors.Add(new Door(Width * TileSize - Door.Width - 8, doorY, CrystalType.Water));
    }

    private void GenerateMovingPlatforms()
    {
        switch (Level)
        {
            case 1:
                // Нижний ярус — мосты через ямы
                MovingPlatforms.Add(new MovingPlatform(
                    5 * TileSize, 12 * TileSize, 12 * TileSize, 2.5f * TileSize, 55f));
                MovingPlatforms.Add(new MovingPlatform(
                    16 * TileSize, 23 * TileSize, 12 * TileSize, 2.5f * TileSize, 50f));
                MovingPlatforms.Add(new MovingPlatform(
                    26 * TileSize, 33 * TileSize, 12 * TileSize, 2.5f * TileSize, 55f));

                // Подъём наверх
                MovingPlatforms.Add(new MovingPlatform(
                    8 * TileSize, 14 * TileSize, 8 * TileSize, 2 * TileSize, 45f));
                MovingPlatforms.Add(new MovingPlatform(
                    24 * TileSize, 30 * TileSize, 8 * TileSize, 2 * TileSize, 45f));
                break;

            case 2:
                MovingPlatforms.Add(new MovingPlatform(
                    4 * TileSize, 10 * TileSize, 12 * TileSize, 2.5f * TileSize, 60f));
                MovingPlatforms.Add(new MovingPlatform(
                    13 * TileSize, 20 * TileSize, 12 * TileSize, 2.5f * TileSize, 65f));
                MovingPlatforms.Add(new MovingPlatform(
                    23 * TileSize, 30 * TileSize, 12 * TileSize, 2.5f * TileSize, 60f));
                MovingPlatforms.Add(new MovingPlatform(
                    12 * TileSize, 18 * TileSize, 8 * TileSize, 2 * TileSize, 50f));
                break;

            case 3:
                MovingPlatforms.Add(new MovingPlatform(
                    3 * TileSize, 8 * TileSize, 12 * TileSize, 2 * TileSize, 70f));
                MovingPlatforms.Add(new MovingPlatform(
                    11 * TileSize, 17 * TileSize, 12 * TileSize, 2 * TileSize, 75f));
                MovingPlatforms.Add(new MovingPlatform(
                    20 * TileSize, 26 * TileSize, 12 * TileSize, 2 * TileSize, 70f));
                MovingPlatforms.Add(new MovingPlatform(
                    28 * TileSize, 34 * TileSize, 12 * TileSize, 2 * TileSize, 75f));
                MovingPlatforms.Add(new MovingPlatform(
                    15 * TileSize, 22 * TileSize, 7 * TileSize, 2 * TileSize, 55f));
                break;
        }
    }

    private void GenerateSpawnPoints()
    {
        float spawnY = 12 * TileSize - 28;

        FireSpawnX = 40;
        FireSpawnY = spawnY;

        WaterSpawnX = Width * TileSize - 72;
        WaterSpawnY = spawnY;
    }
}