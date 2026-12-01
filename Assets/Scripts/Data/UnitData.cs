using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitData", menuName = "Scriptable Objects/UnitData")]
public class UnitData : ScriptableObject
{
    public string unitName;

    [Range(1, 3)] public int cost = 1;

    public float hp = 550f;
    public float damage = 45f;
    public float attackSpeed = 0.65f;

    public List<TraitData> traits = new();

    public Color color = Color.white;
}
