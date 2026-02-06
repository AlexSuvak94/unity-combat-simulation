using System;
using System.Numerics;

class Program
{
    static void Main()
    {
        var tickManager = new TickManager();

        // Add a player
        tickManager.State.Players[1] = new Player(1, new Vector2(0, 0));

        // Simulate some ticks
        for (int i = 0; i < 10; i++)
        {
            // EXAMPLE INPUT: Move right every tick
            var input = new InputCommand(tickManager.CurrentTick, new Vector2(1, 0), false, false);
            tickManager.AddInput(input);

            tickManager.Tick();

            var player = tickManager.State.Players[1];
            Console.WriteLine($"Tick {tickManager.CurrentTick}: Player position {player.Position.X}, {player.Position.Y}");
        }
    }
}