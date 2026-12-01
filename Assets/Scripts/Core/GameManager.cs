using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public List<UnitData> units = new();
    public List<CompData> comps = new();

    public int gamesPerBatch = 25;
    public int statsWindow = 25;
    public float randomPickChance = 0.1f;
    public float learningRate = 0.05f;
    public float[] winRewards = { -1f, -0.33f, 0.33f, 1f };

    public List<float> unitMultipliers = new();
    public List<float> compScores = new();
    public List<GameResult> gameLog = new();
    public List<string> patchNotes = new();

    public bool printConsoleTest = true;
    public int testPatchUnit = 18;
    public float testPatchPercent = -40f;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {
        for (int i = 0; i < units.Count; i++)
        {
            unitMultipliers.Add(1f);
        }
        for (int i = 0; i < comps.Count; i++)
        {
            compScores.Add(0f);
        }

        if (printConsoleTest)
        {
            PrintConsoleTest();
        }
    }

    public float UnitPower(UnitData unit)
    {
        int index = units.IndexOf(unit);
        return unit.power * unitMultipliers[index];
    }

    public float CompPower(int compIndex)
    {
        float total = 0f;
        foreach (UnitData unit in comps[compIndex].units)
        {
            total += UnitPower(unit);
        }
        return total;
    }

    public float WinChance(float powerA, float powerB)
    {
        float a = powerA * powerA;
        float b = powerB * powerB;
        return a / (a + b);
    }

    public int PickComp()
    {
        if (Random.value < randomPickChance)
        {
            return Random.Range(0, comps.Count);
        }

        float bestScore = compScores[0];
        for (int i = 0; i < compScores.Count; i++)
        {
            if (compScores[i] > bestScore)
            {
                bestScore = compScores[i];
            }
        }

        List<int> bestComps = new();
        for (int i = 0; i < compScores.Count; i++)
        {
            if (compScores[i] == bestScore)
            {
                bestComps.Add(i);
            }
        }
        return bestComps[Random.Range(0, bestComps.Count)];
    }

    public GameResult PlayGame()
    {
        GameResult result = new();
        result.gameNumber = gameLog.Count + 1;
        result.patchNumber = patchNotes.Count;

        for (int i = 0; i < 4; i++)
        {
            result.comps.Add(PickComp());
            result.wins.Add(0);
        }

        for (int a = 0; a < 4; a++)
        {
            for (int b = a + 1; b < 4; b++)
            {
                float chanceA = WinChance(CompPower(result.comps[a]), CompPower(result.comps[b]));
                if (Random.value < chanceA)
                {
                    result.wins[a]++;
                }
                else
                {
                    result.wins[b]++;
                }
            }
        }

        for (int i = 0; i < 4; i++)
        {
            Learn(result.comps[i], result.wins[i]);
        }

        gameLog.Add(result);
        return result;
    }

    void Learn(int compIndex, int wins)
    {
        compScores[compIndex] += learningRate * (winRewards[wins] - compScores[compIndex]);
    }

    public void PlayBatch()
    {
        for (int i = 0; i < gamesPerBatch; i++)
        {
            PlayGame();
        }
    }

    public void PatchUnit(int unitIndex, float percent, string note)
    {
        unitMultipliers[unitIndex] *= 1f + percent / 100f;

        string sign = "";
        if (percent > 0)
        {
            sign = "+";
        }
        patchNotes.Add("Patch " + (patchNotes.Count + 1) + " (after game " + gameLog.Count + "): "
            + units[unitIndex].unitName + " " + sign + percent + "%  " + note);
    }

    public float PickRate(int compIndex)
    {
        int start = Mathf.Max(0, gameLog.Count - statsWindow);
        int picks = 0;
        int total = 0;
        for (int g = start; g < gameLog.Count; g++)
        {
            foreach (int comp in gameLog[g].comps)
            {
                if (comp == compIndex)
                {
                    picks++;
                }
                total++;
            }
        }
        if (total == 0)
        {
            return 0f;
        }
        return (float)picks / total;
    }

    public float AverageWins(int compIndex)
    {
        int start = Mathf.Max(0, gameLog.Count - statsWindow);
        int picks = 0;
        int wins = 0;
        for (int g = start; g < gameLog.Count; g++)
        {
            for (int i = 0; i < 4; i++)
            {
                if (gameLog[g].comps[i] == compIndex)
                {
                    picks++;
                    wins += gameLog[g].wins[i];
                }
            }
        }
        if (picks == 0)
        {
            return 0f;
        }
        return (float)wins / picks;
    }

    void PrintConsoleTest()
    {
        string report = "";
        for (int batch = 1; batch <= 7; batch++)
        {
            if (batch == 4)
            {
                PatchUnit(testPatchUnit, testPatchPercent, "console test");
                report += ">>> " + patchNotes[patchNotes.Count - 1] + "\n";
            }

            PlayBatch();
            report += "After game " + gameLog.Count + ":\n";
            for (int c = 0; c < comps.Count; c++)
            {
                report += "  " + comps[c].compName + "  picked " + (PickRate(c) * 100f).ToString("0") + "%  avg wins " + AverageWins(c).ToString("0.00") + "\n";
            }
        }
        Debug.Log(report);
    }
}
