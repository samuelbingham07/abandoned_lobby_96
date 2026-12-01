using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CompData", menuName = "Scriptable Objects/CompData")]
public class CompData : ScriptableObject
{
    public string compName;

    public Color color = Color.white;

    public List<UnitData> units = new();
}
