using System.Collections.Generic;

[System.Serializable]
public class GameResult
{
    public int gameNumber;
    public int patchNumber;
    public List<int> comps = new();
    public List<int> wins = new();
}
