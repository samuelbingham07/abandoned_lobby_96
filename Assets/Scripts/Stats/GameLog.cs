using System;
using System.Collections.Generic;

public class GameLog
{
    public readonly List<GameResult> Games = new List<GameResult>();

    public void Add(GameResult game)
    {
        Games.Add(game);
    }

    public List<GameResult> Recent(int count)
    {
        int start = Math.Max(0, Games.Count - count);
        return Games.GetRange(start, Games.Count - start);
    }
}
