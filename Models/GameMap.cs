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
        GenerateMovingPlatforms();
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

    // Уровень 1 — Затерянный храм (многоэтажный, чистый дизайн)
    private void GenerateTemple()
    {
        // Утопленные ямы (жидкость 1 клетка, под ней пол)
        AddPit(6, 4, TileType.Lava);    // левая лава
        AddPit(17, 5, TileType.Water);  // центральная вода
        AddPit(29, 4, TileType.Lava);   // правая лава

        // === Этаж 0 (низ) — стартовые площадки ===
        // Пол уже есть на row 14; над ямами ходим по краям
        AddPlatform(0, 12, 5);     // старт огня
        AddPlatform(11, 12, 5);
        AddPlatform(23, 12, 5);
        AddPlatform(34, 12, 5);    // старт воды

        // === Этаж 1 ===
        AddPlatform(3, 10, 4);
        AddPlatform(12, 10, 5);
        AddPlatform(22, 10, 5);
        AddPlatform(32, 10, 4);

        // === Этаж 2 ===
        AddPlatform(1, 8, 4);
        AddPlatform(10, 8, 5);
        AddPlatform(20, 8, 5);
        AddPlatform(30, 8, 5);

        // === Этаж 3 (верх) — кристаллы ===
        AddPlatform(4, 6, 5);
        AddPlatform(14, 5, 5);
        AddPlatform(24, 6, 5);
        AddPlatform(33, 5, 4);

        // Вертикальные «лестницы»-перемычки между этажами
        AddPlatform(8, 11, 2);
        AddPlatform(18, 11, 2);
        AddPlatform(28, 11, 2);

        AddPlatform(7, 9, 2);
        AddPlatform(17, 9, 2);
        AddPlatform(27, 9, 2);

        AddPlatform(9, 7, 2);
        AddPlatform(19, 7, 2);
        AddPlatform(29, 7, 2);
    }

    // Уровень 2 — Сердце вулкана (средняя сложность)
    private void GenerateVolcano()
    {
        AddPit(4, 5, TileType.Lava);
        AddPit(12, 6, TileType.Water);
        AddPit(21, 5, TileType.Lava);
        AddPit(30, 6, TileType.Water);
        AddPit(36, 3, TileType.Lava);

        // Нижние островки — уже и разрозненнее.
        AddPlatform(1, 13, 3);
        AddPlatform(9, 13, 3);
        AddPlatform(17, 13, 3);
        AddPlatform(26, 13, 3);
        AddPlatform(34, 13, 4);

        // Средний ярус.
        AddPlatform(3, 11, 2);
        AddPlatform(7, 10, 3);
        AddPlatform(12, 11, 2);
        AddPlatform(16, 9, 3);
        AddPlatform(21, 11, 2);
        AddPlatform(25, 10, 3);
        AddPlatform(30, 11, 2);
        AddPlatform(34, 9, 3);

        // Верхний ярус — требует точных прыжков.
        AddPlatform(5, 8, 2);
        AddPlatform(10, 7, 3);
        AddPlatform(18, 8, 2);
        AddPlatform(23, 7, 3);
        AddPlatform(31, 8, 2);
    }

    // Уровень 3 — Затонувшее святилище (высокая сложность)
    private void GenerateSanctuary()
    {
        AddPit(3, 4, TileType.Water);
        AddPit(10, 5, TileType.Lava);
        AddPit(18, 4, TileType.Water);
        AddPit(25, 5, TileType.Lava);
        AddPit(33, 4, TileType.Water);

        // Нижние островки.
        AddPlatform(0, 13, 3);
        AddPlatform(7, 13, 3);
        AddPlatform(14, 13, 3);
        AddPlatform(22, 13, 3);
        AddPlatform(29, 13, 3);
        AddPlatform(36, 13, 3);

        // Средний ярус — более разрозненный.
        AddPlatform(2, 11, 2);
        AddPlatform(6, 10, 2);
        AddPlatform(11, 11, 2);
        AddPlatform(15, 9, 3);
        AddPlatform(20, 11, 2);
        AddPlatform(24, 10, 2);
        AddPlatform(28, 11, 2);
        AddPlatform(32, 9, 3);
        AddPlatform(37, 11, 2);

        // Верхние уровни.
        AddPlatform(4, 8, 2);
        AddPlatform(9, 7, 3);
        AddPlatform(16, 8, 2);
        AddPlatform(21, 6, 3);   // самая высокая
        AddPlatform(27, 8, 2);
        AddPlatform(33, 7, 3);

        // Центральная верхняя перемычка для финальных кристаллов.
        AddPlatform(18, 5, 4);
    }

    // Создаёт утопленную яму: жидкость 1 клетка высотой, под ней пол.
    private void AddPit(int startX, int length, TileType liquid)
    {
        for (int x = startX; x < startX + length; x++)
        {
            if (x < 0 || x >= Width)
                continue;

            // Пол под жидкостью остаётся.
            Tiles[14, x] = TileType.Ground;

            // Жидкость только в одной клетке над полом.
            Tiles[13, x] = liquid;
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
                // Огонь — левая и центральная верхняя зона
                AddCrystal(2, 7, CrystalType.Fire);
                AddCrystal(12, 4, CrystalType.Fire);
                AddCrystal(16, 4, CrystalType.Fire);
                // Вода — правая и центральная верхняя зона
                AddCrystal(25, 5, CrystalType.Water);
                AddCrystal(34, 4, CrystalType.Water);
                AddCrystal(36, 4, CrystalType.Water);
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
        // Двери стоят на нижнем этаже (платформы row 12 → верх = 384)
        float doorY = 12 * TileSize - Door.Height + 4;

        Doors.Add(new Door(
            8,
            doorY,
            CrystalType.Fire));

        Doors.Add(new Door(
            Width * TileSize - Door.Width - 8,
            doorY,
            CrystalType.Water));
    }

    private void GenerateMovingPlatforms()
    {
        switch (Level)
        {
            case 1:
                // Одна платформа слева — подъём к верхнему этажу огня
                MovingPlatforms.Add(new MovingPlatform(
                    startX: 6 * TileSize,
                    endX: 11 * TileSize,
                    y: 7 * TileSize,
                    width: 2 * TileSize,
                    speed: 50f));

                // Одна платформа справа — подъём к верхнему этажу воды
                MovingPlatforms.Add(new MovingPlatform(
                    startX: 27 * TileSize,
                    endX: 32 * TileSize,
                    y: 7 * TileSize,
                    width: 2 * TileSize,
                    speed: 50f));
                break;

            case 2:
                MovingPlatforms.Add(new MovingPlatform(
                    startX: 8 * TileSize,
                    endX: 15 * TileSize,
                    y: 8 * TileSize,
                    width: 3 * TileSize,
                    speed: 70f));

                MovingPlatforms.Add(new MovingPlatform(
                    startX: 22 * TileSize,
                    endX: 30 * TileSize,
                    y: 7 * TileSize,
                    width: 3 * TileSize,
                    speed: 65f));
                break;

            case 3:
                MovingPlatforms.Add(new MovingPlatform(
                    startX: 6 * TileSize,
                    endX: 13 * TileSize,
                    y: 6 * TileSize,
                    width: 2.5f * TileSize,
                    speed: 80f));

                MovingPlatforms.Add(new MovingPlatform(
                    startX: 18 * TileSize,
                    endX: 26 * TileSize,
                    y: 4 * TileSize,
                    width: 3 * TileSize,
                    speed: 75f));

                MovingPlatforms.Add(new MovingPlatform(
                    startX: 29 * TileSize,
                    endX: 36 * TileSize,
                    y: 6 * TileSize,
                    width: 2.5f * TileSize,
                    speed: 70f));
                break;
        }
    }

    private void GenerateSpawnPoints()
    {
        // Старт на нижнем этаже (платформы row 12)
        float spawnY = 12 * TileSize - 28;

        FireSpawnX = 48;
        FireSpawnY = spawnY;

        WaterSpawnX = Width * TileSize - 80;
        WaterSpawnY = spawnY;
    }
}