using UnityEngine;

public abstract class BuildingData : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private ResourceType _costResourceType;
    [SerializeField] private int _cost;
    [SerializeField] private float _productionInterval;
}