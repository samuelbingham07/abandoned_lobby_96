using System.Collections.Generic;
using UnityEngine;

public class Trait
{
    public string traitName;
    public Color color;
    public List<int> breakpoints = new();
    public List<float> bonuses = new();

    public float BonusFor(int unitCount)
    {
        float bonus = 0f;
        for (int i = 0; i < breakpoints.Count; i++)
        {
            if (unitCount >= breakpoints[i])
            {
                bonus = bonuses[i];
            }
        }
        return bonus;
    }
}

public class Unit
{
    public string unitName;
    public int cost;
    public float hp;
    public float damage;
    public float attackSpeed;
    public List<Trait> traits = new();
    public Color color;
}

public class CompUnit
{
    public Unit unit;
    public Vector2Int hex;
}

public class Comp
{
    public string compName;
    public List<CompUnit> units = new();
}
