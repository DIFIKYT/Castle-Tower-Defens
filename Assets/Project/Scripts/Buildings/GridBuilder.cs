using System.Collections.Generic;
using System.Linq;
using com.cyborgAssets.inspectorButtonPro;
using UnityEngine;

public class GridBuilder : MonoBehaviour
{
    [SerializeField] private Platform _prefab;
    [SerializeField] private int _weight;
    [SerializeField] private int _height;
    [SerializeField] private float _distanceBetweenPlatformsHorizontal;
    [SerializeField] private float _distanceBetweenPlatformsVertical;

    private List<Platform> _currentPlatforms = new();

    private void OnEnable()
    {
        DestroyPlatforms();
    }

    private void OnDisable()
    {
        DestroyPlatforms();
    }

    [ExecuteAlways]
    private void OnValidate()
    {
        if (_currentPlatforms.Any() == false)
            return;

        PlacePlatforms();
    }

    // First version
    // private void PlacePlatforms()
    // {
    //     int currentPlatformNumber = 0;

    //     for (int i = 0; i < _height; i++)
    //     {
    //         for (int j = 0; j < _weight; j++)
    //         {
    //             Platform currentPlatform = _currentPlatforms[currentPlatformNumber++];
    //             Vector3 newPosition = new(transform.position.x + (j * _distanceBetweenPlatformsHorizontal), transform.position.y, transform.position.z + (i * _distanceBetweenPlatformsVertical));
    //             currentPlatform.transform.position = newPosition;
    //         }
    //     }
    // }

    private void PlacePlatforms()
    {
        int currentPlatformNumber = 0;

        for (int i = 0; i < _height; i++)
        {
            for (int j = 0; j < _weight; j++)
            {
                Platform currentPlatform = _currentPlatforms[currentPlatformNumber++];
                Vector3 newPosition = new(transform.position.x + (j * _distanceBetweenPlatformsHorizontal), transform.position.y, transform.position.z + (i * _distanceBetweenPlatformsVertical));
                currentPlatform.transform.position = newPosition;
            }
        }
    }

    [ProButton]
    public void SpawnPlatforms()
    {
        if (_currentPlatforms.Count > 0)
            return;

        int countPlatforms = _weight * _height;

        for (int i = 0; i < countPlatforms; i++)
            _currentPlatforms.Add(Instantiate(_prefab, transform));
    }

    [ProButton]
    public void DestroyPlatforms()
    {
        if (_currentPlatforms.Count <= 0)
            return;

        for (int i = _currentPlatforms.Count - 1; i >= 0; i--)
        {
            DestroyImmediate(_currentPlatforms[i].gameObject);
            _currentPlatforms.RemoveAt(i);
        }
    }
}