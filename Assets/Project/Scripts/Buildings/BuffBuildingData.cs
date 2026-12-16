using UnityEngine;

[CreateAssetMenu(fileName = "New buff building data", menuName = "Building/Create new buff building data")]
public class BuffBuildingData : BuildingData
{
    [SerializeField] private BuffType _buffType;
}