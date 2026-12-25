
using System.Windows.Input;

namespace ElementsGame.Models;

public class Player
{
    public float X { get; set; }
    public float Y { get; set; }

    public float VelocityX { get; set; }
    public float VelocityY { get; set; }

    // Ширина хитбокса соответствует ширине видимой части спрайта.
    public float Width { get; } = 44;

    // Высота хитбокса
    public float Height { get; } = 32;

    public bool IsOnGround { get; set; }

    public Key LeftKey { get; }
    public Key RightKey { get; }
    public Key JumpKey { get; }

    public Player(
        float x,
        float y,
        Key leftKey,
        Key rightKey,
        Key jumpKey)
    {
        X = x;
        Y = y;

        LeftKey = leftKey;
        RightKey = rightKey;
        JumpKey = jumpKey;
    }
}
