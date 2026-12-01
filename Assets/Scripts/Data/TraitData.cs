using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TraitData", menuName = "Scriptable Objects/TraitData")]
public class TraitData : ScriptableObject
{
    public string traitName;

    public Color color = Color.white;

    public List<int> breakpoints = new() { 2, 4 };

    public List<float> bonuses = new() { 0.15f, 0.35f };
}
