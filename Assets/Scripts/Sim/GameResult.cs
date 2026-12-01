using System.Collections.Generic;

public class FightResult
{
    public int BotA;
    public int BotB;
    public int Winner;
    public float ChanceA;
}

public class GameResult
{
    public int GameNumber;
    public int PatchNumber;
    public int[] Comps;
    public float[] Powers;
    public int[] Wins;
    public int[] Placements;
    public List<FightResult> Fights = new List<FightResult>();
}
