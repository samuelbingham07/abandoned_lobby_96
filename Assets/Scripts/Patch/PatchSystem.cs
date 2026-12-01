using System;

public static class PatchSystem
{
    public static Patch PatchUnit(RuntimeDatabase db, string unitName, PatchStat stat, float percent)
    {
        Unit unit = db.FindUnit(unitName);
        if (unit == null) throw new ArgumentException("No unit named " + unitName);
        if (stat == PatchStat.TraitBonus) throw new ArgumentException("Units have no trait bonus; use PatchTrait");

        var patch = new Patch { TargetName = unit.Name, Stat = stat, Percent = percent };
        float scale = 1f + percent / 100f;

        if (stat == PatchStat.Hp)
        {
            patch.OldValue = unit.Hp;
            unit.Hp *= scale;
            patch.NewValue = unit.Hp;
        }
        else if (stat == PatchStat.Damage)
        {
            patch.OldValue = unit.Damage;
            unit.Damage *= scale;
            patch.NewValue = unit.Damage;
        }
        else
        {
            patch.OldValue = unit.AttackSpeed;
            unit.AttackSpeed *= scale;
            patch.NewValue = unit.AttackSpeed;
        }
        return patch;
    }

    public static Patch PatchTrait(RuntimeDatabase db, string traitName, int breakpointIndex, float percent)
    {
        Trait trait = db.FindTrait(traitName);
        if (trait == null) throw new ArgumentException("No trait named " + traitName);
        if (breakpointIndex < 0 || breakpointIndex >= trait.Bonuses.Count) throw new ArgumentException(traitName + " has no breakpoint " + breakpointIndex);

        var patch = new Patch
        {
            TargetName = trait.Name,
            Stat = PatchStat.TraitBonus,
            BreakpointIndex = breakpointIndex,
            Percent = percent,
            OldValue = trait.Bonuses[breakpointIndex]
        };
        trait.Bonuses[breakpointIndex] *= 1f + percent / 100f;
        patch.NewValue = trait.Bonuses[breakpointIndex];
        return patch;
    }
}
