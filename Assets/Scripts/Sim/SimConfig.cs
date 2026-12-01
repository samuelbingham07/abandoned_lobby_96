[System.Serializable]
public class SimConfig
{
    public int seed = 96;
    public int botCount = 4;
    public int gamesPerBatch = 25;
    public int statsWindow = 30;

    public float hpWeight = 0.1f;
    public float fightSharpness = 2f;

    public float epsilon = 0.1f;
    public float pickTemperature = 0.06f;
    public float ownLearningRate = 0.1f;
    public float lobbyLearningRate = 0.06f;
    public float[] placementRewards = { 1f, 0.33f, -0.33f, -1f };
}
