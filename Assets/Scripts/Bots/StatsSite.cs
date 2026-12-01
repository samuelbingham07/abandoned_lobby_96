using System.Collections.Generic;
using UnityEngine;

public class StatsSite
{
    public float[] scores;

    SimConfig config;

    public StatsSite(int compCount, SimConfig simConfig)
    {
        config = simConfig;
        scores = new float[compCount];
    }

    public int PickComp()
    {
        if (Random.value < config.randomPickChance)
        {
            return Random.Range(0, scores.Length);
        }

        float bestScore = scores[0];
        for (int i = 0; i < scores.Length; i++)
        {
            if (scores[i] > bestScore)
            {
                bestScore = scores[i];
            }
        }

        List<int> bestComps = new();
        for (int i = 0; i < scores.Length; i++)
        {
            if (scores[i] == bestScore)
            {
                bestComps.Add(i);
            }
        }

        return bestComps[Random.Range(0, bestComps.Count)];
    }

    public void Learn(int compIndex, int placement)
    {
        float reward = config.placementRewards[placement];
        scores[compIndex] += config.learningRate * (reward - scores[compIndex]);
    }
}
