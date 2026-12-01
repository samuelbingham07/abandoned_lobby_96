using UnityEngine;

public static class PatchSystem
{
    public static Patch PatchUnit(RuntimeDatabase database, string unitName, PatchStat stat, float percent)
    {
        Unit unit = database.FindUnit(unitName);
        if (unit == null || stat == PatchStat.TraitBonus)
        {
            Debug.LogError("Can't patch " + stat + " on unit " + unitName);
            return null;
        }

        Patch patch = new();
        patch.targetName = unit.unitName;
        patch.stat = stat;
        patch.percent = percent;
        float scale = 1f + percent / 100f;

        if (stat == PatchStat.Hp)
        {
            patch.oldValue = unit.hp;
            unit.hp *= scale;
            patch.newValue = unit.hp;
        }
        else if (stat == PatchStat.Damage)
        {
            patch.oldValue = unit.damage;
            unit.damage *= scale;
            patch.newValue = unit.damage;
        }
        else
        {
            patch.oldValue = unit.attackSpeed;
            unit.attackSpeed *= scale;
            patch.newValue = unit.attackSpeed;
        }
        return patch;
    }

    public static Patch PatchTrait(RuntimeDatabase database, string traitName, int breakpointIndex, float percent)
    {
        Trait trait = database.FindTrait(traitName);
        if (trait == null || breakpointIndex < 0 || breakpointIndex >= trait.bonuses.Count)
        {
            Debug.LogError("Can't patch breakpoint " + breakpointIndex + " on trait " + traitName);
            return null;
        }

        Patch patch = new();
        patch.targetName = trait.traitName;
        patch.stat = PatchStat.TraitBonus;
        patch.breakpointIndex = breakpointIndex;
        patch.percent = percent;
        patch.oldValue = trait.bonuses[breakpointIndex];
        trait.bonuses[breakpointIndex] *= 1f + percent / 100f;
        patch.newValue = trait.bonuses[breakpointIndex];
        return patch;
    }
}
