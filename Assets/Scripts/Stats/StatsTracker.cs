using System.Collections.Generic;

public class CompStats
{
    public int CompIndex;
    public string Name;
    public int Picks;
    public float PickRate;
    public float AveragePlacement;
    public float TopOneRate;
    public string Tier;
}

public static class StatsTracker
{
    public static List<CompStats> Compute(GameLog log, RuntimeDatabase db, int window)
    {
        var stats = new List<CompStats>();
        for (int i = 0; i < db.Comps.Count; i++)
        {
            stats.Add(new CompStats { CompIndex = i, Name = db.Comps[i].Name });
        }

        List<GameResult> games = log.Recent(window);
        var placementTotals = new float[db.Comps.Count];
        var firsts = new int[db.Comps.Count];
        int totalPicks = 0;

        foreach (GameResult game in games)
        {
            for (int bot = 0; bot < game.Comps.Length; bot++)
            {
                int comp = game.Comps[bot];
                stats[comp].Picks++;
                placementTotals[comp] += game.Placements[bot] + 1;
                if (game.Placements[bot] == 0) firsts[comp]++;
                totalPicks++;
            }
        }

        foreach (CompStats entry in stats)
        {
            if (entry.Picks == 0)
            {
                entry.Tier = "-";
                continue;
            }
            entry.PickRate = (float)entry.Picks / totalPicks;
            entry.AveragePlacement = placementTotals[entry.CompIndex] / entry.Picks;
            entry.TopOneRate = (float)firsts[entry.CompIndex] / entry.Picks;
            entry.Tier = TierFor(entry.AveragePlacement);
        }
        return stats;
    }

    public static List<CompStats> TierList(GameLog log, RuntimeDatabase db, int window)
    {
        List<CompStats> stats = Compute(log, db, window);
        stats.Sort((a, b) =>
        {
            if (a.Picks == 0 || b.Picks == 0) return b.Picks.CompareTo(a.Picks);
            return a.AveragePlacement.CompareTo(b.AveragePlacement);
        });
        return stats;
    }

    public static string TierFor(float averagePlacement)
    {
        if (averagePlacement <= 2.1f) return "S";
        if (averagePlacement <= 2.4f) return "A";
        if (averagePlacement <= 2.7f) return "B";
        return "C";
    }
}
