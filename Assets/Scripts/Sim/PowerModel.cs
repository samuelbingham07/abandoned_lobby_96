using System.Collections.Generic;

public static class PowerModel
{
    public static float UnitPower(Unit unit, SimConfig config)
    {
        return unit.Hp * config.hpWeight + unit.Damage * unit.AttackSpeed;
    }

    public static Dictionary<Trait, int> CountTraits(Comp comp)
    {
        var counts = new Dictionary<Trait, int>();
        foreach (CompUnit slot in comp.Units)
        {
            foreach (Trait trait in slot.Unit.Traits)
            {
                counts.TryGetValue(trait, out int current);
                counts[trait] = current + 1;
            }
        }
        return counts;
    }

    public static float TraitMultiplier(Comp comp)
    {
        float multiplier = 1f;
        foreach (KeyValuePair<Trait, int> entry in CountTraits(comp))
        {
            multiplier *= 1f + entry.Key.BonusFor(entry.Value);
        }
        return multiplier;
    }

    public static float Power(Comp comp, SimConfig config)
    {
        float total = 0f;
        foreach (CompUnit slot in comp.Units)
        {
            total += UnitPower(slot.Unit, config);
        }
        return total * TraitMultiplier(comp);
    }
}
