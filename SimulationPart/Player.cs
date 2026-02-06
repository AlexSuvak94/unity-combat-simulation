using System.Numerics;

public class Player
{
    public int ID;
    public Vector2 Position;
    public Vector2 Velocity;
    public bool IsDashing;
    public bool IsAttacking;
    public int DashCooldown;   // In ticks
    public int MeleeCooldown;   // In ticks

    public const float MoveSpeed = 0.1f;   // Units per tick
    public const float DashSpeed = 0.3f;   // Units per tick
    public const int DashDuration = 5;   // Ticks
    public const int DashCooldownTicks = 20;
    public const int MeleeCooldownTicks = 10;

    private int dashTicksLeft;

    public Player(int id, Vector2 startPos)
    {
        ID = id;
        Position = startPos;
        Velocity = Vector2.Zero;
        IsDashing = false;
        IsAttacking = false;
        DashCooldown = 0;
        MeleeCooldown = 0;
        dashTicksLeft = 0;
    }

    public void ApplyInput(InputCommand input)
    {
        // Movement stuff
        if(!IsDashing)
        {
            Velocity = input.MoveDir * MoveSpeed;
        }

        // Dash stuff
        if(input.DashPressed && DashCooldown == 0 && !IsDashing)
        {
            IsDashing = true;
            dashTicksLeft = DashDuration;
            DashCooldown = DashCooldownTicks;
            Velocity = input.MoveDir * DashSpeed;
        }

        // Melee stuff
        if(input.MeleePressed && MeleeCooldown == 0)
        {
            IsAttacking = true;
            MeleeCooldown = MeleeCooldownTicks;
        }
    }

    public void Tick()
    {
        // Update position
        Position += Velocity;

        // Handle dash duration
        if (IsDashing)
        {
            dashTicksLeft--;
            if (dashTicksLeft <= 0)
            {
                IsDashing = false;
                Velocity = Vector2.Zero;
            }
        }

        // Cooldowns
        if (DashCooldown > 0) DashCooldown--;
        if (MeleeCooldown > 0) MeleeCooldown--;

        // Reset attack after 1 tick
        if (IsAttacking) IsAttacking = false;
    }

    public Player Clone()
    {
        return new Player(ID, Position)
        {
            Velocity = Velocity,
            IsDashing = IsDashing,
            IsAttacking = IsAttacking,
            DashCooldown = DashCooldown,
            MeleeCooldown = MeleeCooldown,
            dashTicksLeft = dashTicksLeft
        };
    }
}