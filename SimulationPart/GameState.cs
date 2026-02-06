using System.Collections.Generic;

public class GameState()
{
    public Dictionary<int, Player> Players = new();

    public GameState Clone()
    {
        var clone = new GameState();
        foreach(var kvp in Players)
        {
            clone.Players[kvp.Key] = kvp.Value.Clone();
        }
        return clone;
    }
}