using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DataSet", menuName = "Scriptable Objects/DataSet")]
public class DataSet : ScriptableObject
{
    public List<TraitData> traits = new();
    public List<UnitData> units = new();
    public List<CompData> comps = new();
}
