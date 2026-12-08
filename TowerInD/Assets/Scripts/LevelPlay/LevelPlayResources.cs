using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public partial class LevelPlay : MonoBehaviour
{
    [Header("Lives and Materials")]
    [Min(0)] public int startingLives = 100;
    public float lives { get; private set; }
    public TMP_Text livesText;
    public TMP_Text materialTotalText;
    [SerializeField] private GameObject materialCounterRow;
    public RectTransform healthShakeTarget;
    public float shakeDuration = 0.3f;
    public float shakeStrength = 8f;

    [Header("Level Materials (editable during Play mode)")]
    [Min(0)] public int wood = (LevelDirectory.startingWood != 0) ? LevelDirectory.startingWood : 5;
    [Min(0)] public int brick = (LevelDirectory.startingBrick != 0) ? LevelDirectory.startingBrick : 0;
    [Min(0)] public int steel = (LevelDirectory.startingSteel != 0) ? LevelDirectory.startingSteel : 0;
    private int shownWood = -1, shownBrick = -1, shownSteel = -1;
    private Coroutine shakeRoutine;
    private Vector2 shakeOrigin;
    private bool shaking;
    private readonly Dictionary<Vector3Int, GameObject> placedUnits = new Dictionary<Vector3Int, GameObject>();
    private GameObject selectedRadius;
    private GameObject selectedUnit;
    
    [Header("Material Counters")]
    public Sprite brickMaterialSprite;
    public Sprite steelMaterialSprite;
    private GameObject woodCounter, brickCounter, steelCounter;
    private TMP_Text woodCountText, brickCountText, steelCountText;
    
    [Header("Enemy Health Display")]
    public bool showEnemyHealth;
    [SerializeField] private TMP_Text healthToggleLabel;

    public void ToggleEnemyHealth()
    {
        showEnemyHealth = !showEnemyHealth;
        if (healthToggleLabel != null)
            healthToggleLabel.text = showEnemyHealth ? "Enemy HP: ON" : "Enemy HP: OFF";
    }

    private void InitializeLevelResources()
    {
        lives = Mathf.Max(0, startingLives);
        wood = Mathf.Max(0, wood); brick = Mathf.Max(0, brick); steel = Mathf.Max(0, steel);
        SetupMaterialCounters();
        RefreshResourceUI();
        CreateLevelMenus();
        if (lives <= 0) ShowGameOver();
    }

    public int GetMaterialAmount(string id)
    {
        if (string.Equals(id, "Wood", StringComparison.OrdinalIgnoreCase)) return Mathf.Max(0, wood);
        if (string.Equals(id, "Brick", StringComparison.OrdinalIgnoreCase)) return Mathf.Max(0, brick);
        if (string.Equals(id, "Steel", StringComparison.OrdinalIgnoreCase)) return Mathf.Max(0, steel);
        return 0;
    }
    public void AddMaterial(string id, int amount)
    {
        if (amount <= 0) return;
        if (string.Equals(id, "Wood", StringComparison.OrdinalIgnoreCase)) wood += amount;
        else if (string.Equals(id, "Brick", StringComparison.OrdinalIgnoreCase)) brick += amount;
        else if (string.Equals(id, "Steel", StringComparison.OrdinalIgnoreCase)) steel += amount;
        else { Debug.LogWarning("Unknown material: " + id, this); return; }
        RefreshResourceUI();
    }

    public void LoseLives(float amount)
    {
        if (amount <= 0 || lives <= 0) return;
        lives = Mathf.Max(0f, lives - amount);
        RefreshResourceUI();
        if (healthShakeTarget != null)
        {
            if (shakeRoutine != null) StopCoroutine(shakeRoutine);
            if (!shaking) shakeOrigin = healthShakeTarget.anchoredPosition;
            shaking = true;
            shakeRoutine = StartCoroutine(ShakeHealth());
        }
        if (lives <= 0) ShowGameOver();
    }

    private void RefreshResourceUI()
    {
        if (livesText != null) livesText.text = lives.ToString("0.##");
        UpdateMaterialCounter(woodCounter, woodCountText, GetMaterialAmount("Wood"));
        UpdateMaterialCounter(brickCounter, brickCountText, GetMaterialAmount("Brick"));
        UpdateMaterialCounter(steelCounter, steelCountText, GetMaterialAmount("Steel"));
        shownWood = wood; shownBrick = brick; shownSteel = steel;
    }

    private void SetupMaterialCounters()
    {
        if (materialTotalText == null) return;
        // The new HUD nests the amount inside the front panel of the grid row.
        woodCounter = materialCounterRow != null ? materialCounterRow : materialTotalText.transform.parent.gameObject;
        woodCountText = materialTotalText;
        Transform parent = woodCounter.transform.parent;
        brickCounter = Instantiate(woodCounter, parent);
        steelCounter = Instantiate(woodCounter, parent);
        brickCounter.name = "Brick Counter";
        steelCounter.name = "Steel Counter";
        woodCounter.name = "Wood Counter";
        brickCountText = brickCounter.GetComponentInChildren<TMP_Text>(true);
        steelCountText = steelCounter.GetComponentInChildren<TMP_Text>(true);
        SetMaterialCounterIcon(brickCountText, brickMaterialSprite, Color.white);
        SetMaterialCounterIcon(steelCountText, steelMaterialSprite != null ? steelMaterialSprite : brickMaterialSprite,
            steelMaterialSprite != null ? Color.white : Color.gray);
    }

    private void SetMaterialCounterIcon(TMP_Text label, Sprite sprite, Color tint)
    {
        if (label == null) return;
        Transform icon = label.transform.parent.Find("MatImg");
        if (icon == null || !icon.TryGetComponent(out Image image)) return;
        if (sprite != null) image.sprite = sprite;
        image.color = tint;
    }

    private void UpdateMaterialCounter(GameObject counter, TMP_Text label, int amount)
    {
        if (label != null) label.text = amount.ToString();
        if (counter != null) counter.SetActive(amount > 0);
    }

    public bool TrySpendMaterial(string id, int amount)
    {
        if (amount <= 0) return true;
        if (GetMaterialAmount(id) < amount) return false;
        if (string.Equals(id, "Wood", StringComparison.OrdinalIgnoreCase)) wood -= amount;
        else if (string.Equals(id, "Brick", StringComparison.OrdinalIgnoreCase)) brick -= amount;
        else if (string.Equals(id, "Steel", StringComparison.OrdinalIgnoreCase)) steel -= amount;
        else return false;
        RefreshResourceUI();
        return true;
    }

    private IEnumerator ShakeHealth()
    {
        float elapsed = 0f;
        while (elapsed < shakeDuration && healthShakeTarget != null)
        {
            elapsed += Time.unscaledDeltaTime;
            healthShakeTarget.anchoredPosition = shakeOrigin + UnityEngine.Random.insideUnitCircle * shakeStrength;
            yield return null;
        }
        if (healthShakeTarget != null) healthShakeTarget.anchoredPosition = shakeOrigin;
        shaking = false;
        shakeRoutine = null;
    }

    private void RegisterPlacedUnit(GameObject unit, Vector3Int cell)
    {
        cell.z = 0;
        placedUnits[cell] = unit;
    }

    private void Update()
    {
        if (wood != shownWood || brick != shownBrick || steel != shownSteel)
        {
            wood = Mathf.Max(0, wood); brick = Mathf.Max(0, brick); steel = Mathf.Max(0, steel);
            RefreshResourceUI();
        }
        UpdateSelectedRadius();
        TickUnitStats();
        if (placingTurrets || mainCamera == null || groundTilemap == null) return;
        Vector2 position;
        int pointerId = -1;
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            position = Touchscreen.current.primaryTouch.position.ReadValue();
            pointerId = Touchscreen.current.primaryTouch.touchId.ReadValue();
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            position = Mouse.current.position.ReadValue();
        else return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(pointerId)) return;

        Vector3 world = mainCamera.ScreenToWorldPoint(new Vector3(position.x, position.y, -mainCamera.transform.position.z));
        Vector3Int cell = groundTilemap.WorldToCell(world);
        cell.z = 0;
        if (selectedRadius != null) Destroy(selectedRadius);
        selectedUnit = null;
        GameObject unit;
        if (!placedUnits.TryGetValue(cell, out unit) || unit == null) { CloseUnitMenu(); return; }
        selectedUnit = unit;
        ShowUnitMenu(cell);
        GameObject prefab = null;
        float radius = 0f;
        BulletScript bullet = unit.GetComponent<BulletScript>();
        SlowTurret slow = unit.GetComponent<SlowTurret>();
        PulseTurret pulse = unit.GetComponent<PulseTurret>();
        SlowTurretScript legacy = unit.GetComponent<SlowTurretScript>();
        AreaAttackTurret area = unit.GetComponent<AreaAttackTurret>();
        LineAttackTurret line = unit.GetComponent<LineAttackTurret>();
        BufferTurret buffer = unit.GetComponent<BufferTurret>();
        if (bullet != null) { prefab = bullet.towerRadiusPrefab; radius = bullet.turretRadius; }
        else if (slow != null) { prefab = slow.towerRadiusPrefab; radius = slow.turretRadius; }
        else if (pulse != null) { prefab = pulse.towerRadiusPrefab; radius = pulse.turretRadius; }
        else if (legacy != null) { prefab = legacy.towerRadiusPrefab; radius = legacy.turretRadius; }
        else if (area != null) { prefab = area.towerRadiusPrefab; radius = area.turretRadius; }
        else if (line != null) { prefab = line.towerRadiusPrefab; radius = line.turretRadius; }
        else if (buffer != null) { prefab = buffer.towerRadiusPrefab; radius = buffer.turretRadius; }
        if (slow != null) prefab = null; // Slow's blue range is always visible.
        if (prefab != null)
        {
            selectedRadius = Instantiate(prefab, unit.transform.position, Quaternion.identity);
            selectedRadius.transform.SetParent(unit.transform, true);
            UpdateSelectedRadius();
        }
    }
    private void UpdateSelectedRadius()
    {
        if (selectedRadius == null || selectedUnit == null) return;
        float range = 0f;
        BulletScript bullet = selectedUnit.GetComponent<BulletScript>();
        SlowTurret slow = selectedUnit.GetComponent<SlowTurret>();
        PulseTurret pulse = selectedUnit.GetComponent<PulseTurret>();
        SlowTurretScript legacy = selectedUnit.GetComponent<SlowTurretScript>();
        AreaAttackTurret area = selectedUnit.GetComponent<AreaAttackTurret>();
        LineAttackTurret line = selectedUnit.GetComponent<LineAttackTurret>();
        BufferTurret buffer = selectedUnit.GetComponent<BufferTurret>();
        if (bullet != null) range = bullet.turretRadius;
        else if (slow != null) range = slow.turretRadius;
        else if (pulse != null) range = pulse.turretRadius;
        else if (legacy != null) range = legacy.turretRadius;
        else if (area != null) range = area.turretRadius;
        else if (line != null) range = line.turretRadius;
        else if (buffer != null) range = buffer.CurrentRange;
        if (buffer == null) range *= BufferTurret.AttackRangeMultiplier(selectedUnit.transform);
        SpriteRenderer render = selectedRadius.GetComponentInChildren<SpriteRenderer>();
        if (render == null || render.sprite == null) return;
        Vector3 spriteSize = render.sprite.bounds.size;
        Vector3 parentScale = selectedUnit.transform.lossyScale;
        float sx = Mathf.Abs(parentScale.x) > 0.0001f ? Mathf.Abs(parentScale.x) : 1f;
        float sy = Mathf.Abs(parentScale.y) > 0.0001f ? Mathf.Abs(parentScale.y) : 1f;
        selectedRadius.transform.localScale = new Vector3(2f * range / Mathf.Max(.0001f, spriteSize.x) / sx, 2f * range / Mathf.Max(.0001f, spriteSize.y) / sy, 1f);
    }

}
