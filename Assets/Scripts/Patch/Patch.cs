public enum PatchStat
{
    Hp,
    Damage,
    AttackSpeed,
    TraitBonus
}

public class Patch
{
    public int patchNumber;
    public int gameNumber;
    public string targetName;
    public PatchStat stat;
    public int breakpointIndex;
    public float percent;
    public float oldValue;
    public float newValue;
    public string note;

    public string StatLabel()
    {
        if (stat == PatchStat.TraitBonus)
        {
            return "bonus (breakpoint " + (breakpointIndex + 1) + ")";
        }
        if (stat == PatchStat.AttackSpeed)
        {
            return "attack speed";
        }
        return stat.ToString().ToLower();
    }

    public string Summary()
    {
        string sign = "";
        if (percent >= 0)
        {
            sign = "+";
        }
        return "Patch " + patchNumber + " (after game " + gameNumber + "): " + targetName + " " + StatLabel() + " "
            + oldValue.ToString("0.###") + " -> " + newValue.ToString("0.###") + " (" + sign + percent.ToString("0.#") + "%)";
    }
}
