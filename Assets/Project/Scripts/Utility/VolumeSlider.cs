using System;
using UnityEngine;

public class VolumeSlider : MonoBehaviour
{
    private const int HalfWidthDivisor = 2;

    [SerializeField] private RectTransform _background;
    [SerializeField] private RectTransform _fill;
    [SerializeField] private RectTransform _handle;

    [SerializeField] private float _minValue = 0f;
    [SerializeField] private float _maxValue = 1f;

    private float _currentValue;

    private float _width;
    private float _positionMin;
    private float _positionMax;
    private bool _isDragging;

    public event Action<float> ValueChanged;

    public float CurrentValue => _currentValue;

    private void Awake()
    {
        _width = _background.rect.width;
        _positionMin = -_width / HalfWidthDivisor;
        _positionMax = _width / HalfWidthDivisor;
    }

    private void Update()
    {
        TryStartDrag();

        if (_isDragging)
            Drag();

        TryStopDrag();
    }

    public void SetValue(float value)
    {
        SetValueWithoutNotify(value);

        ValueChanged?.Invoke(_currentValue);
    }

    public void SetValueWithoutNotify(float value)
    {
        _currentValue = Mathf.Clamp(value, _minValue, _maxValue);

        UpdateVisual();
    }

    private void TryStartDrag()
    {
        if (Input.GetMouseButtonDown(0))
            _isDragging = IsHit(GetLocalCoordinates());
    }

    private void TryStopDrag()
    {
        if (Input.GetMouseButtonUp(0))
            _isDragging = false;
    }

    private void Drag()
    {
        SetValue(ConvertPositionToValue(GetLocalCoordinates().x));
    }

    private Vector2 GetLocalCoordinates()
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_background, Input.mousePosition, null, out Vector2 localPoint);

        return localPoint;
    }

    private bool IsHit(Vector2 localPoint)
    {
        return _background.rect.Contains(localPoint);
    }

    private float ConvertPositionToValue(float positionX)
    {
        float inverseLerped = Mathf.InverseLerp(_positionMin, _positionMax, positionX);

        return inverseLerped;
    }

    private void UpdateVisual()
    {
        float normalizedValue = Mathf.InverseLerp(_minValue, _maxValue, _currentValue);

        MoveHandle(normalizedValue);
        StretchFill(normalizedValue);
    }

    private void MoveHandle(float normalizedValue)
    {
        float handlePositionX = Mathf.Lerp(_positionMin, _positionMax, normalizedValue);

        _handle.anchoredPosition = new(handlePositionX, _handle.anchoredPosition.y);
    }

    private void StretchFill(float normalizedValue)
    {
        float width = _width * normalizedValue;

        _fill.sizeDelta = new(width, _fill.sizeDelta.y);
    }
}