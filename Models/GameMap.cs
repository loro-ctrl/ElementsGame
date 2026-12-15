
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
        Level = level;

        Width = 25;
        Height = 15;

        Tiles = new TileType[Height, Width];

        GenerateLevel();
        GenerateCrystals();
        GenerateDoors();
    }

    private void GenerateLevel()
    {
        // Нижняя поверхность
        for (int x = 0; x < Width; x++)
        {
            Tiles[Height - 1, x] = TileType.Ground;
        }

        // Лава
        for (int x = 8; x < 12; x++)
        {
            Tiles[Height - 2, x] = TileType.Lava;
        }

        // Вода
        for (int x = 14; x < 18; x++)
        {
            Tiles[Height - 2, x] = TileType.Water;
        }

        switch (Level)
        {
            case 1:
                // Первый уровень — исходная карта
                AddPlatform(3, 10, 5);
                AddPlatform(10, 7, 5);
                AddPlatform(17, 10, 5);
                break;

            case 2:
                // Второй уровень
                AddPlatform(2, 11, 5);
                AddPlatform(7, 9, 4);
                AddPlatform(12, 7, 5);
                AddPlatform(18, 9, 5);
                AddPlatform(5, 5, 4);
                break;

            case 3:
                // Третий уровень
                AddPlatform(2, 10, 4);
                AddPlatform(7, 7, 4);
                AddPlatform(11, 10, 4);
                AddPlatform(15, 7, 4);
                AddPlatform(19, 10, 4);
                AddPlatform(9, 4, 5);
                break;

            default:
                AddPlatform(3, 10, 5);
                AddPlatform(10, 7, 5);
                AddPlatform(17, 10, 5);
                break;
        }
    }

    private void AddPlatform(int startX, int row, int length)
    {
        for (int x = startX; x < startX + length && x < Width; x++)
        {
            if (row >= 0 && row < Height - 1)
            {
                Tiles[row, x] = TileType.Stone;
            }
        }
    }

    private void GenerateCrystals()
    {
        switch (Level)
        {
            case 1:
                Crystals.Add(new Crystal(5 * TileSize + 8, 13 * TileSize - 20, CrystalType.Fire));
                Crystals.Add(new Crystal(10 * TileSize + 8, 13 * TileSize - 20, CrystalType.Fire));
                Crystals.Add(new Crystal(16 * TileSize + 8, 13 * TileSize - 20, CrystalType.Water));
                Crystals.Add(new Crystal(20 * TileSize + 8, 13 * TileSize - 20, CrystalType.Water));
                break;

            case 2:
                Crystals.Add(new Crystal(3 * TileSize + 8, 13 * TileSize - 20, CrystalType.Fire));
                Crystals.Add(new Crystal(11 * TileSize + 8, 13 * TileSize - 20, CrystalType.Fire));
                Crystals.Add(new Crystal(17 * TileSize + 8, 13 * TileSize - 20, CrystalType.Water));
                Crystals.Add(new Crystal(21 * TileSize + 8, 13 * TileSize - 20, CrystalType.Water));
                break;

            case 3:
                Crystals.Add(new Crystal(4 * TileSize + 8, 13 * TileSize - 20, CrystalType.Fire));
                Crystals.Add(new Crystal(9 * TileSize + 8, 13 * TileSize - 20, CrystalType.Fire));
                Crystals.Add(new Crystal(18 * TileSize + 8, 13 * TileSize - 20, CrystalType.Water));
                Crystals.Add(new Crystal(22 * TileSize + 8, 13 * TileSize - 20, CrystalType.Water));
                break;
        }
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
}
