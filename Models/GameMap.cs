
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

    // Точки появления персонажей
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
        GenerateSpawnPoints();
    }

    private void GenerateLevel()
    {
        // Основной пол с настоящими отверстиями под жидкости.
        for (int x = 0; x < Width; x++)
            Tiles[14, x] = TileType.Ground;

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

    // Уровень 1 — Затерянный храм
    private void GenerateTemple()
    {
        // Глубокие углубления с опасными жидкостями.
        AddPit(7, 4, TileType.Lava);
        AddPit(17, 4, TileType.Water);
        AddPit(28, 4, TileType.Lava);

        // Нижние платформы.
        AddPlatform(3, 12, 4);
        AddPlatform(11, 12, 4);
        AddPlatform(21, 12, 4);
        AddPlatform(32, 12, 4);

        // Верхние уступы.
        AddPlatform(5, 10, 4);
        AddPlatform(13, 9, 4);
        AddPlatform(23, 10, 4);
        AddPlatform(33, 9, 3);

        // Дополнительные переходы.
        AddPlatform(9, 11, 2);
        AddPlatform(19, 11, 2);
        AddPlatform(29, 11, 2);
    }

    // Уровень 2 — Сердце вулкана
    private void GenerateVolcano()
    {
        AddPit(5, 5, TileType.Lava);
        AddPit(14, 5, TileType.Water);
        AddPit(23, 5, TileType.Lava);
        AddPit(33, 4, TileType.Water);

        // Нижние островки.
        AddPlatform(2, 12, 3);
        AddPlatform(10, 12, 3);
        AddPlatform(19, 12, 3);
        AddPlatform(29, 12, 3);
        AddPlatform(36, 12, 3);

        // Ступени.
        AddPlatform(4, 10, 3);
        AddPlatform(8, 9, 3);
        AddPlatform(12, 10, 3);
        AddPlatform(17, 9, 3);
        AddPlatform(21, 10, 3);
        AddPlatform(26, 9, 3);
        AddPlatform(31, 10, 3);
        AddPlatform(35, 9, 3);
    }

    // Уровень 3 — Затонувшее святилище
    private void GenerateSanctuary()
    {
        AddPit(6, 5, TileType.Water);
        AddPit(15, 5, TileType.Lava);
        AddPit(24, 5, TileType.Water);
        AddPit(34, 5, TileType.Lava);

        // Нижние островки.
        AddPlatform(2, 12, 4);
        AddPlatform(11, 12, 3);
        AddPlatform(20, 12, 3);
        AddPlatform(29, 12, 3);
        AddPlatform(37, 12, 2);

        // Многоуровневые платформы.
        AddPlatform(4, 10, 3);
        AddPlatform(9, 9, 3);
        AddPlatform(13, 10, 3);
        AddPlatform(18, 8, 4);
        AddPlatform(23, 10, 3);
        AddPlatform(27, 9, 3);
        AddPlatform(32, 10, 3);
        AddPlatform(36, 9, 3);

        // Верхняя центральная перемычка.
        AddPlatform(18, 6, 4);
    }

    // Создаёт яму: убирает пол и размещает жидкость на дне.
    private void AddPit(int startX, int length, TileType liquid)
    {
        for (int x = startX; x < startX + length; x++)
        {
            if (x < 0 || x >= Width)
                continue;

            // Убираем обычный пол.
            Tiles[14, x] = TileType.Empty;

            // Жидкость на дне ямы.
            Tiles[13, x] = liquid;
            Tiles[14, x] = liquid;
        }
    }

    private void AddPlatform(int startX, int row, int length)
    {
        for (int x = startX; x < startX + length; x++)
        {
            if (x >= 0 && x < Width && row >= 0 && row < Height)
                Tiles[row, x] = TileType.Stone;
        }
    }

    private void GenerateCrystals()
    {
        switch (Level)
        {
            case 1:
                AddCrystal(4, 11, CrystalType.Fire);
                AddCrystal(13, 8, CrystalType.Fire);
                AddCrystal(24, 9, CrystalType.Water);
                AddCrystal(34, 8, CrystalType.Water);
                break;

            case 2:
                AddCrystal(3, 11, CrystalType.Fire);
                AddCrystal(9, 8, CrystalType.Fire);
                AddCrystal(27, 8, CrystalType.Water);
                AddCrystal(36, 8, CrystalType.Water);
                break;

            case 3:
                AddCrystal(3, 11, CrystalType.Fire);
                AddCrystal(19, 7, CrystalType.Fire);
                AddCrystal(27, 8, CrystalType.Water);
                AddCrystal(37, 8, CrystalType.Water);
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
        Doors.Add(new Door(
            0,
            400,
            CrystalType.Fire));

        Doors.Add(new Door(
            Width * TileSize - Door.Width,
            400,
            CrystalType.Water));
    }

    private void GenerateSpawnPoints()
    {
        FireSpawnX = 64;
        FireSpawnY = 420;

        WaterSpawnX = Width * TileSize - 96;
        WaterSpawnY = 420;
    }
}
