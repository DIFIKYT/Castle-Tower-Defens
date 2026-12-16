using UnityEngine;

public class Platform : MonoBehaviour
{
    private Vector2Int _positionInGrid;
    private Building _building;

    public Vector2Int PositionInGrid => _positionInGrid;
    public Building Building => _building;
    public bool IsBusy => _building != null;

    public void Initialize(int column, int row)
    {
        _positionInGrid = new(column, row);
    }

    public void SetBuilding(Building building)
    {
        _building = building;
    }
}