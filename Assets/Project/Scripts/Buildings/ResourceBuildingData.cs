using UnityEngine;

[CreateAssetMenu(fileName = "New resource building data", menuName = "Building/Create new resource building data")]
public class ResourceBuildingData : BuildingData
{
    [SerializeField] private ResourceType _resourceType;
}
