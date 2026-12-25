
namespace ElementsGame.Models;

public class Crystal
{
    public float X { get; set; }
    public float Y { get; set; }

    public CrystalType Type { get; }

    public bool IsCollected { get; set; }

    public const float Size = 16f;

    public Crystal(float x, float y, CrystalType type)
    {
        X = x;
        Y = y;
        Type = type;
        IsCollected = false;
    }
}

public enum CrystalType
{
    Fire,
    Water
}
