public enum PatchStat
{
    Hp,
    Damage,
    AttackSpeed,
    TraitBonus
}

public class Patch
{
    public int PatchNumber;
    public int GameNumber;
    public string TargetName;
    public PatchStat Stat;
    public int BreakpointIndex;
    public float Percent;
    public float OldValue;
    public float NewValue;
    public string Note;

    public string StatLabel
    {
        get
        {
            if (Stat == PatchStat.TraitBonus) return "bonus (breakpoint " + (BreakpointIndex + 1) + ")";
            if (Stat == PatchStat.AttackSpeed) return "attack speed";
            return Stat.ToString().ToLower();
        }
    }

    public string Summary()
    {
        string sign = Percent >= 0 ? "+" : "";
        return "Patch " + PatchNumber + " (after game " + GameNumber + "): " + TargetName + " " + StatLabel + " "
            + OldValue.ToString("0.###") + " -> " + NewValue.ToString("0.###") + " (" + sign + Percent.ToString("0.#") + "%)";
    }
}
