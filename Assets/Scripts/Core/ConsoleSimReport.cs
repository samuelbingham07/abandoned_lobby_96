using System.Collections.Generic;

public static class ConsoleSimReport
{
    public static string Run(DataSet data, SimConfig config, int batchesBeforePatch, int batchesAfterPatch, string patchTrait, int patchBreakpoint, float patchPercent)
    {
        BatchRunner runner = new(data, config);
        string report = "=== abandoned_lobby_96 console test ===\n";
        report += PowerTable(runner);

        GameResult first = runner.PlayGame();
        report += GameDetail(runner, first);
        runner.PlayBatch(config.gamesPerBatch - 1);
        report += TierListText(runner);

        for (int i = 1; i < batchesBeforePatch; i++)
        {
            runner.PlayBatch(config.gamesPerBatch);
            report += TierListText(runner);
        }

        Patch patch = runner.PatchTrait(patchTrait, patchBreakpoint, patchPercent, "Console test patch");
        report += "\n>>> " + patch.Summary() + "\n";
        report += PowerTable(runner);

        for (int i = 0; i < batchesAfterPatch; i++)
        {
            runner.PlayBatch(config.gamesPerBatch);
            report += TierListText(runner);
        }

        return report;
    }

    static string PowerTable(BatchRunner runner)
    {
        List<Comp> comps = runner.database.comps;
        float[] powers = new float[comps.Count];
        for (int i = 0; i < comps.Count; i++)
        {
            powers[i] = PowerModel.Power(comps[i], runner.config);
        }

        string text = "\nComp power and expected win chance vs the field:\n";
        for (int i = 0; i < comps.Count; i++)
        {
            float total = 0f;
            for (int j = 0; j < comps.Count; j++)
            {
                total += FightResolver.WinChance(powers[i], powers[j]);
            }
            text += "  " + comps[i].compName.PadRight(16) + powers[i].ToString("0").PadLeft(6) + "   " + (total / comps.Count).ToString("P1") + "\n";
        }
        return text;
    }

    static string GameDetail(BatchRunner runner, GameResult game)
    {
        string text = "\nGame " + game.gameNumber + " in detail:\n";
        for (int i = 0; i < runner.bots.Count; i++)
        {
            text += "  " + runner.bots[i].botName + " plays " + CompName(runner, game, i) + " (power " + game.powers[i].ToString("0") + ")\n";
        }
        foreach (FightResult fight in game.fights)
        {
            text += "  " + runner.bots[fight.botA].botName + " vs " + runner.bots[fight.botB].botName
                + " -> " + runner.bots[fight.winner].botName + " wins (A had " + fight.chanceA.ToString("P0") + ")\n";
        }
        for (int place = 0; place < runner.bots.Count; place++)
        {
            for (int i = 0; i < runner.bots.Count; i++)
            {
                if (game.placements[i] == place)
                {
                    text += "  #" + (place + 1) + " " + runner.bots[i].botName + " (" + game.wins[i] + " wins)\n";
                }
            }
        }
        return text;
    }

    static string TierListText(BatchRunner runner)
    {
        int window = runner.config.statsWindow;
        string text = "\nAfter game " + runner.GamesPlayed() + " (patch " + runner.PatchNumber() + "), last " + window + " games:\n";
        text += "  Tier Comp              Pick   AvgPlace  Top1\n";
        foreach (CompStats entry in StatsTracker.TierList(runner.log, runner.database, window))
        {
            if (entry.picks == 0)
            {
                text += "  -    " + entry.compName.PadRight(16) + "  0%\n";
                continue;
            }
            text += "  " + entry.tier.PadRight(5) + entry.compName.PadRight(16) + entry.pickRate.ToString("P0").PadLeft(5)
                + entry.averagePlacement.ToString("0.00").PadLeft(10) + entry.topOneRate.ToString("P0").PadLeft(6) + "\n";
        }
        return text;
    }

    static string CompName(BatchRunner runner, GameResult game, int bot)
    {
        return runner.database.comps[game.comps[bot]].compName;
    }
}
