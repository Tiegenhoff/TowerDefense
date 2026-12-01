using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveCreation : MonoBehaviour
{
    [Tooltip("Prefab registry for loading saved waves by name.")]
    public List<GameObject> enemyCatalog = new List<GameObject>();
    [System.NonSerialized] public List<Waves> enemyWave; // P.S. waves is in Routes Script

    // setup call
    public void EnemySpawn(List<Waves> eWaves, float spawnRate, List<Routes> tracks, float breakTime)
    {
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
                if (prefab == null) { Debug.LogWarning("Enemy prefab '" + id + "' is missing from the wave catalog.", this); continue; }
                wave.enemies.Add(prefab);
            }
        }
        StartCoroutine(RunWaves(spawnRate, breakTime, tracks));
    }

    // run through each wave and initialize enemy gameobjects
    public IEnumerator RunWaves(float spawnRate, float breakTime, List<Routes> tracks)
    {
        int i = 0;
        while (i < enemyWave.Count)
        {
            Debug.Log($"Wave: {i + 1}");
            if (enemyWave[i] == null || enemyWave[i].enemies == null) { i++; continue; }
            foreach (GameObject enemy in enemyWave[i].enemies)
            {
                if (enemy == null) { Debug.LogWarning("Skipping an unresolved enemy in wave " + (i + 1), this); continue; }
                GameObject enemyInitialized = Instantiate(enemy);
                Pathing enemyPath = enemyInitialized.GetComponent<Pathing>();
                
                // pick a random path to follow
                int pathPick = Random.Range (0, tracks.Count);
                enemyPath.BeginPassage(tracks[pathPick].path);

                yield return new WaitForSeconds(spawnRate);
            }

            i++;
            yield return new WaitForSeconds(breakTime);
        }

        yield return null;
    }

}

/*
 * Thinking about it maybe we can make straights combined instead of a point through tile? Might reduce lag if need be
 * Also thinking about how we can maybe group enemies that are moving in the same direction? Not sure
 */