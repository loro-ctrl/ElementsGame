
namespace ElementsGame.Models;

public class Door
{
    public float X { get; set; }
    public float Y { get; set; }

    public CrystalType Type { get; }

    public bool IsReached { get; set; }

    public const float Width = 32f;
    public const float Height = 48f;

    public Door(float x, float y, CrystalType type)
    {
        X = x;
        Y = y;
        Type = type;
        IsReached = false;
    }
}
