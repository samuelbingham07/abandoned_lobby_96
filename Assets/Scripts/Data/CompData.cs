using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CompSlot
{
    public UnitData unit;
    public Vector2Int hex;
}

[CreateAssetMenu(menuName = "Lobby/Comp")]
public class CompData : ScriptableObject
{
    public string compName;
    public List<CompSlot> slots = new List<CompSlot>();
}
