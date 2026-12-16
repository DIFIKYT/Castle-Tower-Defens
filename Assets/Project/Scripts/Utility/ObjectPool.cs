using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> where T : MonoBehaviour
{
    private readonly T _prefab;
    private readonly Transform _startParent;
    private readonly Queue<T> _pool;

    public ObjectPool(T prefab, Transform startParent)
    {
        _prefab = prefab;
        _startParent = startParent;
        _pool = new();
    }

    public T Get()
    {
        if (_pool.Count == 0)
            Create();

        T item = _pool.Dequeue();
        item.gameObject.SetActive(true);

        return item;
    }

    public void Release(T item)
    {
        _pool.Enqueue(item);
        item.transform.SetParent(_startParent, false);
        item.transform.localPosition = Vector3.zero;
        item.transform.localRotation = Quaternion.identity;
        item.gameObject.SetActive(false);
    }

    private T Create()
    {
        T item = Object.Instantiate(_prefab);

        _pool.Enqueue(item);
        item.transform.SetParent(_startParent, false);
        item.gameObject.SetActive(false);

        return item;
    }
}