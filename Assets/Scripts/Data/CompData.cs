using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CompSlot
{
    public UnitData unit;
    public Vector2Int hex;
}

[CreateAssetMenu(fileName = "CompData", menuName = "Scriptable Objects/CompData")]
public class CompData : ScriptableObject
{
    public string compName;

    public List<CompSlot> slots = new();
}
