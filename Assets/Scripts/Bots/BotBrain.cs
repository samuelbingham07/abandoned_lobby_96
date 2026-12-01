using System;

public class BotBrain
{
    public readonly float[] Scores;
    readonly SimConfig config;

    public BotBrain(int compCount, SimConfig config)
    {
        this.config = config;
        Scores = new float[compCount];
    }

    public int PickComp(Random rng)
    {
        if (rng.NextDouble() < config.epsilon)
        {
            return rng.Next(Scores.Length);
        }

        float best = Scores[0];
        foreach (float score in Scores)
        {
            best = Math.Max(best, score);
        }

        var chances = new double[Scores.Length];
        double total = 0;
        for (int i = 0; i < Scores.Length; i++)
        {
            chances[i] = Math.Exp((Scores[i] - best) / config.pickTemperature);
            total += chances[i];
        }

        double roll = rng.NextDouble() * total;
        for (int i = 0; i < chances.Length; i++)
        {
            roll -= chances[i];
            if (roll < 0)
            {
                return i;
            }
        }
        return Scores.Length - 1;
    }

    public void Learn(int compIndex, int placement, float rate)
    {
        float reward = config.placementRewards[placement];
        Scores[compIndex] += rate * (reward - Scores[compIndex]);
    }
}
