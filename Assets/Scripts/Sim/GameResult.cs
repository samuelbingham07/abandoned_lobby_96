using System.Collections.Generic;

public class FightResult
{
    public int botA;
    public int botB;
    public int winner;
    public float chanceA;
}

public class GameResult
{
    public int gameNumber;
    public int patchNumber;
    public int[] comps;
    public float[] powers;
    public int[] wins;
    public int[] placements;
    public List<FightResult> fights = new();
}
