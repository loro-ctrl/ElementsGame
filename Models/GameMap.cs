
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

    public GameMap(int level = 1)
    {
        Level = level < 1 ? 1 : level > 3 ? 3 : level;

        Width = 25;
        Height = 15;

        Tiles = new TileType[Height, Width];

        GenerateLevel();
        GenerateCrystals();
        GenerateDoors();
    }

    private void GenerateLevel()
    {
        // Основной пол.
        for (int x = 0; x < Width; x++)
            Tiles[14, x] = TileType.Ground;

        // Опасные участки на полу.
        switch (Level)
        {
            case 1:
                AddHazard(8, 13, 3, TileType.Lava);
                AddHazard(14, 13, 3, TileType.Water);

                // Невысокие платформы и ступени.
                AddPlatform(3, 12, 4);
                AddPlatform(7, 10, 4);
                AddPlatform(12, 12, 4);
                AddPlatform(16, 10, 4);
                AddPlatform(20, 12, 3);
                break;

            case 2:
                AddHazard(6, 13, 4, TileType.Lava);
                AddHazard(13, 13, 4, TileType.Water);
                AddHazard(20, 13, 2, TileType.Lava);

                // Более длинная лестница из платформ.
                AddPlatform(2, 12, 4);
                AddPlatform(5, 10, 4);
                AddPlatform(9, 12, 4);
                AddPlatform(12, 10, 4);
                AddPlatform(16, 12, 4);
                AddPlatform(19, 10, 4);
                break;

            case 3:
                AddHazard(5, 13, 3, TileType.Water);
                AddHazard(10, 13, 4, TileType.Lava);
                AddHazard(17, 13, 3, TileType.Water);
                AddHazard(21, 13, 2, TileType.Lava);

                // Самый сложный маршрут.
                AddPlatform(2, 12, 3);
                AddPlatform(5, 10, 3);
                AddPlatform(8, 12, 3);
                AddPlatform(11, 10, 3);
                AddPlatform(14, 12, 3);
                AddPlatform(17, 10, 3);
                AddPlatform(20, 12, 3);

                // Верхняя перемычка в центральной части.
                AddPlatform(10, 8, 4);
                break;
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

    private void AddHazard(int startX, int row, int length, TileType type)
    {
        for (int x = startX; x < startX + length; x++)
        {
            if (x >= 0 && x < Width && row >= 0 && row < Height)
                Tiles[row, x] = type;
        }
    }

    private void GenerateCrystals()
    {
        switch (Level)
        {
            case 1:
                AddCrystal(4, 13, CrystalType.Fire);
                AddCrystal(11, 13, CrystalType.Fire);
                AddCrystal(18, 13, CrystalType.Water);
                AddCrystal(22, 13, CrystalType.Water);
                break;

            case 2:
                AddCrystal(3, 13, CrystalType.Fire);
                AddCrystal(10, 13, CrystalType.Fire);
                AddCrystal(17, 13, CrystalType.Water);
                AddCrystal(22, 13, CrystalType.Water);
                break;

            case 3:
                AddCrystal(3, 13, CrystalType.Fire);
                AddCrystal(9, 13, CrystalType.Fire);
                AddCrystal(16, 13, CrystalType.Water);
                AddCrystal(22, 13, CrystalType.Water);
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
        Doors.Add(new Door(0, 400, CrystalType.Fire));
        Doors.Add(new Door(
            Width * TileSize - Door.Width,
            400,
            CrystalType.Water));
    }
}
