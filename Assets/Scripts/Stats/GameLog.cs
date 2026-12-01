using System.Collections.Generic;
using UnityEngine;

public class GameLog
{
    public List<GameResult> games = new();

    public void Add(GameResult game)
    {
        games.Add(game);
    }

    public List<GameResult> Recent(int count)
    {
        int start = Mathf.Max(0, games.Count - count);
        return games.GetRange(start, games.Count - start);
    }
}
