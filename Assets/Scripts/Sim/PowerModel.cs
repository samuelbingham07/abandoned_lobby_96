using System.Collections.Generic;

public static class PowerModel
{
    public static float UnitPower(Unit unit, SimConfig config)
    {
        return unit.hp * config.hpWeight + unit.damage * unit.attackSpeed;
    }

    public static Dictionary<Trait, int> CountTraits(Comp comp)
    {
        Dictionary<Trait, int> counts = new();
        foreach (CompUnit compUnit in comp.units)
        {
            foreach (Trait trait in compUnit.unit.traits)
            {
                if (counts.ContainsKey(trait))
                {
                    counts[trait]++;
                }
                else
                {
                    counts[trait] = 1;
                }
            }
        }
        return counts;
    }

    public static float TraitMultiplier(Comp comp)
    {
        float multiplier = 1f;
        Dictionary<Trait, int> counts = CountTraits(comp);
        foreach (Trait trait in counts.Keys)
        {
            multiplier *= 1f + trait.BonusFor(counts[trait]);
        }
        return multiplier;
    }

    public static float Power(Comp comp, SimConfig config)
    {
        float total = 0f;
        foreach (CompUnit compUnit in comp.units)
        {
            total += UnitPower(compUnit.unit, config);
        }
        return total * TraitMultiplier(comp);
    }
}
