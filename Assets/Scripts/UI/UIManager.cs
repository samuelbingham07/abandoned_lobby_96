using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI gameCounterText;
    public TextMeshProUGUI lastGameText;
    public TextMeshProUGUI tierListText;
    public TextMeshProUGUI patchNotesText;
    public TextMeshProUGUI speedText;

    public GameObject patchPanel;
    public TextMeshProUGUI patchUnitText;
    public TextMeshProUGUI patchPercentText;
    public TextMeshProUGUI patchInfoText;

    public float gamesPerSecond = 0f;
    public int patchNotesShown = 8;

    float gameTimer;
    int patchUnit;
    int patchPercent = -10;
    float speedBeforePatch;

    void Start()
    {
        patchPanel.SetActive(false);
        ShowAll();
    }

    void Update()
    {
        if (gamesPerSecond <= 0f || patchPanel.activeSelf)
        {
            return;
        }

        gameTimer -= Time.deltaTime;
        if (gameTimer <= 0f)
        {
            GameManager.instance.PlayGame();
            gameTimer = 1f / gamesPerSecond;
            ShowAll();
        }
    }

    public void PlayOneGame()
    {
        GameManager.instance.PlayGame();
        ShowAll();
    }

    public void PlayBatch()
    {
        GameManager.instance.PlayBatch();
        ShowAll();
    }

    public void SetSpeed(float newGamesPerSecond)
    {
        gamesPerSecond = newGamesPerSecond;
        gameTimer = 0f;
        ShowSpeed();
    }

    public void OpenPatchPanel()
    {
        speedBeforePatch = gamesPerSecond;
        SetSpeed(0f);
        patchPanel.SetActive(true);
        ShowPatchChoice();
    }

    public void ClosePatchPanel()
    {
        patchPanel.SetActive(false);
        SetSpeed(speedBeforePatch);
    }

    public void NextUnit()
    {
        patchUnit++;
        if (patchUnit >= GameManager.instance.units.Count)
        {
            patchUnit = 0;
        }
        ShowPatchChoice();
    }

    public void PreviousUnit()
    {
        patchUnit--;
        if (patchUnit < 0)
        {
            patchUnit = GameManager.instance.units.Count - 1;
        }
        ShowPatchChoice();
    }

    public void ChangePercent(int amount)
    {
        patchPercent = Mathf.Clamp(patchPercent + amount, -50, 50);
        if (patchPercent == 0)
        {
            patchPercent += amount;
        }
        ShowPatchChoice();
    }

    public void ApplyPatch()
    {
        GameManager.instance.PatchUnit(patchUnit, patchPercent);
        ClosePatchPanel();
        ShowAll();
    }

    void ShowAll()
    {
        ShowGameCounter();
        ShowLastGame();
        ShowTierList();
        ShowPatchNotes();
        ShowSpeed();
    }

    void ShowGameCounter()
    {
        gameCounterText.text = "MATCH " + GameManager.instance.gameLog.Count + "   PATCH " + GameManager.instance.patchNotes.Count + "   QUEUE: BOTS ONLY";
    }

    void ShowLastGame()
    {
        List<GameResult> log = GameManager.instance.gameLog;
        if (log.Count == 0)
        {
            lastGameText.text = "Waiting for players...\nBots filled the lobby.";
            return;
        }

        GameResult game = log[log.Count - 1];
        string text = "LAST GAME\n";
        for (int i = 0; i < 4; i++)
        {
            CompData comp = GameManager.instance.comps[game.comps[i]];
            text += "Bot " + (char)('A' + i) + "  " + ColorName(comp) + "  " + game.wins[i] + " wins\n";
        }
        lastGameText.text = text;
    }

    void ShowTierList()
    {
        GameManager manager = GameManager.instance;
        List<int> listed = new();
        string text = "TIER LIST (last " + manager.statsWindow + " games)\n";
        text += "tier   comp   picked   avg wins   key unit\n\n";

        for (int row = 0; row < manager.comps.Count; row++)
        {
            int best = -1;
            for (int c = 0; c < manager.comps.Count; c++)
            {
                if (listed.Contains(c))
                {
                    continue;
                }
                if (best == -1 || manager.PickRate(c) > manager.PickRate(best))
                {
                    best = c;
                }
            }
            listed.Add(best);

            float pickRate = manager.PickRate(best);
            if (pickRate == 0f)
            {
                text += "-  " + ColorName(manager.comps[best]) + "   not picked\n";
            }
            else
            {
                text += Tier(pickRate) + "  " + ColorName(manager.comps[best])
                    + "   " + (pickRate * 100f).ToString("0") + "%"
                    + "   " + manager.AverageWins(best).ToString("0.00")
                    + "   " + StrongestUnit(manager.comps[best]).unitName + "\n";
            }
        }
        tierListText.text = text;
    }

    void ShowPatchNotes()
    {
        List<string> notes = GameManager.instance.patchNotes;
        string text = "PATCH NOTES (dev build)\n\n";
        if (notes.Count == 0)
        {
            text += "No patches since the last update.";
        }
        int oldest = Mathf.Max(0, notes.Count - patchNotesShown);
        for (int i = notes.Count - 1; i >= oldest; i--)
        {
            text += notes[i] + "\n\n";
        }        patchNotesText.text = text;
    }

    void ShowSpeed()
    {
        if (gamesPerSecond <= 0f)
        {
            speedText.text = "PAUSED";
        }
        else
        {
            speedText.text = gamesPerSecond + " GAMES / SEC";
        }
    }

    void ShowPatchChoice()
    {
        UnitData unit = GameManager.instance.units[patchUnit];
        float power = GameManager.instance.UnitPower(unit);
        float newPower = power * (1f + patchPercent / 100f);
        patchUnitText.text = unit.unitName + "   power " + power.ToString("0.0") + " -> " + newPower.ToString("0.0");

        string sign = "";
        if (patchPercent > 0)
        {
            sign = "+";
        }
        patchPercentText.text = sign + patchPercent + "%";

        string info = "USED BY\n";
        bool used = false;
        for (int c = 0; c < GameManager.instance.comps.Count; c++)
        {
            CompData comp = GameManager.instance.comps[c];
            if (comp.units.Contains(unit))
            {
                info += ColorName(comp) + "   picked " + (GameManager.instance.PickRate(c) * 100f).ToString("0") + "%\n";
                used = true;
            }
        }
        if (!used)
        {
            info += "no comps";
        }
        patchInfoText.text = info;
    }

    UnitData StrongestUnit(CompData comp)
    {
        UnitData strongest = comp.units[0];
        for (int i = 0; i < comp.units.Count; i++)
        {
            if (GameManager.instance.UnitPower(comp.units[i]) > GameManager.instance.UnitPower(strongest))
            {
                strongest = comp.units[i];
            }
        }
        return strongest;
    }

    string Tier(float pickRate)
    {
        if (pickRate >= 0.4f)
        {
            return "S";
        }
        if (pickRate >= 0.2f)
        {
            return "A";
        }
        if (pickRate >= 0.05f)
        {
            return "B";
        }
        return "C";
    }

    string ColorName(CompData comp)
    {
        return "<color=#" + ColorUtility.ToHtmlStringRGB(comp.color) + ">" + comp.compName + "</color>";
    }
}
