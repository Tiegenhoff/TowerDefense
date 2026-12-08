using UnityEngine;

public class StoryIsland : MonoBehaviour
{
    [SerializeField] private StoryLevelSelect levelSelect;
    [SerializeField] private TextAsset[] stageMaps;

    public void OpenMission()
    {
        levelSelect.OpenMission(stageMaps);
    }
}
