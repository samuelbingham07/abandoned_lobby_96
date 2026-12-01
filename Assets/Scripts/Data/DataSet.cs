using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Lobby/Data Set")]
public class DataSet : ScriptableObject
{
    public List<TraitData> traits = new List<TraitData>();
    public List<UnitData> units = new List<UnitData>();
    public List<CompData> comps = new List<CompData>();
}
