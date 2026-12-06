using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public partial class LevelPlay : MonoBehaviour
{
    [Header("PlyrPlaceUnit?")]
    public bool startedPlacement = false;

    [Header("WaveCreationScript")]
    public WaveCreation wc;

    [Header("Level Completion")]
    [SerializeField] private UnityEvent onLevelCompleted = new UnityEvent();

    [Header("WinGame")]
    public GameObject winGUI;

    public UnityEvent OnLevelCompleted => onLevelCompleted;
    public bool IsLevelComplete { get; private set; }

    private IEnumerator StartWaves()
    {
        while (!startedPlacement && !gameOver)
            yield return null;

        if (gameOver)
            yield break;

        wc.EnemySpawn(waveSave, spawnTime, tracksSave, breakTime);

        // All enemies use Pathing, including swarmers summoned by Barracks.
        while (!gameOver && (!wc.FinishedSpawning || FindAnyObjectByType<Pathing>() != null))
            yield return null;

        if (gameOver || IsLevelComplete)
            yield break;

        IsLevelComplete = true;
        onLevelCompleted.Invoke();
    }

    public void LevelVictory()
    {
        winGUI.SetActive(true);
    }
}
