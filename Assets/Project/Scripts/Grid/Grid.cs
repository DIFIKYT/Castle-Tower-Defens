using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{
    [SerializeField] private GridBuilder _gridBuilder;

    private List<Platform> _currentPlatforms = new();

    public void Create()
    {
        _currentPlatforms = _gridBuilder.Create();
    }

    public Platform GetPlatform(int column, int row)
    {
        foreach (Platform platform in _currentPlatforms)
            if (platform.PositionInGrid == new Vector2(column, row))
                return platform;

        return null;
    }
}