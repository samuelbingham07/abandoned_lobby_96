using System;
using System.Collections.Generic;

public static class GameRunner
{
    public static GameResult PlayGame(List<Bot> bots, RuntimeDatabase db, SimConfig config, Random rng, int gameNumber, int patchNumber)
    {
        int count = bots.Count;
        var result = new GameResult
        {
            GameNumber = gameNumber,
            PatchNumber = patchNumber,
            Comps = new int[count],
            Powers = new float[count],
            Wins = new int[count]
        };

        for (int i = 0; i < count; i++)
        {
            result.Comps[i] = bots[i].Brain.PickComp(rng);
            result.Powers[i] = PowerModel.Power(db.Comps[result.Comps[i]], config);
        }

        for (int a = 0; a < count; a++)
        {
            for (int b = a + 1; b < count; b++)
            {
                float chanceA = FightResolver.WinChance(result.Powers[a], result.Powers[b], config);
                int winner = rng.NextDouble() < chanceA ? a : b;
                result.Wins[winner]++;
                result.Fights.Add(new FightResult { BotA = a, BotB = b, Winner = winner, ChanceA = chanceA });
            }
        }

        result.Placements = RankBots(result, rng);
        TeachBots(bots, result, config);
        return result;
    }

    static int[] RankBots(GameResult result, Random rng)
    {
        int count = result.Wins.Length;
        int[] winsAgainstTied = new int[count];
        double[] coinFlip = new double[count];

        for (int i = 0; i < count; i++)
        {
            coinFlip[i] = rng.NextDouble();
        }

        foreach (FightResult fight in result.Fights)
        {
            if (result.Wins[fight.BotA] == result.Wins[fight.BotB])
            {
                winsAgainstTied[fight.Winner]++;
            }
        }

        var order = new List<int>();
        for (int i = 0; i < count; i++)
        {
            order.Add(i);
        }

        order.Sort((x, y) =>
        {
            int byWins = result.Wins[y].CompareTo(result.Wins[x]);
            if (byWins != 0) return byWins;
            int byHeadToHead = winsAgainstTied[y].CompareTo(winsAgainstTied[x]);
            if (byHeadToHead != 0) return byHeadToHead;
            return coinFlip[y].CompareTo(coinFlip[x]);
        });

        int[] placements = new int[count];
        for (int rank = 0; rank < count; rank++)
        {
            placements[order[rank]] = rank;
        }
        return placements;
    }

    static void TeachBots(List<Bot> bots, GameResult result, SimConfig config)
    {
        for (int learner = 0; learner < bots.Count; learner++)
        {
            for (int player = 0; player < bots.Count; player++)
            {
                float rate = learner == player ? config.ownLearningRate : config.lobbyLearningRate;
                bots[learner].Brain.Learn(result.Comps[player], result.Placements[player], rate);
            }
        }
    }
}
