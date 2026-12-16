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

    // Уровень 1 — Затерянный храм (ближе к оригинальному дизайну Fireboy & Watergirl)
    private void GenerateTemple()
    {
        // Ямы: лава слева и справа, вода в центре — классическое разделение путей.
        AddPit(5, 5, TileType.Lava);
        AddPit(15, 6, TileType.Water);
        AddPit(27, 5, TileType.Lava);

        // Нижний ярус — стартовые островки и переходы у пола
        AddPlatform(0, 13, 4);    // старт огня
        AddPlatform(10, 13, 4);
        AddPlatform(21, 13, 5);
        AddPlatform(33, 13, 6);   // старт воды

        // Средний ярус — основные платформы для перемещения
        AddPlatform(2, 11, 3);
        AddPlatform(7, 10, 3);
        AddPlatform(12, 11, 3);
        AddPlatform(18, 10, 4);
        AddPlatform(24, 11, 3);
        AddPlatform(29, 10, 3);
        AddPlatform(34, 11, 4);

        // Верхний ярус — кристаллы и более интересные прыжки
        AddPlatform(4, 8, 3);
        AddPlatform(10, 7, 4);
        AddPlatform(17, 8, 3);
        AddPlatform(23, 7, 4);
        AddPlatform(30, 8, 3);
        AddPlatform(35, 7, 3);

        // Ступеньки-перемычки
        AddPlatform(6, 12, 2);
        AddPlatform(14, 12, 2);
        AddPlatform(26, 12, 2);
        AddPlatform(9, 9, 2);
        AddPlatform(21, 9, 2);
        AddPlatform(28, 9, 2);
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
                // Огонь слева / вверху слева
                AddCrystal(3, 10, CrystalType.Fire);
                AddCrystal(11, 6, CrystalType.Fire);
                AddCrystal(18, 7, CrystalType.Fire);
                // Вода справа / вверху справа
                AddCrystal(25, 6, CrystalType.Water);
                AddCrystal(31, 7, CrystalType.Water);
                AddCrystal(36, 10, CrystalType.Water);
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
        Doors.Add(new Door(
            0,
            400,
            CrystalType.Fire));

        Doors.Add(new Door(
            Width * TileSize - Door.Width,
            400,
            CrystalType.Water));
    }

    private void GenerateMovingPlatforms()
    {
        switch (Level)
        {
            case 1:
                // Горизонтальная платформа над центральной водой
                MovingPlatforms.Add(new MovingPlatform(
                    startX: 15 * TileSize,
                    endX: 22 * TileSize,
                    y: 9 * TileSize,
                    width: 3 * TileSize,
                    speed: 55f));

                // Платформа слева для доступа к верхним кристаллам огня
                MovingPlatforms.Add(new MovingPlatform(
                    startX: 5 * TileSize,
                    endX: 10 * TileSize,
                    y: 6 * TileSize,
                    width: 2.5f * TileSize,
                    speed: 45f));

                // Платформа справа для воды
                MovingPlatforms.Add(new MovingPlatform(
                    startX: 28 * TileSize,
                    endX: 34 * TileSize,
                    y: 6 * TileSize,
                    width: 2.5f * TileSize,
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
        FireSpawnX = 64;
        FireSpawnY = 420;

        WaterSpawnX = Width * TileSize - 96;
        WaterSpawnY = 420;
    }
}