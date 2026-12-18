using System.Collections.Generic;
using UnityEngine;

public sealed class ChestSpawner : MonoBehaviour
{
    [SerializeField] private Chest chestPrefab;
    [SerializeField] private ItemData cabbage;
    [SerializeField] private ItemData repair;
    [SerializeField, Min(1)] private int chestCount = 14;
    [SerializeField, Range(0, 1)] private float repairChance = 0.45f;
    [SerializeField] private Transform[] spawnPoints;
    public bool Spawn(int goal)
    {
        if (chestPrefab == null || cabbage == null || repair == null ||
            cabbage.Kind != ItemKind.Cabbage || repair.Kind != ItemKind.Repair) return false;
        List<Transform> points = new List<Transform>();
        if (spawnPoints != null)
            foreach (Transform point in spawnPoints)
                if (point != null && !points.Contains(point)) points.Add(point);
        Shuffle(points);
        int minimum = Mathf.CeilToInt(Mathf.Max(1, goal) / (float)cabbage.Amount);
        // Keep enough cabbages even if the configured chest count is too small.
        int count = Mathf.Min(points.Count, Mathf.Max(chestCount, minimum));
        if (count < minimum) return false;
        List<ItemData> contents = new List<ItemData>();
        for (int i = 0; i < count; i++)
            contents.Add(i < minimum || Random.value >= repairChance ? cabbage : repair);
        Shuffle(contents);
        for (int i = 0; i < count; i++)
        {
            Chest chest = Instantiate(chestPrefab, points[i].position, points[i].rotation, transform);
            chest.Initialize(contents[i]);
        }
        return true;
    }
    private static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            T temp = list[i]; list[i] = list[j]; list[j] = temp;
        }
    }
}
