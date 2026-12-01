using System.Collections.Generic;
using UnityEngine;

public static class GameRunner
{
    public static GameResult PlayGame(int botCount, StatsSite statsSite, RuntimeDatabase database, SimConfig config, int gameNumber, int patchNumber)
    {
        GameResult result = new();
        result.gameNumber = gameNumber;
        result.patchNumber = patchNumber;
        result.comps = new int[botCount];
        result.powers = new float[botCount];
        result.wins = new int[botCount];

        for (int i = 0; i < botCount; i++)
        {
            result.comps[i] = statsSite.PickComp();
            result.powers[i] = PowerModel.Power(database.comps[result.comps[i]], config);
        }

        for (int a = 0; a < botCount; a++)
        {
            for (int b = a + 1; b < botCount; b++)
            {
                FightResult fight = new();
                fight.botA = a;
                fight.botB = b;
                fight.chanceA = FightResolver.WinChance(result.powers[a], result.powers[b]);

                if (Random.value < fight.chanceA)
                {
                    fight.winner = a;
                }
                else
                {
                    fight.winner = b;
                }

                result.wins[fight.winner]++;
                result.fights.Add(fight);
            }
        }

        result.placements = RankBots(result);

        for (int i = 0; i < botCount; i++)
        {
            statsSite.Learn(result.comps[i], result.placements[i]);
        }
        return result;
    }

    static int[] RankBots(GameResult result)
    {
        int count = result.wins.Length;
        int[] winsAgainstTied = new int[count];
        float[] coinFlip = new float[count];

        for (int i = 0; i < count; i++)
        {
            coinFlip[i] = Random.value;
        }

        foreach (FightResult fight in result.fights)
        {
            if (result.wins[fight.botA] == result.wins[fight.botB])
            {
                winsAgainstTied[fight.winner]++;
            }
        }

        List<int> order = new();
        for (int i = 0; i < count; i++)
        {
            order.Add(i);
        }

        order.Sort((x, y) =>
        {
            if (result.wins[x] != result.wins[y])
            {
                return result.wins[y].CompareTo(result.wins[x]);
            }
            if (winsAgainstTied[x] != winsAgainstTied[y])
            {
                return winsAgainstTied[y].CompareTo(winsAgainstTied[x]);
            }
            return coinFlip[y].CompareTo(coinFlip[x]);
        });

        int[] placements = new int[count];
        for (int rank = 0; rank < count; rank++)
        {
            placements[order[rank]] = rank;
        }
        return placements;
    }
}
