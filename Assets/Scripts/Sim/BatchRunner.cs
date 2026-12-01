using System.Collections.Generic;
using UnityEngine;

public class BatchRunner
{
    public SimConfig config;
    public RuntimeDatabase database;
    public List<Bot> bots = new();
    public StatsSite statsSite;
    public GameLog log = new();
    public PatchHistory history = new();

    public BatchRunner(DataSet data, SimConfig simConfig)
    {
        config = simConfig;
        database = new RuntimeDatabase(data);
        statsSite = new StatsSite(database.comps.Count, config);
        Random.InitState(config.seed);

        for (int i = 0; i < config.botCount; i++)
        {
            string botName = "Bot " + (char)('A' + i);
            bots.Add(new Bot(botName));
        }
    }

    public int GamesPlayed()
    {
        return log.games.Count;
    }

    public int PatchNumber()
    {
        return history.patches.Count;
    }

    public GameResult PlayGame()
    {
        GameResult result = GameRunner.PlayGame(bots.Count, statsSite, database, config, GamesPlayed() + 1, PatchNumber());
        log.Add(result);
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
        Patch patch = PatchSystem.PatchUnit(database, unitName, stat, percent);
        return Record(patch, note);
    }

    public Patch PatchTrait(string traitName, int breakpointIndex, float percent, string note)
    {
        Patch patch = PatchSystem.PatchTrait(database, traitName, breakpointIndex, percent);
        return Record(patch, note);
    }

    Patch Record(Patch patch, string note)
    {
        patch.patchNumber = PatchNumber() + 1;
        patch.gameNumber = GamesPlayed();
        patch.note = note;
        history.Add(patch);
        return patch;
    }
}
