using System.Collections.Generic;
using System.Text;

public static class ConsoleSimReport
{
    public static string Run(DataSet data, SimConfig config, int batchesBeforePatch, int batchesAfterPatch, string patchTrait, int patchBreakpoint, float patchPercent)
    {
        var runner = new BatchRunner(data, config);
        var report = new StringBuilder();

        report.AppendLine("=== abandoned_lobby_96 console test ===");
        AppendPowerTable(report, runner);

        GameResult first = runner.PlayGame();
        AppendGame(report, runner, first);
        runner.PlayBatch(config.gamesPerBatch - 1);
        AppendTierList(report, runner);

        for (int i = 1; i < batchesBeforePatch; i++)
        {
            runner.PlayBatch(config.gamesPerBatch);
            AppendTierList(report, runner);
        }

        Patch patch = runner.PatchTrait(patchTrait, patchBreakpoint, patchPercent, "Console test patch");
        report.AppendLine();
        report.AppendLine(">>> " + patch.Summary());
        AppendPowerTable(report, runner);

        for (int i = 0; i < batchesAfterPatch; i++)
        {
            runner.PlayBatch(config.gamesPerBatch);
            AppendTierList(report, runner);
        }

        return report.ToString();
    }

    static void AppendPowerTable(StringBuilder report, BatchRunner runner)
    {
        List<Comp> comps = runner.Database.Comps;
        var powers = new float[comps.Count];
        for (int i = 0; i < comps.Count; i++)
        {
            powers[i] = PowerModel.Power(comps[i], runner.Config);
        }

        report.AppendLine();
        report.AppendLine("Comp power and expected win chance vs the field:");
        for (int i = 0; i < comps.Count; i++)
        {
            float total = 0f;
            for (int j = 0; j < comps.Count; j++)
            {
                total += FightResolver.WinChance(powers[i], powers[j], runner.Config);
            }
            report.AppendLine("  " + comps[i].Name.PadRight(16) + powers[i].ToString("0").PadLeft(6) + "   " + (total / comps.Count).ToString("P1"));
        }
    }

    static void AppendGame(StringBuilder report, BatchRunner runner, GameResult game)
    {
        report.AppendLine();
        report.AppendLine("Game " + game.GameNumber + " in detail:");
        for (int i = 0; i < runner.Bots.Count; i++)
        {
            report.AppendLine("  " + runner.Bots[i].Name + " plays " + CompName(runner, game, i) + " (power " + game.Powers[i].ToString("0") + ")");
        }
        foreach (FightResult fight in game.Fights)
        {
            report.AppendLine("  " + runner.Bots[fight.BotA].Name + " vs " + runner.Bots[fight.BotB].Name
                + " -> " + runner.Bots[fight.Winner].Name + " wins (A had " + fight.ChanceA.ToString("P0") + ")");
        }
        for (int place = 0; place < runner.Bots.Count; place++)
        {
            for (int i = 0; i < runner.Bots.Count; i++)
            {
                if (game.Placements[i] == place)
                {
                    report.AppendLine("  #" + (place + 1) + " " + runner.Bots[i].Name + " (" + game.Wins[i] + " wins)");
                }
            }
        }
    }

    static void AppendTierList(StringBuilder report, BatchRunner runner)
    {
        int window = runner.Config.statsWindow;
        report.AppendLine();
        report.AppendLine("After game " + runner.GamesPlayed + " (patch " + runner.PatchNumber + "), last " + window + " games:");
        report.AppendLine("  Tier Comp              Pick   AvgPlace  Top1");
        foreach (CompStats entry in StatsTracker.TierList(runner.Log, runner.Database, window))
        {
            if (entry.Picks == 0)
            {
                report.AppendLine("  -    " + entry.Name.PadRight(16) + "  0%");
                continue;
            }
            report.AppendLine("  " + entry.Tier.PadRight(5) + entry.Name.PadRight(16) + entry.PickRate.ToString("P0").PadLeft(5)
                + entry.AveragePlacement.ToString("0.00").PadLeft(10) + entry.TopOneRate.ToString("P0").PadLeft(6));
        }
    }

    static string CompName(BatchRunner runner, GameResult game, int bot)
    {
        return runner.Database.Comps[game.Comps[bot]].Name;
    }
}
