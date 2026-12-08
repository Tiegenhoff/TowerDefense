using System.Collections.Generic;
using System;
using UnityEngine;

[System.Serializable]
public class LevelData
{
    public const int DefaultStartingLives = 100;

    public string levelName;
    // Older JSON files omit this field. A saved zero is a valid value.
    public int startingLives = -1;
    public StartingMaterials startingMaterials;
    public MapSave mSave;
    public List<Routes> tracksSave;
    public List<Waves> waveSave;

    public float spawnTime;
    public float breakTime;

    public Vector2Int size;

    public int GetStartingLives(int fallback = DefaultStartingLives)
    {
        return startingLives >= 0 ? startingLives : fallback;
    }

    public static LevelData Read(string json)
    {
        try
        {
            LevelData level = new LevelData();
            JsonUtility.FromJsonOverwrite(json, level);
            if (level.size.x > 0 && level.size.y > 0 &&
                level.mSave?.mapColumnSaves?.Count == level.size.x &&
                level.tracksSave != null && level.waveSave != null)
                return level;
        }
        catch (ArgumentException exception)
        {
            Debug.LogWarning($"Invalid level JSON: {exception.Message}");
        }

        return null;
    }
}

[Serializable]
public class StartingMaterials
{
    public int wood = 5;
    public int brick;
    public int steel;
}



[System.Serializable]
public class MapSave
{
    public List<MapColumnSave> mapColumnSaves;
}

[System.Serializable]
public class MapColumnSave
{
    public List<TileS> tS;
}

[System.Serializable]

public class TileS
{
    public bool placeable;      //Can Units Be Placed On Me?
    public Vector2Int position; //Position in groundMap
    public int type;            //(int)TileType.GRASS etc
}