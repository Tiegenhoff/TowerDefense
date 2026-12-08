using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;

public partial class LevelC : MonoBehaviour
{
    public int sizeM = 18;           //Pick Map Size
    private int heightSize;         //Map size height
    public Tilemap groundTilemap;   //Base Level Ground Tilemap

    public List<AutoTile> tiles;    //List Of Tiles, Use Enum TileType


    [System.NonSerialized] public TileC start;             //Starting Tile AT EDGE
    [System.NonSerialized] public TileC last;              //Ending Tile AT EDGE
    [System.NonSerialized] public List<TileC> last2;       //Ending Tile AT EDGE

    [System.NonSerialized] public TileC[,] groundMap;     //2D Array Containing The Tiles


    // pathing
    [System.NonSerialized] public List<Routes> tracks;

    private bool pickingSetup;
    private bool mapReady;

    [Header("Selection")]
    public GameObject selectionUI;
    public GameObject sizeInput;
    [SerializeField] private TMP_Text selectionPrompt;
    private string levelName;

    void Start()
    {
        string filePath = Application.persistentDataPath;
        Debug.Log(filePath);

        StartCoroutine(Setup());

    }
    public IEnumerator Setup()
    {
        // get placement setup
        yield return StartCoroutine(SelectionLoop());

        // generate and setup tiles
        yield return StartCoroutine(PlaceTiles());
        yield return null;
    }


    // Ask for a name before showing the map size prompt.
    public IEnumerator SelectionLoop()
    {
        levelName = null;
        sizeM = 0;
        pickingSetup = true;

        TMP_InputField input = sizeInput.GetComponent<TMP_InputField>();
        input.contentType = TMP_InputField.ContentType.Standard;
        input.characterLimit = 64;
        input.textComponent.richText = false;
        input.SetTextWithoutNotify("");
        selectionPrompt.text = "Level Name";
        ((TMP_Text)input.placeholder).text = "Enter a name";
        selectionUI.SetActive(true);

        while (pickingSetup)
            yield return null;

        selectionUI.SetActive(false);

        yield return null;
    }







    public IEnumerator PlaceTiles()
    {
        mapReady = false;
        ResetNodePaths();
        groundTilemap.ClearAllTiles();

        //setup boundries
        heightSize = (int)(sizeM * .56);

        //setup array
        groundMap = new TileC[sizeM, heightSize];

        int h = 0;
        int v = 0;
        for (int x = 0; x < sizeM; x++)
        {
            v = 0;
            for (int y = 0; y < heightSize; y++)
            {
                Debug.Log($"{h}, {v}");
                Vector3Int cell = new Vector3Int(x, y, 0);
                groundMap[h, v] = NewGroundTile(cell, (int)TileType.GRASS, true);
                groundTilemap.SetTile(new Vector3Int(x, y, 0), tiles[(int)TileType.GRASS]);

                v++;
                yield return new WaitForSeconds(0.002f);
            }
            h++;
        }
        mapReady = true;
    }



    public void CompleteSelection()
    {
        if (!pickingSetup)
            return;

        TMP_InputField input = sizeInput.GetComponent<TMP_InputField>();
        if (levelName == null)
        {
            string name = input.text.Trim();
            if (string.IsNullOrEmpty(CleanFileName(name)))
            {
                selectionPrompt.text = "Enter a level name";
                return;
            }

            levelName = name;
            input.SetTextWithoutNotify("");
            input.contentType = TMP_InputField.ContentType.IntegerNumber;
            input.characterLimit = 2;
            selectionPrompt.text = "Map Size";
            ((TMP_Text)input.placeholder).text = "6–32";
            input.ActivateInputField();
            return;
        }

        sizeM = GetInput(sizeInput);
        if (sizeM > 5 && sizeM < 33)
            pickingSetup = false;
    }
}
