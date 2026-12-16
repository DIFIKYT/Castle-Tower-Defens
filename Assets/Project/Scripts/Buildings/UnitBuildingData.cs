using UnityEngine;

[CreateAssetMenu(fileName = "New unit building data", menuName = "Building/Create new unit building data")]
public class UnitBuildingData : BuildingData
{
    [SerializeField] private UnitType _unitType;
}