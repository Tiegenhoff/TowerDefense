using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class LevelC : MonoBehaviour
{

    // the actual Wave Controller
    [Header("WaveController")]
    private List<Waves> waveList;
    public WaveCreation wc;

    // the wave lists
    [Header("WaveControllerUI")]
    public GameObject waveUI;           // the main ui parent
    public List<GameObject> waveListsUI;
    public GameObject wavePrefab;
    public GameObject waveEnemyPrefab;
    public GameObject amtInput;         // the input field for amount
    public GameObject waveInput;        // time between waves
    [Header("WaveUIDirectory")]
    public GameObject waveListParent;

    private GameObject selectedEnemy;   // selected enemy to add
    private Image selectedImage;
    private Color selectedColor;

    [Header("EnemySelection")]
    public Image enemySelectionImage;
    public TextMeshProUGUI enemyName;
    public TextMeshProUGUI enemyStats;

    [Header("ButtonTopUI")]
    public GameObject savePrefab;
    private GameObject currentSaveButton;

    // spawning
    private float breakT;

    [Header("Starting Resources")]
    [SerializeField] private TMP_InputField startingLivesInput;
    private int startingLives;
    [SerializeField] private TMP_InputField startingWoodInput;
    [SerializeField] private TMP_InputField startingBrickInput;
    [SerializeField] private TMP_InputField startingSteelInput;
    [SerializeField] private TMP_Text waveSetupStatus;
    private StartingMaterials startingMaterials;

    // setup
    public void SetupWaveControl()
    {
        waveListsUI = new List<GameObject>();
        waveList = new List<Waves>();
        AddWave();

        waveSetupStatus.text = "";
        waveUI.SetActive(true);

        // setup save button
        currentSaveButton = Instantiate(savePrefab);
        currentSaveButton.transform.SetParent(topBar.transform, false);
        currentSaveButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ConfirmWaveSelection);
    }


    // get the current selection via enemy button press call
    public void SelectEnemy(GameObject button)
    {
        selectedEnemy = button.GetComponent<EnemyButton>().enemyPrefab;
        selectedImage = button.GetComponent<Image>(); // this needs to be fixed btw
        selectedColor = button.transform.GetChild(0).GetComponent<Image>().color;

        // set selected
        enemySelectionImage.gameObject.SetActive(true);
        enemySelectionImage.sprite = selectedImage.sprite;
        enemySelectionImage.color = selectedColor;
        enemyName.text = "Selected Enemy: " + selectedEnemy.name;
        EnemyModifiers stats = selectedEnemy.GetComponent<EnemyModifiers>();
        EnemyAbility special = selectedEnemy.GetComponent<EnemyAbility>();
        if (stats != null)
        {
            string type = stats.materialType.ToString();
            string weakness = stats.materialType == EnemyMaterialType.Wood ? "Fire x2, Steel x2, Explosive x3" :
                stats.materialType == EnemyMaterialType.Brick ? "Fire x0.25, Steel x1, Explosive x2, Basic x0.3" :
                "Fire x0.75, Steel x0.4, Explosive x1, Basic x0.15";
            enemyStats.text = $"Health: {stats.enemyHealth} | {type}\n{weakness}" +
                (special != null ? "\n" + special.Description() : "");
        }

    }


    // add to the current wave
    public void AddEnemy()
    {
        if (selectedEnemy == null || selectedImage == null)
            return;

        if (waveList == null || waveList.Count == 0)
            return;

        int waveNum = waveList.Count - 1;

        // get amount of enemies and put that many in
        for (int i = GetInput(amtInput); i > 0; i--)
        {
            // on first run setup ui portion
            if (i == GetInput(amtInput))
            {
                GameObject parent = waveListsUI[waveNum].transform.Find("EnemyData").gameObject;
                GameObject enemyIcon = Instantiate(waveEnemyPrefab, parent.transform);

                enemyIcon.GetComponent<Image>().sprite = selectedImage.sprite;
                enemyIcon.GetComponent<Image>().color = selectedColor;
                enemyIcon.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = i.ToString();
            }

            waveList[waveNum].enemies.Add(selectedEnemy);
        }
    }

    // remove the last entry
    public void CutEnemy()
    {
        if (waveList == null || waveList.Count == 0)
            return;

        int waveNum = waveList.Count - 1;

        if (waveList[waveNum].enemies == null || waveList[waveNum].enemies.Count == 0)
            return;

        GameObject enemyIcon = waveListsUI[waveNum].transform.Find("EnemyData").gameObject;
        enemyIcon = enemyIcon.transform.GetChild(enemyIcon.transform.childCount - 1).gameObject;

        int numberToCut = int.Parse(enemyIcon.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text);
        Destroy(enemyIcon);

        for (int i = numberToCut; i > 0; i--)
            waveList[waveNum].enemies.RemoveAt(waveList[waveNum].enemies.Count - 1);
    }

    // add a wave
    public void AddWave()
    {
        GameObject row = Instantiate(wavePrefab, waveListParent.transform);
        waveListsUI.Add(row);
        waveList.Add(new Waves
        {
            enemies = new List<GameObject>(),
            spawnInterval = Waves.DefaultSpawnInterval
        });
        row.transform.Find("WaveTitle").GetComponent<TMP_Text>().text = $"Wave {waveList.Count}";
    }

    // remove a wave
    public void CutWave()
    {
        if (waveList == null || waveList.Count == 0 || waveListsUI == null || waveListsUI.Count == 0)
            return;

        int waveNum = waveList.Count - 1;

        //Destroy(waveListParent.transform.GetChild(waveListParent.transform.childCount - 1).gameObject);
        Destroy(waveListsUI[waveNum]);
        waveListsUI.RemoveAt(waveNum);
        waveList.RemoveAt(waveNum);
    }

    // getting the amount of enemies from the input field
    public int GetInput(GameObject inputT)
    {
        TMP_InputField input = inputT.GetComponent<TMP_InputField>();
        int.TryParse(input.text, out int amount);

        return amount;
    }
    public float GetInputF(GameObject inputT)
    {
        TMP_InputField input = inputT.GetComponent<TMP_InputField>();
        float.TryParse(input.text, out float amount);

        return amount;
    }

    public void ConfirmWaveSelection()
    {
        breakT = GetInputF(waveInput);
        if (!Waves.IsValidInterval(breakT))
        {
            waveSetupStatus.text = "Enter a positive time between waves.";
            return;
        }

        for (int i = 0; i < waveList.Count; i++)
        {
            GameObject input = waveListsUI[i].transform.Find("SpawnInterval").gameObject;
            float interval = GetInputF(input);
            if (!Waves.IsValidInterval(interval))
            {
                waveSetupStatus.text = $"Enter a positive spawn interval for Wave {i + 1}.";
                return;
            }

            waveList[i].spawnInterval = interval;
        }

        if (!int.TryParse(startingWoodInput.text, out int wood) || wood < 0 ||
            !int.TryParse(startingBrickInput.text, out int brick) || brick < 0 ||
            !int.TryParse(startingSteelInput.text, out int steel) || steel < 0)
        {
            waveSetupStatus.text = "Enter a whole number of 0 or more for each material.";
            return;
        }

        if (!int.TryParse(startingLivesInput.text, out int lives) || lives < 0)
        {
            waveSetupStatus.text = "Enter a whole number of 0 or more for starting lives.";
            return;
        }

        startingLives = lives;
        startingMaterials = new StartingMaterials { wood = wood, brick = brick, steel = steel };
        if (!SaveToJSON())
        {
            waveSetupStatus.text = "Could not save the level. Check the path and try again.";
            return;
        }

        waveUI.SetActive(false);
        Destroy(currentSaveButton);
        wc.EnemySpawn(waveList, Waves.DefaultSpawnInterval, tracks, breakT);
    }
}
