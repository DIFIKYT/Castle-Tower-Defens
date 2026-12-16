using UnityEngine;

public class GameplaySession : MonoBehaviour
{
    [SerializeField] private Grid _grid;

    private void Start()
    {
        _grid.Create();
    }
}