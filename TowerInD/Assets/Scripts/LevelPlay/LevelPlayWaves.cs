using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public partial class LevelPlay : MonoBehaviour
{
    [Header("PlyrPlaceUnit?")]
    public bool startedPlacement = false;

    [Header("WaveCreationScript")]
    public WaveCreation wc;
    [SerializeField] private TMP_Text waveCounter;

    [Header("Level Completion")]
    [SerializeField] private UnityEvent onLevelCompleted = new UnityEvent();

    [Header("WinGame")]
    public GameObject winGUI;

    public UnityEvent OnLevelCompleted => onLevelCompleted;
    public bool IsLevelComplete { get; private set; }

    private IEnumerator StartWaves()
    {
        int shownWave = 0;
        UpdateWaveCounter(shownWave);
        while (!startedPlacement && !gameOver)
            yield return null;

        if (gameOver)
            yield break;

        wc.EnemySpawn(waveSave, spawnTime, tracksSave, breakTime);

        while (!gameOver)
        {
            if (shownWave != wc.CurrentWaveNumber)
            {
                shownWave = wc.CurrentWaveNumber;
                UpdateWaveCounter(shownWave);
            }

            // All enemies use Pathing, including swarmers summoned by Barracks.
            if (wc.FinishedSpawning && FindAnyObjectByType<Pathing>() == null)
                break;

            yield return null;
        }

        if (gameOver || IsLevelComplete)
            yield break;

        IsLevelComplete = true;
        LevelDirectory.RecordStoryVictory();
        onLevelCompleted.Invoke();
    }

    private void UpdateWaveCounter(int currentWave)
    {
        if (waveCounter != null)
            waveCounter.text = $"Wave {currentWave} / {waveSave.Count}";
    }

    public void LevelVictory()
    {
        winGUI.transform.SetAsLastSibling();
        winGUI.SetActive(true);
    }
}
