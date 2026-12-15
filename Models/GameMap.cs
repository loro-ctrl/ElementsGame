
using System.Collections.Generic;

namespace ElementsGame.Models;

public class GameMap
{
    public const int TileSize = 32;

    public int Width { get; }
    public int Height { get; }

    public TileType[,] Tiles { get; }

    public List<Crystal> Crystals { get; } = new();

    public List<Door> Doors { get; } = new();

    public GameMap()
    {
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

        // Каменные платформы
        for (int x = 3; x < 8; x++)
        {
            Tiles[10, x] = TileType.Stone;
        }

        for (int x = 10; x < 15; x++)
        {
            Tiles[7, x] = TileType.Stone;
        }

        for (int x = 17; x < 22; x++)
        {
            Tiles[10, x] = TileType.Stone;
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
    }

    private void GenerateCrystals()
    {
        // Красные кристаллы
        Crystals.Add(new Crystal(
            5 * TileSize + 8,
            13 * TileSize - 20,
            CrystalType.Fire));

        Crystals.Add(new Crystal(
            10 * TileSize + 8,
            13 * TileSize - 20,
            CrystalType.Fire));

        // Голубые кристаллы
        Crystals.Add(new Crystal(
            16 * TileSize + 8,
            13 * TileSize - 20,
            CrystalType.Water));

        Crystals.Add(new Crystal(
            20 * TileSize + 8,
            13 * TileSize - 20,
            CrystalType.Water));
    }

    private void GenerateDoors()
    {
        // Красная дверь слева
        Doors.Add(new Door(
            0,
            400,
            CrystalType.Fire));

        // Синяя дверь справа
        Doors.Add(new Door(
            Width * TileSize - Door.Width,
            400,
            CrystalType.Water));
    }
}
