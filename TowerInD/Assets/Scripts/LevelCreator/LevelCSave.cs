using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class LevelC : MonoBehaviour
{
    // keep the old JSON field names so gameplay can still read LevelData
    private bool SaveToJSON()
    {
        if (!GenerateNodeRoutes())
        {
            Debug.LogWarning("Finish the paths before saving. " + pathMessage);
            return false;
        }

        MapSave newMSAVE = new MapSave();
        newMSAVE.mapColumnSaves = new List<MapColumnSave>();
        for (int x = 0; x < sizeM; x++)
        {
            newMSAVE.mapColumnSaves.Add(new MapColumnSave());
            newMSAVE.mapColumnSaves[x].tS = new List<TileS>();
            for (int y = 0; y < heightSize; y++)
            {
                if (groundMap[x, y].type != (int)TileType.GRASS)
                {
                    newMSAVE.mapColumnSaves[x].tS.Add(new TileS
                    {
                        placeable = groundMap[x, y].placeable,
                        position = new Vector2Int(x, y),
                        type = groundMap[x, y].type
                    });
                }
            }
        }

        if (waveList != null)
        {
            foreach (Waves wave in waveList)
            {
                if (wave == null) continue;
                wave.enemyIds = new List<string>();
                if (wave.enemies == null) continue;
                foreach (GameObject enemy in wave.enemies)
                    wave.enemyIds.Add(enemy != null ? enemy.name : "");
            }
        }
        NodePathLevelSave levelData = new NodePathLevelSave
        {
            levelName = levelName,
            startingLives = startingLives,
            startingMaterials = startingMaterials,
            mSave = newMSAVE,
            tracksSave = tracks,
            waveSave = waveList,
            spawnTime = Waves.DefaultSpawnInterval,
            breakTime = breakT,
            size = new Vector2Int(sizeM, heightSize),
            nodePathVersion = 1,
            nodePaths = nodePaths.Copy(),
            pathGround = new List<NodePathGround>(pathGround)
        };

        string baseName = CleanFileName(levelName);
        string json = JsonUtility.ToJson(levelData, false);
        string path = Path.Combine(Application.persistentDataPath, baseName + ".json");
        for (int suffix = 2; File.Exists(path); suffix++)
            path = Path.Combine(Application.persistentDataPath, $"{baseName} ({suffix}).json");

        string pendingPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(pendingPath, json);
            File.Move(pendingPath, path);
            return true;
        }
        catch (IOException exception)
        {
            Debug.LogWarning($"Could not save '{levelName}': {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Debug.LogWarning($"Could not save '{levelName}': {exception.Message}");
        }
        finally
        {
            try
            {
                File.Delete(pendingPath);
            }
            catch (IOException exception)
            {
                Debug.LogWarning($"Could not remove the temporary save: {exception.Message}");
            }
            catch (UnauthorizedAccessException exception)
            {
                Debug.LogWarning($"Could not remove the temporary save: {exception.Message}");
            }
        }
        return false;
    }

    // call AFTER your loader has created groundMap and restored the saved terrain
    // this restores the editor graph only; your loader still owns waves and other data
    public bool LoadNodePathsFromJSON(string json)
    {
        NodePathLevelSave data;
        try
        {
            data = JsonUtility.FromJson<NodePathLevelSave>(json);
        }
        catch (ArgumentException)
        {
            SetPathMessage("Could not read the level JSON.");
            return false;
        }

        if (data == null || data.nodePathVersion != 1 || data.nodePaths == null || data.pathGround == null)
        {
            SetPathMessage("This save has no supported node editor data. Older routes can still be used for gameplay.");
            return false;
        }
        if (groundMap == null || data.size.x != groundMap.GetLength(0) || data.size.y != groundMap.GetLength(1))
        {
            SetPathMessage("Create the saved map size and restore its terrain before loading the nodes.");
            return false;
        }

        string message;
        if (!data.nodePaths.Validate(data.size.x, data.size.y, true, out message))
        {
            SetPathMessage(message);
            return false;
        }
        List<List<Vector3Int>> savedRoutes;
        if (!data.nodePaths.BuildRoutes(out savedRoutes, out message))
        {
            SetPathMessage(message);
            return false;
        }

        // every covered tile needs exactly one original terrain record
        HashSet<Vector3Int> covered = new HashSet<Vector3Int>();
        foreach (NodePathNode node in data.nodePaths.nodes)
            covered.Add(node.position);
        foreach (NodePathConnection connection in data.nodePaths.connections)
        {
            foreach (Vector3Int cell in connection.cells)
                covered.Add(cell);
        }
        HashSet<Vector3Int> savedGround = new HashSet<Vector3Int>();
        foreach (NodePathGround tile in data.pathGround)
        {
            if (tile == null || !covered.Contains(tile.position) || !savedGround.Add(tile.position) ||
                tile.type < 0 || tile.type >= tiles.Count || tile.type == (int)TileType.PATH)
            {
                SetPathMessage("The saved terrain underneath the paths is invalid.");
                return false;
            }
        }
        if (!covered.SetEquals(savedGround))
        {
            SetPathMessage("The save is missing terrain underneath a path.");
            return false;
        }
        for (int x = 0; x < data.size.x; x++)
        {
            for (int y = 0; y < data.size.y; y++)
            {
                TileC tile = groundMap[x, y];
                if (tile == null || (tile.type == (int)TileType.PATH && !covered.Contains(new Vector3Int(x, y, 0))))
                {
                    SetPathMessage("Restore the matching saved terrain before loading these nodes.");
                    return false;
                }
            }
        }

        StopPlacement();
        sizeM = data.size.x;
        heightSize = data.size.y;
        nodePaths = data.nodePaths;
        pathGround = data.pathGround;
        mapReady = true;
        RebuildNodeTiles();
        GenerateNodeRoutes();
        UpdateNodeEndButton();
        return true;
    }

    private static string CleanFileName(string input)
    {
        const string invalid = "<>:\"/\\|?*";
        string cleaned = new string(input.Where(character =>
            !char.IsControl(character) && !invalid.Contains(character)).ToArray()).Trim(' ', '.');

        string stem = cleaned.Split('.')[0].TrimEnd().ToUpperInvariant();
        if (stem == "CON" || stem == "PRN" || stem == "AUX" || stem == "NUL" ||
            (stem.Length == 4 && (stem.StartsWith("COM") || stem.StartsWith("LPT")) &&
             "123456789¹²³".Contains(stem[3])))
            cleaned = "_" + cleaned;

        return cleaned;
    }
}

[Serializable]
public class NodePathLevelSave : LevelData
{
    public int nodePathVersion;
    public NodePathGraph nodePaths;
    public List<NodePathGround> pathGround;
}
