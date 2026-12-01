[System.Serializable]
public class SimConfig
{
    public int seed = 96;
    public int botCount = 4;
    public int gamesPerBatch = 25;
    public int statsWindow = 30;

    public float hpWeight = 0.1f;

    public float randomPickChance = 0.1f;
    public float learningRate = 0.05f;
    public float[] placementRewards = { 1f, 0.33f, -0.33f, -1f };
}
