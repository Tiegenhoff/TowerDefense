using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Routes
{
    public List<Vector3> path;
}

[System.Serializable]
public class Waves
{
    public const float DefaultSpawnInterval = 1f;

    public List<GameObject> enemies;
    // Zero means an older save still uses the level-wide spawnTime.
    public float spawnInterval;
    // Stable prefab names survive scene changes and application restarts.
    public List<string> enemyIds;

    public static bool IsValidInterval(float seconds)
    {
        return seconds > 0f && !float.IsInfinity(seconds);
    }
}