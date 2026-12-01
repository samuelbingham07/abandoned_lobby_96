using System.Collections.Generic;
using UnityEngine;

public class Trait
{
    public string Name;
    public Color Color;
    public List<int> Breakpoints;
    public List<float> Bonuses;

    public float BonusFor(int unitCount)
    {
        float bonus = 0f;
        for (int i = 0; i < Breakpoints.Count; i++)
        {
            if (unitCount >= Breakpoints[i])
            {
                bonus = Bonuses[i];
            }
        }
        return bonus;
    }
}

public class Unit
{
    public string Name;
    public int Cost;
    public float Hp;
    public float Damage;
    public float AttackSpeed;
    public List<Trait> Traits;
    public Color Color;
}

public class CompUnit
{
    public Unit Unit;
    public Vector2Int Hex;
}

public class Comp
{
    public string Name;
    public List<CompUnit> Units;
}
