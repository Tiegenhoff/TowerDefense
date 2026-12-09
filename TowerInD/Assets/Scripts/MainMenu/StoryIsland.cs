using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class StoryIsland : MonoBehaviour
{
    [SerializeField] private StoryLevelSelect levelSelect;
    [SerializeField, Min(1)] private int islandNumber = 1;
    [SerializeField] private TextAsset[] stageMaps;

    private bool CanOpen => stageMaps != null && stageMaps.Length > 0 && stageMaps[0] != null
        && StoryProgress.IsIslandUnlocked(islandNumber);

    private void OnEnable()
    {
        Button button = GetComponent<Button>();
        button.interactable = CanOpen;

        CanvasGroup visuals = GetComponent<CanvasGroup>();
        if (visuals == null)
            visuals = gameObject.AddComponent<CanvasGroup>();
        visuals.alpha = button.interactable ? 1f : 0.45f;
    }

    public void OpenMission()
    {
        if (CanOpen)
            levelSelect.OpenMission(islandNumber, stageMaps);
    }
}
