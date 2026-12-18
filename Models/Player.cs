
namespace ElementsGame.Models;

public class Player
{
    public float X { get; set; }
    public float Y { get; set; }

    public float VelocityX { get; set; }
    public float VelocityY { get; set; }

    public float Width { get; } = 24;
    public float Height { get; } = 28;

    public bool IsOnGround { get; set; }

    public System.Windows.Input.Key LeftKey { get; }
    public System.Windows.Input.Key RightKey { get; }
    public System.Windows.Input.Key JumpKey { get; }

    public Player(
        float x,
        float y,
        System.Windows.Input.Key leftKey,
        System.Windows.Input.Key rightKey,
        System.Windows.Input.Key jumpKey)
    {
        X = x;
        Y = y;

        LeftKey = leftKey;
        RightKey = rightKey;
        JumpKey = jumpKey;
    }
}
