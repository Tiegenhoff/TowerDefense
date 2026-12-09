using UnityEngine;

public static class StoryProgress
{
    public static bool IsIslandUnlocked(int island)
    {
        return island == 1 || (island > 1 && PlayerPrefs.GetInt(IslandKey(island - 1)) == 1);
    }

    public static bool IsStageUnlocked(int island, int stage)
    {
        return IsIslandUnlocked(island) &&
            (stage == 1 || (stage > 1 && PlayerPrefs.GetInt(StageKey(island, stage - 1)) == 1));
    }

    public static void CompleteStage(int island, int stage, bool finalStage)
    {
        if (!IsStageUnlocked(island, stage))
            return;

        PlayerPrefs.SetInt(StageKey(island, stage), 1);
        if (finalStage)
            PlayerPrefs.SetInt(IslandKey(island), 1);
        PlayerPrefs.Save();
    }

    private static string IslandKey(int island) => $"Story.Island.{island}.Complete";
    private static string StageKey(int island, int stage) => $"Story.Island.{island}.Stage.{stage}.Complete";
}
