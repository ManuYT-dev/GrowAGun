using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "MerchantScriptable", menuName = "Scriptable Objects/MerchantScriptable")]
public class MerchantScriptable : ScriptableObject
{
    [SerializeField] private Sections[] _ItemsInSections;

    public Sections[] ItemsInSections
    {
        get => _ItemsInSections;
        set => _ItemsInSections = value;
    }

    public Vector3 currentPosition { get; private set; }
    [SerializeField] private bool stationary;
    [SerializeField] private List<Vector3> positions = new();
    public float staytimer;

    public void NewPosition()
    { 
        System.Random random = new System.Random();
        int idx = random.Next(positions.Count);
        this.currentPosition = positions[idx];           
    }
}


[System.Serializable]
public class Sections
{
    [SerializeField] public List<ItemScriptable> Section;
}
