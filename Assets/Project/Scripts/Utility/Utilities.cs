using System.Collections.Generic;
using UnityEngine;

public static class Utilities
{
    private const float MinVolume = 0.0001f;
    private const float DecibelMultiplier = 20f;

    public static void Shuffle<T>(this List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);

            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    public static float ConvertToDecibels(float value)
    {
        value = Mathf.Max(value, MinVolume);

        return Mathf.Log10(value) * DecibelMultiplier;
    }
}