using System.Numerics;   // I need this for Vector2

public struct InputCommand
{
    public int Tick;   // Tick index
    public Vector2 MoveDir;   // Direction of movement (-1 to 1)
    public bool DashPressed;
    public bool MeleePressed;

    public InputCommand(int tick, Vector2 moveDir, bool dash, bool melee)
    {
        Tick = tick;
        MoveDir = moveDir;
        DashPressed = dash;
        MeleePressed = melee;
    }
}