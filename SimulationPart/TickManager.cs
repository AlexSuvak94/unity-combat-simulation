using System;
using System.Collections.Generic;

public class TickManager
{
    public int CurrentTick = 0;
    public int TickRate = 60;   // Ticks per second
    public float TickTime => 1f / TickRate;

    public GameState State = new();
    private Dictionary<int, List<InputCommand>> inputBuffer = new();

    // History for rollback
    private Dictionary<int, GameState> stateHistory = new();
    private int historySize = 200;   // Last 200 ticks

    public void AddInput(InputCommand input)
    {
        if(!inputBuffer.ContainsKey(input.Tick))
            inputBuffer[input.Tick] = new List<InputCommand>();

        inputBuffer[input.Tick].Add(input);
    }

    public void Tick()
    {
        // Apply inputs for this tick
        if(inputBuffer.ContainsKey(CurrentTick))
        {
            foreach (var input in inputBuffer[CurrentTick])
            {
                if(State.Players.TryGetValue(input.Tick % 100, out var player))
                {
                    player.ApplyInput(input);
                }
            }
        }

        // Update all players
        foreach (var player in State.Players.Values)
        {
            player.Tick();
        }

        // Save snapshot for rollback
        stateHistory[CurrentTick] = State.Clone();
        if(stateHistory.Count > historySize)
        {
            // Remove oldest history
            int oldestTick = CurrentTick - historySize;
            stateHistory.Remove(oldestTick);
        }

        CurrentTick++;
    }

    public void Rollback(int tick)
    {
        if(stateHistory.TryGetValue(tick, out var snapshot))
        {
            State = snapshot.Clone();

            // Reapply inputs from tick+1 to CurrentTick-1
            for (int t = tick+1; t < CurrentTick; t++)
            {
                if(inputBuffer.ContainsKey(t))
                {
                    foreach (var input in inputBuffer[t])
                    {
                        if(State.Players.TryGetValue(input.Tick % 100, out var player))
                        {
                            player.ApplyInput(input);
                        }
                    }
                }

                foreach (var player in State.Players.Values)
                {
                    player.Tick();
                }
            }
        }
    }
}