using System.Collections.Generic;

public class CompStats
{
    public int compIndex;
    public string compName;
    public int picks;
    public float pickRate;
    public float averagePlacement;
    public float topOneRate;
    public string tier;
}

public static class StatsTracker
{
    public static List<CompStats> Compute(GameLog log, RuntimeDatabase database, int window)
    {
        int compCount = database.comps.Count;
        List<CompStats> stats = new();
        for (int i = 0; i < compCount; i++)
        {
            CompStats entry = new();
            entry.compIndex = i;
            entry.compName = database.comps[i].compName;
            stats.Add(entry);
        }

        float[] placementTotals = new float[compCount];
        int[] firsts = new int[compCount];
        int totalPicks = 0;

        foreach (GameResult game in log.Recent(window))
        {
            for (int bot = 0; bot < game.comps.Length; bot++)
            {
                int comp = game.comps[bot];
                stats[comp].picks++;
                placementTotals[comp] += game.placements[bot] + 1;
                if (game.placements[bot] == 0)
                {
                    firsts[comp]++;
                }
                totalPicks++;
            }
        }

        foreach (CompStats entry in stats)
        {
            if (entry.picks == 0)
            {
                entry.tier = "-";
                continue;
            }
            entry.pickRate = (float)entry.picks / totalPicks;
            entry.averagePlacement = placementTotals[entry.compIndex] / entry.picks;
            entry.topOneRate = (float)firsts[entry.compIndex] / entry.picks;
            entry.tier = TierFor(entry.averagePlacement);
        }
        return stats;
    }

    public static List<CompStats> TierList(GameLog log, RuntimeDatabase database, int window)
    {
        List<CompStats> stats = Compute(log, database, window);
        stats.Sort((a, b) =>
        {
            if (a.picks == 0 || b.picks == 0)
            {
                return b.picks.CompareTo(a.picks);
            }
            return a.averagePlacement.CompareTo(b.averagePlacement);
        });
        return stats;
    }

    public static string TierFor(float averagePlacement)
    {
        if (averagePlacement <= 2.1f)
        {
            return "S";
        }
        if (averagePlacement <= 2.4f)
        {
            return "A";
        }
        if (averagePlacement <= 2.7f)
        {
            return "B";
        }
        return "C";
    }
}
