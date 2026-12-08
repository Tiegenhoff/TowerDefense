using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveCreation : MonoBehaviour
{
    [Tooltip("Prefab registry for loading saved waves by name.")]
    public List<GameObject> enemyCatalog = new List<GameObject>();
    [System.NonSerialized] public List<Waves> enemyWave; // P.S. waves is in Routes Script

    public bool FinishedSpawning { get; private set; }
    public int CurrentWaveNumber { get; private set; }

    // setup call
    public void EnemySpawn(List<Waves> eWaves, float spawnRate, List<Routes> tracks, float breakTime)
    {
        FinishedSpawning = false;
        CurrentWaveNumber = 0;
        enemyWave = eWaves;
        if (enemyWave == null || tracks == null || tracks.Count == 0)
        {
            Debug.LogWarning("Cannot start waves without a wave list and at least one route.", this);
            return;
        }
        if (enemyCatalog == null || enemyCatalog.Count == 0)
        {
            EnemyCatalog catalog = Resources.Load<EnemyCatalog>("EnemyCatalog");
            if (catalog != null && catalog.enemies != null) enemyCatalog = new List<GameObject>(catalog.enemies);
        }
        foreach (Waves wave in enemyWave)
        {
            if (wave == null || wave.enemyIds == null || wave.enemyIds.Count == 0) continue;
            wave.enemies = new List<GameObject>();
            foreach (string id in wave.enemyIds)
            {
                GameObject prefab = enemyCatalog.Find(item => item != null && item.name == id);
                if (prefab == null)
                {
                    Debug.LogWarning("Enemy prefab '" + id + "' is missing from the wave catalog.", this);
                    continue;
                }
                wave.enemies.Add(prefab);
            }
        }
        StartCoroutine(RunWaves(spawnRate, breakTime, tracks));
    }

    // run through each wave and initialize enemy gameobjects
    public IEnumerator RunWaves(float spawnRate, float breakTime, List<Routes> tracks)
    {
        float legacyInterval = Waves.IsValidInterval(spawnRate) ? spawnRate : Waves.DefaultSpawnInterval;
        int waveIndex = 0;
        while (waveIndex < enemyWave.Count)
        {
            CurrentWaveNumber = waveIndex + 1;
            Debug.Log($"Wave: {CurrentWaveNumber}");
            Waves wave = enemyWave[waveIndex];
            if (wave == null || wave.enemies == null)
            {
                waveIndex++;
                continue;
            }
            float interval = Waves.IsValidInterval(wave.spawnInterval) ? wave.spawnInterval : legacyInterval;
            List<GameObject> enemies = wave.enemies;
            for (int enemyIndex = 0; enemyIndex < enemies.Count; enemyIndex++)
            {
                GameObject enemy = enemies[enemyIndex];
                if (enemy == null)
                {
                    Debug.LogWarning("Skipping an unresolved enemy in wave " + (waveIndex + 1), this);
                    continue;
                }
                GameObject enemyInitialized = Instantiate(enemy);
                Pathing enemyPath = enemyInitialized.GetComponent<Pathing>();
                
                // pick a random path to follow
                int pathIndex = Random.Range(0, tracks.Count);
                enemyPath.BeginPassage(tracks[pathIndex].path);

                if (enemyIndex + 1 < enemies.Count)
                    yield return new WaitForSeconds(interval);
            }

            waveIndex++;
            if (waveIndex < enemyWave.Count)
                yield return new WaitForSeconds(breakTime);
        }

        FinishedSpawning = true;
    }

}

/*
 * Thinking about it maybe we can make straights combined instead of a point through tile? Might reduce lag if need be
 * Also thinking about how we can maybe group enemies that are moving in the same direction? Not sure
 */