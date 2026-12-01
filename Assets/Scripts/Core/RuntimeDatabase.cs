using System.Collections.Generic;

public class RuntimeDatabase
{
    public List<Trait> traits = new();
    public List<Unit> units = new();
    public List<Comp> comps = new();

    public RuntimeDatabase(DataSet data)
    {
        Dictionary<TraitData, Trait> traitCopies = new();
        foreach (TraitData source in data.traits)
        {
            Trait copy = new();
            copy.traitName = source.traitName;
            copy.color = source.color;
            copy.breakpoints = new List<int>(source.breakpoints);
            copy.bonuses = new List<float>(source.bonuses);

            traitCopies[source] = copy;
            traits.Add(copy);
        }

        Dictionary<UnitData, Unit> unitCopies = new();
        foreach (UnitData source in data.units)
        {
            Unit copy = new();
            copy.unitName = source.unitName;
            copy.cost = source.cost;
            copy.hp = source.hp;
            copy.damage = source.damage;
            copy.attackSpeed = source.attackSpeed;
            copy.color = source.color;
            foreach (TraitData trait in source.traits)
            {
                copy.traits.Add(traitCopies[trait]);
            }

            unitCopies[source] = copy;
            units.Add(copy);
        }

        foreach (CompData source in data.comps)
        {
            Comp copy = new();
            copy.compName = source.compName;
            foreach (CompSlot slot in source.slots)
            {
                CompUnit compUnit = new();
                compUnit.unit = unitCopies[slot.unit];
                compUnit.hex = slot.hex;
                copy.units.Add(compUnit);
            }
            comps.Add(copy);
        }
    }

    public Unit FindUnit(string unitName)
    {
        foreach (Unit unit in units)
        {
            if (unit.unitName == unitName)
            {
                return unit;
            }
        }
        return null;
    }

    public Trait FindTrait(string traitName)
    {
        foreach (Trait trait in traits)
        {
            if (trait.traitName == traitName)
            {
                return trait;
            }
        }
        return null;
    }
}
