using System;
using System.Collections.Generic;

public class BatchRunner
{
    public readonly SimConfig Config;
    public readonly RuntimeDatabase Database;
    public readonly List<Bot> Bots = new List<Bot>();
    public readonly GameLog Log = new GameLog();
    public readonly PatchHistory History = new PatchHistory();
    readonly Random rng;

    public int GamesPlayed => Log.Games.Count;
    public int PatchNumber => History.Patches.Count;

    public BatchRunner(DataSet data, SimConfig config)
    {
        Config = config;
        Database = new RuntimeDatabase(data);
        rng = new Random(config.seed);
        for (int i = 0; i < config.botCount; i++)
        {
            string name = "Bot " + (char)('A' + i);
            Bots.Add(new Bot(name, Database.Comps.Count, config));
        }
    }

    public GameResult PlayGame()
    {
        GameResult result = GameRunner.PlayGame(Bots, Database, Config, rng, GamesPlayed + 1, PatchNumber);
        Log.Add(result);
        return result;
    }

    public void PlayBatch(int games)
    {
        for (int i = 0; i < games; i++)
        {
            PlayGame();
        }
    }

    public Patch PatchUnit(string unitName, PatchStat stat, float percent, string note)
    {
        Patch patch = PatchSystem.PatchUnit(Database, unitName, stat, percent);
        return Record(patch, note);
    }

    public Patch PatchTrait(string traitName, int breakpointIndex, float percent, string note)
    {
        Patch patch = PatchSystem.PatchTrait(Database, traitName, breakpointIndex, percent);
        return Record(patch, note);
    }

    Patch Record(Patch patch, string note)
    {
        patch.PatchNumber = PatchNumber + 1;
        patch.GameNumber = GamesPlayed;
        patch.Note = note;
        History.Add(patch);
        return patch;
    }
}
