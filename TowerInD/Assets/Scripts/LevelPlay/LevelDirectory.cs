using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class LevelDirectory
{
    private static string customFileName;
    private static TextAsset storyMap;
    private static int storyIsland;
    private static int storyStage;
    private static bool finalStoryStage;

    public static bool IsStoryLevel => storyMap != null;
    public static List<GameObject> ExcludedUnits { get; private set; }

    public static void SetCustomLevel(string fileName)
    {
        customFileName = fileName;
        storyMap = null;
        ExcludedUnits = null;
    }

    public static void SetStoryLevel(TextAsset map, List<GameObject> excludedUnits, int island, int stage, bool finalStage)
    {
        customFileName = null;
        storyMap = map;
        storyIsland = island;
        storyStage = stage;
        finalStoryStage = finalStage;
        ExcludedUnits = excludedUnits;
    }

    public static void RecordStoryVictory()
    {
        if (storyMap != null)
            StoryProgress.CompleteStage(storyIsland, storyStage, finalStoryStage);
    }

    public static LevelData Load()
    {
        if (storyMap != null)
            return LevelData.Read(storyMap.text);

        if (string.IsNullOrEmpty(customFileName))
            return null;

        string path = Path.Combine(Application.persistentDataPath, customFileName);
        try
        {
            return LevelData.Read(File.ReadAllText(path));
        }
        catch (IOException exception)
        {
            Debug.LogWarning($"Could not read level '{customFileName}': {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Debug.LogWarning($"Could not read level '{customFileName}': {exception.Message}");
        }
        return null;
    }
}

public enum TurretType
{
    BASIC = 0,
    BOMB = 1,
    SLOW = 2,
    SNIPER = 3,
    BUFFER = 4,
    LINE = 5,
    AREA = 6
}
