using System.Collections.Generic;

public class RuntimeDatabase
{
    public readonly List<Trait> Traits = new List<Trait>();
    public readonly List<Unit> Units = new List<Unit>();
    public readonly List<Comp> Comps = new List<Comp>();

    public RuntimeDatabase(DataSet data)
    {
        var traitCopies = new Dictionary<TraitData, Trait>();
        foreach (TraitData source in data.traits)
        {
            var copy = new Trait
            {
                Name = source.traitName,
                Color = source.color,
                Breakpoints = new List<int>(source.breakpoints),
                Bonuses = new List<float>(source.bonuses)
            };
            traitCopies[source] = copy;
            Traits.Add(copy);
        }

        var unitCopies = new Dictionary<UnitData, Unit>();
        foreach (UnitData source in data.units)
        {
            var copy = new Unit
            {
                Name = source.unitName,
                Cost = source.cost,
                Hp = source.hp,
                Damage = source.damage,
                AttackSpeed = source.attackSpeed,
                Traits = new List<Trait>(),
                Color = source.color
            };
            foreach (TraitData trait in source.traits)
            {
                copy.Traits.Add(traitCopies[trait]);
            }
            unitCopies[source] = copy;
            Units.Add(copy);
        }

        foreach (CompData source in data.comps)
        {
            var copy = new Comp { Name = source.compName, Units = new List<CompUnit>() };
            foreach (CompSlot slot in source.slots)
            {
                copy.Units.Add(new CompUnit { Unit = unitCopies[slot.unit], Hex = slot.hex });
            }
            Comps.Add(copy);
        }
    }

    public Unit FindUnit(string name)
    {
        return Units.Find(unit => unit.Name == name);
    }

    public Trait FindTrait(string name)
    {
        return Traits.Find(trait => trait.Name == name);
    }
}
