public class Bot
{
    public readonly string Name;
    public readonly BotBrain Brain;

    public Bot(string name, int compCount, SimConfig config)
    {
        Name = name;
        Brain = new BotBrain(compCount, config);
    }
}
