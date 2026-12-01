using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Lobby/Trait")]
public class TraitData : ScriptableObject
{
    public string traitName;
    public Color color = Color.white;
    public List<int> breakpoints = new List<int> { 2, 4 };
    public List<float> bonuses = new List<float> { 0.15f, 0.35f };
}
